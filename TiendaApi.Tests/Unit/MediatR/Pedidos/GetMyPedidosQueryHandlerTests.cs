using TiendaApi.Api.Results;
using FluentAssertions;
using Moq;
using TiendaApi.Api.Dtos.Pedidos;
using TiendaApi.Api.Errors;
using TiendaApi.Api.MediatR.Pedidos.Queries;
using TiendaApi.Api.Models;
using TiendaApi.Api.Repositories.Pedidos;

namespace TiendaApi.Tests.Unit.MediatR.Pedidos;

public class GetMyPedidosQueryHandlerTests {
    [Test]
    public async Task Handle_UsuarioConPedidos_DevuelveListaCorrecta() {
        var repository = new Mock<IPedidosRepository>();
        repository.Setup(r => r.FindByUserIdAsync(1))
            .ReturnsAsync([new Pedido { UserId = 1, Estado = PedidoEstado.PENDIENTE, Total = 5m }]);
        var handler = new GetMyPedidosQueryHandler(repository.Object);

        Result<IEnumerable<PedidoDto>, DomainError> result =
            await handler.Handle(new GetMyPedidosQuery(1), CancellationToken.None);

        var x = result switch {
            IEnumerable<PedidoDto> v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        x.Should().HaveCount(1);
    }

    [Test]
    public async Task Handle_UsuarioSinPedidos_DevuelveListaVacia() {
        var repository = new Mock<IPedidosRepository>();
        repository.Setup(r => r.FindByUserIdAsync(1)).ReturnsAsync(Enumerable.Empty<Pedido>());
        var handler = new GetMyPedidosQueryHandler(repository.Object);

        Result<IEnumerable<PedidoDto>, DomainError> result =
            await handler.Handle(new GetMyPedidosQuery(1), CancellationToken.None);

        var x = result switch {
            IEnumerable<PedidoDto> v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        x.Should().BeEmpty();
    }
}
