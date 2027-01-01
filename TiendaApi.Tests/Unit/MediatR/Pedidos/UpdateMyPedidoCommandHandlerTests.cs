using TiendaApi.Api.Results;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.OutputCaching;
using MongoDB.Bson;
using Moq;
using TiendaApi.Api.Dtos.Pedidos;
using TiendaApi.Api.Errors;
using TiendaApi.Api.MediatR.Pedidos.Commands;
using TiendaApi.Api.MediatR.Pedidos.Notifications;
using TiendaApi.Api.Models;
using TiendaApi.Api.Repositories.Pedidos;
using TiendaApi.Api.Services.Cache;

namespace TiendaApi.Tests.Unit.MediatR.Pedidos;

public class UpdateMyPedidoCommandHandlerTests {
    private Pedido CreateTestPedido(long userId, string estado) {
        return new Pedido {
            Id = ObjectId.GenerateNewId(),
            UserId = userId,
            Estado = estado,
            Total = 100m,
            DireccionEnvio = "Calle 123",
            Destinatario = new Destinatario {
                NombreCompleto = "Juan Pérez",
                Email = "juan@test.com",
                Direccion = new Direccion { Calle = "Calle", Ciudad = "Madrid", Pais = "España" }
            },
            Items = new List<PedidoItem>()
        };
    }

    [Test]
    public async Task Handle_PedidoPropioEnPendiente_Actualiza() {
        var repository = new Mock<IPedidosRepository>();
        var cacheService = new Mock<ICacheService>();

        Pedido pedido = CreateTestPedido(1, PedidoEstado.PENDIENTE);
        repository.Setup(r => r.FindByIdAsync("PED-2024-0001")).ReturnsAsync(pedido!);
        repository.Setup(r => r.UpdateAsync(It.IsAny<Pedido>())).ReturnsAsync((Pedido p) => p);

        var dto = new UpdatePedidoDto { DireccionEnvio = "Nueva direccion" };
        var handler = new UpdateMyPedidoCommandHandler(repository.Object, Mock.Of<IMediator>(), cacheService.Object,
            Mock.Of<IOutputCacheStore>());

        Result<PedidoDto, DomainError> result =
            await handler.Handle(new UpdateMyPedidoCommand("PED-2024-0001", 1, dto), CancellationToken.None);

        (result is DomainError).Should().BeFalse("se esperaba éxito");
    }

    [Test]
    public async Task Handle_PedidoNoPertenece_DevuelveError() {
        var repository = new Mock<IPedidosRepository>();
        var cacheService = new Mock<ICacheService>();

        Pedido pedido = CreateTestPedido(2, PedidoEstado.PENDIENTE);
        repository.Setup(r => r.FindByIdAsync("PED-2024-0001")).ReturnsAsync(pedido!);

        var dto = new UpdatePedidoDto { DireccionEnvio = "Nueva direccion" };
        var handler = new UpdateMyPedidoCommandHandler(repository.Object, Mock.Of<IMediator>(), cacheService.Object,
            Mock.Of<IOutputCacheStore>());

        Result<PedidoDto, DomainError> result =
            await handler.Handle(new UpdateMyPedidoCommand("PED-2024-0001", 1, dto), CancellationToken.None);

        (result is DomainError).Should().BeTrue("se esperaba error");
    }

    [Test]
    public async Task Handle_PedidoNoEnPendiente_DevuelveError() {
        var repository = new Mock<IPedidosRepository>();
        var cacheService = new Mock<ICacheService>();

        Pedido pedido = CreateTestPedido(1, PedidoEstado.ENVIADO);
        repository.Setup(r => r.FindByIdAsync("PED-2024-0001")).ReturnsAsync(pedido!);

        var dto = new UpdatePedidoDto { DireccionEnvio = "Nueva direccion" };
        var handler = new UpdateMyPedidoCommandHandler(repository.Object, Mock.Of<IMediator>(), cacheService.Object,
            Mock.Of<IOutputCacheStore>());

        Result<PedidoDto, DomainError> result =
            await handler.Handle(new UpdateMyPedidoCommand("PED-2024-0001", 1, dto), CancellationToken.None);

        (result is DomainError).Should().BeTrue("se esperaba error");
    }

    [Test]
    public async Task Handle_PedidoPropioEnPendiente_PublicaNotificacionDeTiempoReal() {
        // 🎓 Antes este comando no publicaba NADA: la actualización propia no
        // llegaba ni por WebSocket ni por SignalR. Ahora debe publicarse la
        // notificación que dispara ambos canales (dueño + admins).
        var repository = new Mock<IPedidosRepository>();
        var cacheService = new Mock<ICacheService>();
        var mediator = new Mock<IMediator>();

        Pedido pedido = CreateTestPedido(1, PedidoEstado.PENDIENTE);
        repository.Setup(r => r.FindByIdAsync("PED-2024-0001")).ReturnsAsync(pedido!);
        repository.Setup(r => r.UpdateAsync(It.IsAny<Pedido>())).ReturnsAsync((Pedido p) => p);

        var dto = new UpdatePedidoDto { DireccionEnvio = "Nueva direccion" };
        var handler = new UpdateMyPedidoCommandHandler(repository.Object, mediator.Object, cacheService.Object,
            Mock.Of<IOutputCacheStore>());

        Result<PedidoDto, DomainError> result =
            await handler.Handle(new UpdateMyPedidoCommand("PED-2024-0001", 1, dto), CancellationToken.None);

        (result is DomainError).Should().BeFalse("se esperaba éxito");
        mediator.Verify(m => m.Publish(
            It.IsAny<PedidoActualizadoNotification>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}
