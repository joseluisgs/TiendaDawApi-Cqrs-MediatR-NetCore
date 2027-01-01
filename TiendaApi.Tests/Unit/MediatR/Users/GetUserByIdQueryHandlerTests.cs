using TiendaApi.Api.Results;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using TiendaApi.Api.Dtos.Usuarios;
using TiendaApi.Api.Errors;
using TiendaApi.Api.MediatR.Users.Queries;
using TiendaApi.Api.Models;
using TiendaApi.Api.Repositories.Usuarios;
using TiendaApi.Api.Services.Cache;

namespace TiendaApi.Tests.Unit.MediatR.Users;

public class GetUserByIdQueryHandlerTests {
    private Mock<IConfiguration> CreateMockConfiguration() {
        var mockConfig = new Mock<IConfiguration>();
        mockConfig.Setup(c => c["UsuarioCacheTTLMinutes"]).Returns("60");
        return mockConfig;
    }

    [Test]
    public async Task Handle_UsuarioExistente_DevuelveUsuario() {
        var repository = new Mock<IUserRepository>();
        var cacheService = new Mock<ICacheService>();
        Mock<IConfiguration> configuration = CreateMockConfiguration();
        repository.Setup(r => r.FindByIdAsync(1))
            .ReturnsAsync(new User { Id = 1, UserName = "juan", IsDeleted = false });
        cacheService.Setup(c => c.GetAsync<UserDto>(It.IsAny<string>())).ReturnsAsync((UserDto?)null);
        var handler = new GetUserByIdQueryHandler(repository.Object, cacheService.Object, configuration.Object);

        Result<UserDto, DomainError> result = await handler.Handle(new GetUserByIdQuery(1), CancellationToken.None);

        var x = result switch {
            UserDto v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        x.Username.Should().Be("juan");
    }

    [Test]
    public async Task Handle_UsuarioNoExiste_DevuelveNotFound() {
        var repository = new Mock<IUserRepository>();
        var cacheService = new Mock<ICacheService>();
        Mock<IConfiguration> configuration = CreateMockConfiguration();
        repository.Setup(r => r.FindByIdAsync(999)).ReturnsAsync((User?)null);
        cacheService.Setup(c => c.GetAsync<UserDto>(It.IsAny<string>())).ReturnsAsync((UserDto?)null);
        var handler = new GetUserByIdQueryHandler(repository.Object, cacheService.Object, configuration.Object);

        Result<UserDto, DomainError> result = await handler.Handle(new GetUserByIdQuery(999), CancellationToken.None);

        (result is DomainError).Should().BeTrue("se esperaba error");
    }

    [Test]
    public async Task Handle_UsuarioEliminado_DevuelveNotFound() {
        var repository = new Mock<IUserRepository>();
        var cacheService = new Mock<ICacheService>();
        Mock<IConfiguration> configuration = CreateMockConfiguration();
        repository.Setup(r => r.FindByIdAsync(1)).ReturnsAsync(new User { Id = 1, IsDeleted = true });
        cacheService.Setup(c => c.GetAsync<UserDto>(It.IsAny<string>())).ReturnsAsync((UserDto?)null);
        var handler = new GetUserByIdQueryHandler(repository.Object, cacheService.Object, configuration.Object);

        Result<UserDto, DomainError> result = await handler.Handle(new GetUserByIdQuery(1), CancellationToken.None);

        (result is DomainError).Should().BeTrue("se esperaba error");
    }
}
