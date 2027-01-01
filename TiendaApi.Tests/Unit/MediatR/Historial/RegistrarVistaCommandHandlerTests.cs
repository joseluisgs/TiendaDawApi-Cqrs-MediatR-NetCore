using TiendaApi.Api.Results;
using FluentAssertions;
using FluentAssertions.Specialized;
using Microsoft.Extensions.Logging;
using Moq;
using TiendaApi.Api.Errors;
using TiendaApi.Api.Errors.Productos;
using TiendaApi.Api.MediatR.Historial.Commands;
using TiendaApi.Api.Models;
using TiendaApi.Api.Repositories.Historial;
using TiendaApi.Api.Repositories.Productos;
using TiendaApi.Api.Services.Historial;

namespace TiendaApi.Tests.Unit.MediatR.Historial;

/// <summary>
///     Tests de RegistrarVistaCommandHandler. El 404 lo decide PostgreSQL (fuente
///     de verdad) y la escritura en serie no cambia el resultado del command: su
///     contrato es success siempre que el producto exista (el POST /vista, 204).
/// </summary>
public class RegistrarVistaCommandHandlerTests {
    private readonly RegistrarVistaCommandHandler _handler;
    private readonly Mock<IHistorialService> _service = new();

    public RegistrarVistaCommandHandlerTests() {
        _handler = new RegistrarVistaCommandHandler(_service.Object);
    }

    [Test]
    public async Task Handle_RegistroOk_DevuelveSuccess() {
        _service.Setup(s => s.RegistrarVistaAsync(2, 1)).ReturnsAsync(true);

        Result<bool, DomainError> result = await _handler.Handle(new RegistrarVistaCommand(2, 1), CancellationToken.None);

        (result is DomainError).Should().BeFalse("se esperaba éxito");
    }

    [Test]
    public async Task Handle_ProductoNoExiste_DevuelveNotFoundDePostgres() {
        _service.Setup(s => s.RegistrarVistaAsync(2, 999))
            .ReturnsAsync(ProductoError.NotFound(999));

        Result<bool, DomainError> result =
            await _handler.Handle(new RegistrarVistaCommand(2, 999), CancellationToken.None);

        if (result is not DomainError error) throw new InvalidOperationException("Se esperaba un error");
        error.Should().BeOfType<NotFoundError>();
    }

    [Test]
    public async Task Handle_CassandraCaida_NoLanza_DevuelveSuccess() {
        // Cadena completa: command -> HistorialService REAL -> repo que REVIENTA.
        var productoRepository = new Mock<IProductoRepository>();
        productoRepository.Setup(r => r.FindByIdAsync(1))
            .ReturnsAsync(new Producto { Id = 1, Nombre = "Laptop" });
        var historialRepository = new Mock<IHistorialRepository>();
        historialRepository.Setup(h => h.RegistrarVistaAsync(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>()))
            .ThrowsAsync(new InvalidOperationException("Nodo caido"));
        var handler = new RegistrarVistaCommandHandler(new HistorialService(
            productoRepository.Object,
            historialRepository.Object,
            Mock.Of<ILogger<HistorialService>>()));

        Func<Task<Result<bool, DomainError>>> act = async () =>
            await handler.Handle(new RegistrarVistaCommand(2, 1), CancellationToken.None);
        AndWhichConstraint<GenericAsyncFunctionAssertions<Result<bool, DomainError>>, Result<bool, DomainError>> result =
            await act.Should().NotThrowAsync();

        (result.Which is DomainError).Should().BeFalse("se esperaba éxito");
    }
}
