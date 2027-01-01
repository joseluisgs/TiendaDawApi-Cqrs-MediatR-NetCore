using TiendaApi.Api.Results;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using TiendaApi.Api.Dtos.Common;
using TiendaApi.Api.Dtos.Usuarios;
using TiendaApi.Api.Errors;
using TiendaApi.Api.MediatR.Users.Queries;
using TiendaApi.Api.Models;
using TiendaApi.Api.Repositories.Usuarios;
using TiendaApi.Api.Services.Cache;

namespace TiendaApi.Tests.Unit.MediatR.Users;

public class GetAllUsersPagedQueryHandlerTests {
    private Mock<IConfiguration> CreateMockConfiguration() {
        var mockConfig = new Mock<IConfiguration>();
        mockConfig.Setup(c => c["UsuarioCacheTTLMinutes"]).Returns("60");
        return mockConfig;
    }

    [Test]
    public async Task Handle_UsuariosExisten_DevuelvePagedResult() {
        var repository = new Mock<IUserRepository>();
        var cacheService = new Mock<ICacheService>();
        Mock<IConfiguration> configuration = CreateMockConfiguration();
        var filter = new UserFilterDto(null, null, null);
        var users = new List<User> {
            new() { Id = 1, UserName = "juan" },
            new() { Id = 2, UserName = "maria" }
        };
        repository.Setup(r => r.FindAllPagedAsync(filter)).ReturnsAsync((users, 2));
        cacheService.Setup(c => c.GetAsync<PagedResult<UserDto>>(It.IsAny<string>()))
            .ReturnsAsync((PagedResult<UserDto>?)null);
        var handler = new GetAllUsersPagedQueryHandler(repository.Object, cacheService.Object, configuration.Object);

        Result<PagedResult<UserDto>, DomainError> result =
            await handler.Handle(new GetAllUsersPagedQuery(filter), CancellationToken.None);

        var x = result switch {
            PagedResult<UserDto> v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        x.Items.Should().HaveCount(2);
    }

    [Test]
    public async Task Handle_SinUsuarios_DevuelveListaVacia() {
        var repository = new Mock<IUserRepository>();
        var cacheService = new Mock<ICacheService>();
        Mock<IConfiguration> configuration = CreateMockConfiguration();
        var filter = new UserFilterDto(null, null, null);
        repository.Setup(r => r.FindAllPagedAsync(filter)).ReturnsAsync((new List<User>(), 0));
        cacheService.Setup(c => c.GetAsync<PagedResult<UserDto>>(It.IsAny<string>()))
            .ReturnsAsync((PagedResult<UserDto>?)null);
        var handler = new GetAllUsersPagedQueryHandler(repository.Object, cacheService.Object, configuration.Object);

        Result<PagedResult<UserDto>, DomainError> result =
            await handler.Handle(new GetAllUsersPagedQuery(filter), CancellationToken.None);

        var x = result switch {
            PagedResult<UserDto> v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        x.Items.Should().BeEmpty();
    }

    [Test]
    public async Task Handle_FiltrosDiferentes_GeneranCacheKeysDiferentes() {
        var repository = new Mock<IUserRepository>();
        var cacheService = new Mock<ICacheService>();
        Mock<IConfiguration> configuration = CreateMockConfiguration();
        var filter1 = new UserFilterDto("juan", null, null);
        var filter2 = new UserFilterDto("maria", null, null);
        repository.Setup(r => r.FindAllPagedAsync(It.IsAny<UserFilterDto>())).ReturnsAsync((new List<User>(), 0));
        cacheService.Setup(c => c.GetAsync<PagedResult<UserDto>>(It.IsAny<string>()))
            .ReturnsAsync((PagedResult<UserDto>?)null);
        var handler = new GetAllUsersPagedQueryHandler(repository.Object, cacheService.Object, configuration.Object);

        await handler.Handle(new GetAllUsersPagedQuery(filter1), CancellationToken.None);
        await handler.Handle(new GetAllUsersPagedQuery(filter2), CancellationToken.None);

        // Verificar que se llamó GetAsync con keys diferentes para filtros diferentes
        cacheService.Verify(c => c.GetAsync<PagedResult<UserDto>>(It.Is<string>(k => k.Contains("juan"))), Times.Once);
        cacheService.Verify(c => c.GetAsync<PagedResult<UserDto>>(It.Is<string>(k => k.Contains("maria"))), Times.Once);
    }
}
