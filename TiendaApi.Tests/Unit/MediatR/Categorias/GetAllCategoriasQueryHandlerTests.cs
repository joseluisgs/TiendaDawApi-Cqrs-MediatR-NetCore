using TiendaApi.Api.Results;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using TiendaApi.Api.Dtos.Categorias;
using TiendaApi.Api.Dtos.Common;
using TiendaApi.Api.Errors;
using TiendaApi.Api.MediatR.Categorias.Queries;
using TiendaApi.Api.Models;
using TiendaApi.Api.Repositories.Categorias;
using TiendaApi.Api.Services.Cache;

namespace TiendaApi.Tests.Unit.MediatR.Categorias;

public class GetAllCategoriasQueryHandlerTests {
    private Mock<IConfiguration> CreateMockConfiguration() {
        var mockConfig = new Mock<IConfiguration>();
        mockConfig.Setup(c => c["CategoriaCacheTTLMinutes"]).Returns("60");
        return mockConfig;
    }

    [Test]
    public async Task Handle_CategoriasExisten_DevuelvePagedResult() {
        var repository = new Mock<ICategoriaRepository>();
        var cacheService = new Mock<ICacheService>();
        Mock<IConfiguration> configuration = CreateMockConfiguration();
        var filter = new CategoriaFilterDto { Page = 0, Size = 10 };
        var categorias = new List<Categoria> {
            new() { Id = 1, Nombre = "Electrónica" },
            new() { Id = 2, Nombre = "Ropa" }
        };
        repository.Setup(r => r.FindAllPagedAsync(filter)).ReturnsAsync((categorias, 2));
        cacheService.Setup(c => c.GetAsync<PagedResult<CategoriaDto>>(It.IsAny<string>()))
            .ReturnsAsync((PagedResult<CategoriaDto>?)null);
        var handler = new GetAllCategoriasQueryHandler(repository.Object, cacheService.Object, configuration.Object);

        Result<PagedResult<CategoriaDto>, DomainError> result =
            await handler.Handle(new GetAllCategoriasQuery(filter), CancellationToken.None);

        var x = result switch {
            PagedResult<CategoriaDto> v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        x.Items.Should().HaveCount(2);
        x.TotalCount.Should().Be(2);
    }

    [Test]
    public async Task Handle_SinCategorias_DevuelveListaVacia() {
        var repository = new Mock<ICategoriaRepository>();
        var cacheService = new Mock<ICacheService>();
        Mock<IConfiguration> configuration = CreateMockConfiguration();
        var filter = new CategoriaFilterDto { Page = 0, Size = 10 };
        repository.Setup(r => r.FindAllPagedAsync(filter)).ReturnsAsync((new List<Categoria>(), 0));
        cacheService.Setup(c => c.GetAsync<PagedResult<CategoriaDto>>(It.IsAny<string>()))
            .ReturnsAsync((PagedResult<CategoriaDto>?)null);
        var handler = new GetAllCategoriasQueryHandler(repository.Object, cacheService.Object, configuration.Object);

        Result<PagedResult<CategoriaDto>, DomainError> result =
            await handler.Handle(new GetAllCategoriasQuery(filter), CancellationToken.None);

        var x = result switch {
            PagedResult<CategoriaDto> v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        x.Items.Should().BeEmpty();
    }

    [Test]
    public async Task Handle_FiltrosDiferentes_GeneranCacheKeysDiferentes() {
        var repository = new Mock<ICategoriaRepository>();
        var cacheService = new Mock<ICacheService>();
        Mock<IConfiguration> configuration = CreateMockConfiguration();
        var filter1 = new CategoriaFilterDto { Nombre = "Electrónica", Page = 0, Size = 10 };
        var filter2 = new CategoriaFilterDto { Nombre = "Ropa", Page = 0, Size = 10 };
        repository.Setup(r => r.FindAllPagedAsync(It.IsAny<CategoriaFilterDto>()))
            .ReturnsAsync((new List<Categoria>(), 0));
        cacheService.Setup(c => c.GetAsync<PagedResult<CategoriaDto>>(It.IsAny<string>()))
            .ReturnsAsync((PagedResult<CategoriaDto>?)null);
        var handler = new GetAllCategoriasQueryHandler(repository.Object, cacheService.Object, configuration.Object);

        await handler.Handle(new GetAllCategoriasQuery(filter1), CancellationToken.None);
        await handler.Handle(new GetAllCategoriasQuery(filter2), CancellationToken.None);

        // Verificar que se llamó GetAsync con keys diferentes para filtros diferentes
        cacheService.Verify(c => c.GetAsync<PagedResult<CategoriaDto>>(It.Is<string>(k => k.Contains("Electrónica"))),
            Times.Once);
        cacheService.Verify(c => c.GetAsync<PagedResult<CategoriaDto>>(It.Is<string>(k => k.Contains("Ropa"))),
            Times.Once);
    }
}
