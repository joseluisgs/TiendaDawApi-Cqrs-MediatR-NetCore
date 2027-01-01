using TiendaApi.Api.Results;
using FluentAssertions;
using Moq;
using TiendaApi.Api.Dtos.Common;
using TiendaApi.Api.Dtos.Productos;
using TiendaApi.Api.Errors;
using TiendaApi.Api.MediatR.Productos.Queries;
using TiendaApi.Api.Services.Productos;

namespace TiendaApi.Tests.Unit.MediatR.Productos;

public class GetAllProductosQueryHandlerTests {
    [Test]
    public async Task Handle_ProductosExisten_DevuelvePagedResult() {
        var service = new Mock<IProductoService>();
        var filter = new ProductoFilterDto(null, null, null, null, null);

        service.Setup(s => s.GetPagedAsync(filter)).ReturnsAsync(new PagedResult<ProductoDto> {
            Items = new List<ProductoDto> {
                new(1, "Laptop", "", 1000m, 10, null, new CategoriaResumenDto(1, "Electrónica"), null, DateTime.UtcNow,
                    DateTime.UtcNow),
                new(2, "Mouse", "", 25m, 50, null, new CategoriaResumenDto(1, "Electrónica"), null, DateTime.UtcNow,
                    DateTime.UtcNow)
            },
            TotalCount = 2,
            Page = 1,
            PageSize = 10
        });

        var handler = new GetAllProductosQueryHandler(service.Object);

        Result<PagedResult<ProductoDto>, DomainError> result =
            await handler.Handle(new GetAllProductosQuery(filter), CancellationToken.None);

        var x = result switch {
            PagedResult<ProductoDto> v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        x.Items.Should().HaveCount(2);
        service.Verify(s => s.GetPagedAsync(filter), Times.Once);
    }

    [Test]
    public async Task Handle_SinProductos_DevuelveListaVacia() {
        var service = new Mock<IProductoService>();
        var filter = new ProductoFilterDto(null, null, null, null, null);

        service.Setup(s => s.GetPagedAsync(filter)).ReturnsAsync(new PagedResult<ProductoDto> {
            Items = Enumerable.Empty<ProductoDto>(),
            TotalCount = 0,
            Page = 1,
            PageSize = 10
        });

        var handler = new GetAllProductosQueryHandler(service.Object);

        Result<PagedResult<ProductoDto>, DomainError> result =
            await handler.Handle(new GetAllProductosQuery(filter), CancellationToken.None);

        var x = result switch {
            PagedResult<ProductoDto> v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        x.Items.Should().BeEmpty();
    }
}
