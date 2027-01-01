using TiendaApi.Api.Results;
using MediatR;
using Microsoft.AspNetCore.OutputCaching;
using Serilog;
using TiendaApi.Api.Errors;
using TiendaApi.Api.Errors.Pedidos;
using TiendaApi.Api.MediatR.Pedidos.Notifications;
using TiendaApi.Api.Mappers;
using TiendaApi.Api.Models;
using TiendaApi.Api.Repositories.Pedidos;
using TiendaApi.Api.Services.Cache;

namespace TiendaApi.Api.MediatR.Pedidos.Commands;

/// <summary>
///     Comando para eliminar un pedido (admin).
/// </summary>
public record DeletePedidoAdminCommand(string Id)
    : IRequest<Result<bool, DomainError>>;

/// <summary>
///     Handler del comando DeletePedidoAdminCommand.
/// </summary>
public class DeletePedidoAdminCommandHandler(
    IPedidosRepository repository,
    IMediator mediator,
    ICacheService cacheService,
    IOutputCacheStore outputCacheStore)
    : IRequestHandler<DeletePedidoAdminCommand, Result<bool, DomainError>> {
    /// <inheritdoc />
    public async Task<Result<bool, DomainError>> Handle(
        DeletePedidoAdminCommand request, CancellationToken cancellationToken) {
        Pedido? pedido = await repository.FindByIdAsync(request.Id);
        if (pedido is null) {
            return PedidoError.NotFound(request.Id);
        }

        long userId = pedido.UserId;
        pedido.IsDeleted = true;
        await repository.UpdateAsync(pedido);

        // 📧 Matriz de emails: el cliente recibe el aviso de cancelación de
        // SU pedido; el admin no se notifica su propia acción.
        await mediator.Publish(new PedidoEliminadoNotification(
            pedido.Id.ToString(),
            pedido.UserId,
            pedido.Estado ?? "",
            pedido.Total,
            pedido.Destinatario?.ToDto()
        ), cancellationToken);

        await cacheService.RemoveAsync($"pedidos:{request.Id}");
        await outputCacheStore.EvictByTagAsync("pedidos", cancellationToken);

        Log.Information("Notificación publicada para pedido eliminado por admin ID: {PedidoId}", request.Id);

        return true;
    }
}
