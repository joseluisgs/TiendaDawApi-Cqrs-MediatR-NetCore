using TiendaApi.Api.Results;
using MediatR;
using TiendaApi.Api.Errors;
using TiendaApi.Api.Services.Historial;

namespace TiendaApi.Api.MediatR.Historial.Commands;

/// <summary>
///     Command para registrar la vista de un usuario sobre un producto (Cassandra Q-B).
/// </summary>
/// <param name="UsuarioId">Usuario autenticado (partition key del feed).</param>
/// <param name="ProductoId">Producto visto.</param>
public record RegistrarVistaCommand(long UsuarioId, long ProductoId)
    : IRequest<Result<bool, DomainError>>;

/// <summary>
///     Handler de RegistrarVistaCommand. Delega en la fachada IHistorialService:
///     el 404 lo decide PostgreSQL (fuente de verdad) y la escritura de la fila
///     Q-B queda en la fachada, sin lógica añadida en el handler.
/// </summary>
public class RegistrarVistaCommandHandler(IHistorialService service)
    : IRequestHandler<RegistrarVistaCommand, Result<bool, DomainError>> {
    /// <inheritdoc />
    public Task<Result<bool, DomainError>> Handle(
        RegistrarVistaCommand request, CancellationToken cancellationToken) {
        return service.RegistrarVistaAsync(request.UsuarioId, request.ProductoId);
    }
}
