using TiendaApi.Api.Results;
using FluentAssertions;
using MongoDB.Bson;
using Moq;
using TiendaApi.Api.Dtos.Common;
using TiendaApi.Api.Dtos.Pedidos;
using TiendaApi.Api.Errors;
using TiendaApi.Api.MediatR.Pedidos.Queries;
using TiendaApi.Api.Models;
using TiendaApi.Api.Repositories.Pedidos;

namespace TiendaApi.Tests.Unit.MediatR.Pedidos;

public class GetAllPedidosQueryHandlerTests {
    [Test]
    public async Task Handle_PedidosExisten_DevuelvePagedResult() {
        var repository = new Mock<IPedidosRepository>();

        var pedidos = new List<Pedido> {
            new() { Id = ObjectId.GenerateNewId(), Estado = "Pendiente" },
            new() { Id = ObjectId.GenerateNewId(), Estado = "Enviado" }
        };

        repository.Setup(r => r.FindAllPagedAsync(0, 10)).ReturnsAsync((pedidos, pedidos.Count));

        var handler = new GetAllPedidosQueryHandler(repository.Object);

        Result<PagedResult<PedidoDto>, DomainError> result =
            await handler.Handle(new GetAllPedidosQuery(0, 10), CancellationToken.None);

        var x = result switch {
            PagedResult<PedidoDto> v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        x.Items.Should().HaveCount(2);
    }

    [Test]
    public async Task Handle_SinPedidos_DevuelveListaVacia() {
        var repository = new Mock<IPedidosRepository>();
        repository.Setup(r => r.FindAllPagedAsync(0, 10)).ReturnsAsync((new List<Pedido>(), 0));

        var handler = new GetAllPedidosQueryHandler(repository.Object);

        Result<PagedResult<PedidoDto>, DomainError> result =
            await handler.Handle(new GetAllPedidosQuery(0, 10), CancellationToken.None);

        var x = result switch {
            PagedResult<PedidoDto> v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        x.Items.Should().BeEmpty();
    }
}
