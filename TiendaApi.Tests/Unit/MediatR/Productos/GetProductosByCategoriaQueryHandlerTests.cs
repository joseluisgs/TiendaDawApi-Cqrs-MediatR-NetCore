using TiendaApi.Api.Results;
using FluentAssertions;
using Moq;
using TiendaApi.Api.Dtos.Productos;
using TiendaApi.Api.Errors;
using TiendaApi.Api.MediatR.Productos.Queries;
using TiendaApi.Api.Models;
using TiendaApi.Api.Repositories.Categorias;
using TiendaApi.Api.Services.Productos;

namespace TiendaApi.Tests.Unit.MediatR.Productos;

public class GetProductosByCategoriaQueryHandlerTests {
    [Test]
    public async Task Handle_CategoriaExistente_DevuelveProductos() {
        var service = new Mock<IProductoService>();
        var categoriaRepo = new Mock<ICategoriaRepository>();

        categoriaRepo.Setup(r => r.FindByIdAsync(1)).ReturnsAsync(new Categoria { Id = 1 });

        service.Setup(s => s.GetByCategoriaIdAsync(1)).ReturnsAsync(new List<ProductoDto> {
            new(1, "Laptop", "", 1000m, 10, null, new CategoriaResumenDto(1, "Electrónica"), null, DateTime.UtcNow,
                DateTime.UtcNow)
        });

        var handler = new GetProductosByCategoriaQueryHandler(service.Object, categoriaRepo.Object);

        Result<IEnumerable<ProductoDto>, DomainError> result =
            await handler.Handle(new GetProductosByCategoriaQuery(1), CancellationToken.None);

        var x = result switch {
            IEnumerable<ProductoDto> v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        x.Should().HaveCount(1);
        // La validación de existencia sigue en PostgreSQL (write model).
        categoriaRepo.Verify(r => r.FindByIdAsync(1), Times.Once);
    }

    [Test]
    public async Task Handle_CategoriaNoExiste_DevuelveError() {
        var service = new Mock<IProductoService>();
        var categoriaRepo = new Mock<ICategoriaRepository>();

        categoriaRepo.Setup(r => r.FindByIdAsync(999)).ReturnsAsync((Categoria?)null);

        var handler = new GetProductosByCategoriaQueryHandler(service.Object, categoriaRepo.Object);

        Result<IEnumerable<ProductoDto>, DomainError> result =
            await handler.Handle(new GetProductosByCategoriaQuery(999), CancellationToken.None);

        (result is DomainError).Should().BeTrue("se esperaba error");
        service.Verify(s => s.GetByCategoriaIdAsync(It.IsAny<long>()), Times.Never);
    }
}
