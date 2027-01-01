using TiendaApi.Api.Results;
using FluentAssertions;
using Moq;
using TiendaApi.Api.Dtos.Productos;
using TiendaApi.Api.Errors;
using TiendaApi.Api.Errors.Productos;
using TiendaApi.Api.MediatR.Productos.Queries;
using TiendaApi.Api.Services.Productos;

namespace TiendaApi.Tests.Unit.MediatR.Productos;

/// <summary>
///     Tests para GetProductoByIdQueryHandler.
///     🎓 VENTAJA DE TESTEAR HANDLERS vs SERVICES:
///     Antes había que mockear muchas dependencias y varios efectos laterales.
///     Ahora el Handler se centra en delegar a la fachada y mapear errores.
///     En CQRS, la lectura la hace IProductoService (caché + MongoDB).
/// </summary>
public class GetProductoByIdQueryHandlerTests {
    [Test]
    public async Task Handle_ProductoExiste_DevuelveSuccessConDto() {
        var service = new Mock<IProductoService>();
        service.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(
            new ProductoDto(1, "Laptop", "", 12m, 5, null, new CategoriaResumenDto(2, "Electrónica"), null,
                DateTime.UtcNow, DateTime.UtcNow));

        var handler = new GetProductoByIdQueryHandler(service.Object);

        Result<ProductoDto, DomainError> result =
            await handler.Handle(new GetProductoByIdQuery(1), CancellationToken.None);

        var producto = result switch {
            ProductoDto v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        producto.Id.Should().Be(1);
        producto.Nombre.Should().Be("Laptop");
    }

    [Test]
    public async Task Handle_ProductoNoExiste_DevuelveFailureConNotFound() {
        var service = new Mock<IProductoService>();
        service.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((ProductoDto?)null);

        var handler = new GetProductoByIdQueryHandler(service.Object);

        Result<ProductoDto, DomainError> result =
            await handler.Handle(new GetProductoByIdQuery(99), CancellationToken.None);

        if (result is not DomainError error)
            throw new InvalidOperationException("Se esperaba un error");
        error.Should().BeOfType<NotFoundError>();
        error.Message.Should().Be(ProductoError.NotFound(99).Message);
    }
}
