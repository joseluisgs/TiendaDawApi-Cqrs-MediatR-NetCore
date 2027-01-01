using TiendaApi.Api.Results;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.AspNetCore.OutputCaching;
using Moq;
using TiendaApi.Api.Dtos.Productos;
using TiendaApi.Api.Errors;
using TiendaApi.Api.MediatR.Productos.Commands;
using TiendaApi.Api.MediatR.Productos.Notifications;
using TiendaApi.Api.Models;
using TiendaApi.Api.Repositories.Categorias;
using TiendaApi.Api.Repositories.Productos;
using TiendaApi.Api.Services.Cache;

namespace TiendaApi.Tests.Unit.MediatR.Productos;

public class CreateProductoCommandHandlerTests {
    [Test]
    public async Task Handle_ComandoValido_DevuelveSuccessYPublicaNotification() {
        var repository = new Mock<IProductoRepository>();
        var categoriaRepository = new Mock<ICategoriaRepository>();
        var validator = new Mock<IValidator<ProductoRequestDto>>();
        var mediator = new Mock<IMediator>();
        var cacheService = new Mock<ICacheService>();
        var dto = new ProductoRequestDto { Nombre = "Laptop", Precio = 10m, Stock = 2, CategoriaId = 1 };
        validator.Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>())).ReturnsAsync(new ValidationResult());
        categoriaRepository.Setup(r => r.FindByIdAsync(1))
            .ReturnsAsync(new Categoria { Id = 1, Nombre = "Electrónica" });
        repository.Setup(r => r.SaveAsync(It.IsAny<Producto>())).ReturnsAsync(new Producto
            { Id = 1, Nombre = "Laptop", Precio = 10m, Stock = 2, CategoriaId = 1 });
        var outputCacheStore = new Mock<IOutputCacheStore>();
        var handler = new CreateProductoCommandHandler(repository.Object, categoriaRepository.Object, validator.Object,
            mediator.Object, cacheService.Object, outputCacheStore.Object);

        Result<ProductoDto, DomainError> result =
            await handler.Handle(new CreateProductoCommand(dto), CancellationToken.None);

        (result is DomainError).Should().BeFalse("se esperaba éxito");
        mediator.Verify(m => m.Publish(It.IsAny<ProductoCreadoNotification>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task Handle_ValidacionFalla_DevuelveValidationErrorSinLlamarRepositorio() {
        var repository = new Mock<IProductoRepository>();
        var categoriaRepository = new Mock<ICategoriaRepository>();
        var validator = new Mock<IValidator<ProductoRequestDto>>();
        var mediator = new Mock<IMediator>();
        var cacheService = new Mock<ICacheService>();
        var dto = new ProductoRequestDto { Nombre = "", Precio = 10m, Stock = 2, CategoriaId = 1 };
        validator.Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult([new ValidationFailure("Nombre", "obligatorio")]));
        var outputCacheStore = new Mock<IOutputCacheStore>();
        var handler = new CreateProductoCommandHandler(repository.Object, categoriaRepository.Object, validator.Object,
            mediator.Object, cacheService.Object, outputCacheStore.Object);

        Result<ProductoDto, DomainError> result =
            await handler.Handle(new CreateProductoCommand(dto), CancellationToken.None);

        (result is DomainError).Should().BeTrue("se esperaba error");
        repository.Verify(r => r.SaveAsync(It.IsAny<Producto>()), Times.Never);
        mediator.Verify(m => m.Publish(It.IsAny<ProductoCreadoNotification>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
