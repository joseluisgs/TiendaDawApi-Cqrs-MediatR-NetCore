using TiendaApi.Api.Results;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.OutputCaching;
using Moq;
using TiendaApi.Api.Dtos.Productos;
using TiendaApi.Api.Errors;
using TiendaApi.Api.MediatR.Productos.Commands;
using TiendaApi.Api.Models;
using TiendaApi.Api.Repositories.Productos;
using TiendaApi.Api.Services.Cache;

namespace TiendaApi.Tests.Unit.MediatR.Productos;

public class UpdateProductoPartialCommandHandlerTests {
    [Test]
    public async Task Handle_ProductoExistente_ActualizaSoloCamposProporcionados() {
        var repository = new Mock<IProductoRepository>();
        var mediator = new Mock<IMediator>();
        var cacheService = new Mock<ICacheService>();
        repository.Setup(r => r.FindByIdAsync(1))
            .ReturnsAsync(new Producto { Id = 1, Nombre = "Old", Precio = 100m, Stock = 5 });
        repository.Setup(r => r.UpdateAsync(It.IsAny<Producto>())).ReturnsAsync((Producto p) => p);

        var dto = new ProductoPatchDto { Nombre = "New Name" };
        var outputCacheStore = new Mock<IOutputCacheStore>();
        var handler = new UpdateProductoPartialCommandHandler(repository.Object, mediator.Object, cacheService.Object,
            outputCacheStore.Object);

        Result<ProductoDto, DomainError> result =
            await handler.Handle(new UpdateProductoPartialCommand(1, dto), CancellationToken.None);

        var x = result switch {
            ProductoDto v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        x.Nombre.Should().Be("New Name");
    }

    [Test]
    public async Task Handle_ProductoNoExiste_DevuelveNotFound() {
        var repository = new Mock<IProductoRepository>();
        var mediator = new Mock<IMediator>();
        var cacheService = new Mock<ICacheService>();
        repository.Setup(r => r.FindByIdAsync(999)).ReturnsAsync((Producto?)null);

        var dto = new ProductoPatchDto { Nombre = "New Name" };
        var outputCacheStore = new Mock<IOutputCacheStore>();
        var handler = new UpdateProductoPartialCommandHandler(repository.Object, mediator.Object, cacheService.Object,
            outputCacheStore.Object);

        Result<ProductoDto, DomainError> result =
            await handler.Handle(new UpdateProductoPartialCommand(999, dto), CancellationToken.None);

        (result is DomainError).Should().BeTrue("se esperaba error");
    }
}
