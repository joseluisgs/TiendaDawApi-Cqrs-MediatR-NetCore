using TiendaApi.Api.Results;
using MediatR;
using Microsoft.AspNetCore.OutputCaching;
using TiendaApi.Api.Errors;
using TiendaApi.Api.Errors.Categorias;
using TiendaApi.Api.Models;
using TiendaApi.Api.Repositories.Categorias;
using TiendaApi.Api.Services.Cache;

namespace TiendaApi.Api.MediatR.Categorias.Commands;

/// <summary>
///     Comando para eliminar una categoría.
/// </summary>
public record DeleteCategoriaCommand(long Id)
    : IRequest<Result<bool, DomainError>>;

/// <summary>
///     Handler del comando DeleteCategoriaCommand.
/// </summary>
public class DeleteCategoriaCommandHandler(
    ICategoriaRepository repository,
    ICacheService cacheService,
    IOutputCacheStore outputCacheStore)
    : IRequestHandler<DeleteCategoriaCommand, Result<bool, DomainError>> {
    /// <inheritdoc />
    public async Task<Result<bool, DomainError>> Handle(
        DeleteCategoriaCommand request, CancellationToken cancellationToken) {
        Categoria? categoria = await repository.FindByIdAsync(request.Id);
        if (categoria is null) {
            return CategoriaError.NotFound(request.Id);
        }

        int productosCount = await repository.CountProductosAsync(request.Id);
        if (productosCount > 0) {
            return CategoriaError.TieneProductos(request.Id, productosCount);
        }

        await repository.DeleteAsync(request.Id);

        await cacheService.RemoveAsync($"categorias:{request.Id}");
        await outputCacheStore.EvictByTagAsync("categorias", cancellationToken);


        return true;
    }
}
