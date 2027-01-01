using TiendaApi.Api.Results;
using FluentAssertions;
using FluentAssertions.Specialized;
using Microsoft.Extensions.Logging;
using Moq;
using TiendaApi.Api.Dtos.Historial;
using TiendaApi.Api.Errors;
using TiendaApi.Api.Errors.Productos;
using TiendaApi.Api.MediatR.Historial.Queries;
using TiendaApi.Api.Models;
using TiendaApi.Api.Repositories.Historial;
using TiendaApi.Api.Repositories.Productos;
using TiendaApi.Api.Services.Historial;

namespace TiendaApi.Tests.Unit.MediatR.Historial;

/// <summary>
///     Tests de GetHistorialPreciosQueryHandler. El handler SOLO delega en la
///     fachada IHistorialService (mismo estilo que GetProductoByIdQueryHandler);
///     aqui se cubren las dos capas: la delegacion pura y la cadena completa
///     handler -> servicio -> repositorio mockeado, verificando que la cadena
///     devuelve el Result de dominio sin excepciones.
/// </summary>
public class GetHistorialPreciosQueryHandlerTests {
    private readonly GetHistorialPreciosQueryHandler _handler;
    private readonly Mock<IHistorialService> _service = new();

    public GetHistorialPreciosQueryHandlerTests() {
        _handler = new GetHistorialPreciosQueryHandler(_service.Object);
    }

    [Test]
    public async Task Handle_SerieDisponible_DevuelveLaSerieDeLaFachada() {
        var serie = new List<HistorialPrecioDto> { new(DateTime.UtcNow, 1299.99m) };
        _service.Setup(s => s.GetHistorialPreciosAsync(1, null, null, 50))
            .ReturnsAsync(serie);

        Result<IReadOnlyList<HistorialPrecioDto>, DomainError> result = await _handler.Handle(
            new GetHistorialPreciosQuery(1, null, null, 50), CancellationToken.None);

        var serieObtenida = result switch {
            IReadOnlyList<HistorialPrecioDto> v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        serieObtenida.Should().BeEquivalentTo(serie);
    }

    [Test]
    public async Task Handle_ProductoNoExiste_PropagaElNotFoundDeLaFachada() {
        _service.Setup(s =>
                s.GetHistorialPreciosAsync(999, It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<int>()))
            .ReturnsAsync(
                ProductoError.NotFound(999));

        Result<IReadOnlyList<HistorialPrecioDto>, DomainError> result = await _handler.Handle(
            new GetHistorialPreciosQuery(999, null, null, 50), CancellationToken.None);

        if (result is not DomainError error)
            throw new InvalidOperationException("Se esperaba un error");
        error.Should().BeOfType<NotFoundError>();
    }

    [Test]
    public async Task Handle_CassandraCaida_NoLanza_DevuelveSerieVacia() {
        // Cadena completa: handler -> HistorialService REAL -> repo que REVIENTA.
        var productoRepository = new Mock<IProductoRepository>();
        productoRepository.Setup(r => r.FindByIdAsync(1))
            .ReturnsAsync(new Producto { Id = 1, Nombre = "Laptop" });
        var historialRepository = new Mock<IHistorialRepository>();
        historialRepository.Setup(h =>
                h.GetHistorialPreciosAsync(It.IsAny<long>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>(),
                    It.IsAny<int>()))
            .ThrowsAsync(new InvalidOperationException("Nodo caido"));
        var handler = new GetHistorialPreciosQueryHandler(new HistorialService(
            productoRepository.Object,
            historialRepository.Object,
            Mock.Of<ILogger<HistorialService>>()));

        Func<Task<Result<IReadOnlyList<HistorialPrecioDto>, DomainError>>> act = async () => await handler.Handle(
            new GetHistorialPreciosQuery(1, null, null, 50), CancellationToken.None);
        AndWhichConstraint<GenericAsyncFunctionAssertions<Result<IReadOnlyList<HistorialPrecioDto>, DomainError>>,
            Result<IReadOnlyList<HistorialPrecioDto>, DomainError>> result = await act.Should().NotThrowAsync();

        var serieVacia = result.Which switch {
            IReadOnlyList<HistorialPrecioDto> v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        serieVacia.Should().BeEmpty();
    }
}
