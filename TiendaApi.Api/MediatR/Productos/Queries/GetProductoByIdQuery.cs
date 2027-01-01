using TiendaApi.Api.Results;
using MediatR;
using TiendaApi.Api.Dtos.Productos;
using TiendaApi.Api.Errors;
using TiendaApi.Api.Errors.Productos;
using TiendaApi.Api.Services.Productos;

namespace TiendaApi.Api.MediatR.Productos.Queries;

/// <summary>
///     Query para obtener un producto por su ID.
/// </summary>
public record GetProductoByIdQuery(long Id)
    : IRequest<Result<ProductoDto, DomainError>>;

/// <summary>
///     Handler de la query GetProductoByIdQuery.
///     La lectura delega en la fachada IProductoService
///     (caché + MongoDB). El handler conserva el mapeo de errores.
/// </summary>
public class GetProductoByIdQueryHandler(IProductoService service)
    : IRequestHandler<GetProductoByIdQuery, Result<ProductoDto, DomainError>> {
    /// <inheritdoc />
    public async Task<Result<ProductoDto, DomainError>> Handle(
        GetProductoByIdQuery request, CancellationToken cancellationToken) {
        ProductoDto? dto = await service.GetByIdAsync(request.Id);
        if (dto is null) {
            return ProductoError.NotFound(request.Id);
        }

        return dto;
    }
}
