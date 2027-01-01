using TiendaApi.Api.Results;
using MediatR;
using Microsoft.AspNetCore.OutputCaching;
using TiendaApi.Api.Errors;
using TiendaApi.Api.Errors.Pedidos;
using TiendaApi.Api.MediatR.Pedidos.Notifications;
using TiendaApi.Api.Mappers;
using TiendaApi.Api.Models;
using TiendaApi.Api.Repositories.Pedidos;
using TiendaApi.Api.Services.Cache;

namespace TiendaApi.Api.MediatR.Pedidos.Commands;

/// <summary>
///     Comando para cancelar y eliminar un pedido propio del usuario autenticado.
/// </summary>
public record DeleteMyPedidoCommand(string Id, long UserId)
    : IRequest<Result<bool, DomainError>>;

/// <summary>
///     Handler del comando DeleteMyPedidoCommand.
/// </summary>
public class DeleteMyPedidoCommandHandler(
    IPedidosRepository repository,
    IMediator mediator,
    ICacheService cacheService,
    IOutputCacheStore outputCacheStore)
    : IRequestHandler<DeleteMyPedidoCommand, Result<bool, DomainError>> {
    /// <inheritdoc />
    public async Task<Result<bool, DomainError>> Handle(
        DeleteMyPedidoCommand request, CancellationToken cancellationToken) {
        Pedido? pedido = await repository.FindByIdAsync(request.Id);
        if (pedido is null) {
            return PedidoError.NotFound(request.Id);
        }

        if (pedido.UserId != request.UserId) {
            return PedidoError.NoPropietario(request.UserId, request.Id);
        }

        if (pedido.Estado != PedidoEstado.PENDIENTE) {
            return PedidoError.Validacion(
                $"No se puede eliminar un pedido en estado {pedido.Estado}. Solo se permiten pedidos en estado PENDIENTE.");
        }

        pedido.IsDeleted = true;
        await repository.UpdateAsync(pedido);

        // 📧 Matriz de emails: el cliente recibe el aviso de cancelación y el
        // admin el aviso de gestión (debe enterarse: es lo que debe gestionar
        // y no proviene de él).
        await mediator.Publish(new PedidoCanceladoNotification(
            request.Id, request.UserId, pedido.Total, pedido.Destinatario?.ToDto()), cancellationToken);

        await cacheService.RemoveAsync($"pedidos:{request.Id}");
        await outputCacheStore.EvictByTagAsync("pedidos", cancellationToken);

        return true;
    }
}
