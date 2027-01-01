using TiendaApi.Api.Results;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using TiendaApi.Api.Data;
using TiendaApi.Api.Dtos.Common;
using TiendaApi.Api.Dtos.Productos;
using TiendaApi.Api.Errors;
using TiendaApi.Api.MediatR.Productos.Commands;
using TiendaApi.Api.MediatR.Productos.Queries;
using TiendaApi.Api.GraphQL.Publishers;
using TiendaApi.Api.Infrastructures;
using TiendaApi.Api.Models;
using TiendaApi.Api.Realtime.Productos;
using TiendaApi.Api.Repositories.Categorias;
using TiendaApi.Api.Repositories.Historial;
using TiendaApi.Api.Services.Cache;
using TiendaApi.Api.Services.Email;
using TiendaApi.Api.Services.Productos;
using TiendaApi.Api.Services.Storage;

namespace TiendaApi.Tests.Integration.TestContainers.Productos.Services;

/// <summary>
///     Tests de integración de los handlers MediatR de Productos con DI completo,
///     equivalentes a los <c>ProductoServiceIntegrationTests</c> del proyecto sin CQRS.
///     🎓 Flujo real: command → PostgreSQL → notificación → read model MongoDB → query.
/// </summary>
[TestFixture]
[Category("Integration")]
[NonParallelizable]
public class ProductoHandlerIntegrationTests {
    [OneTimeSetUp]
    public async Task OneTimeSetup() {
        _connectionString = await AssemblyContainerFixture.CreatePostgresDatabaseAsync(DatabaseName);
        _mongoConnectionString = AssemblyContainerFixture.MongoConnectionString;
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDown() {
        await AssemblyContainerFixture.DropPostgresDatabaseAsync(DatabaseName);
        AssemblyContainerFixture.DropMongoDatabase(DatabaseName);
    }

    [SetUp]
    public async Task Setup() {
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> {
                { "ConnectionStrings:DefaultConnection", _connectionString },
                { "MongoDbSettings:ConnectionString", _mongoConnectionString },
                { "MongoDbSettings:DatabaseName", DatabaseName },
                { "MongoDbSettings:ProductosCollection", "productos_read" },
                { "Cache:CategoriaCacheTTLMinutes", "10" },
                { "Cache:ProductoCacheTTLMinutes", "10" },
                { "Cache:UsuarioCacheTTLMinutes", "10" },
                { "Cache:PedidoCacheTTLMinutes", "5" },
                { "Smtp:AdminEmail", "admin@test.local" }
            }!)
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddLogging(builder => builder.SetMinimumLevel(LogLevel.Warning));
        services.AddMemoryCache();
        services.AddOutputCacheConfig();
        services.AddMvcControllers();
        services.AddFluentValidationServices();
        services.AddDatabases(configuration, Mock.Of<IWebHostEnvironment>());
        services.AddRepositories(configuration);
        // IHistorialRepository: se SOBRESCRIBE con un mock (el ultimo registro del
        // contenedor gana). AddRepositories registra el real, que exige ISession de
        // Cassandra; estos tests prueban los handlers de productos, no Cassandra
        // (la serie real la cubren los tests de integración con Testcontainers.Cassandra).
        services.AddScoped<IHistorialRepository>(sp => {
            var mockHistorial = new Mock<IHistorialRepository>();
            mockHistorial.Setup(h => h.RegistrarPrecioAsync(It.IsAny<long>(), It.IsAny<decimal>()))
                .Returns(Task.CompletedTask);
            return mockHistorial.Object;
        });
        services.AddMediatRHandlers();
        services.AddScoped<ICacheService, MemoryCacheService>();
        services.AddScoped<IEmailService, MemoryEmailService>();
        services.AddScoped<IProductoService, ProductoService>();
        services.AddSingleton(Mock.Of<IStorageService>());

        // Notificaciones de Productos: SignalR (mock), GraphQL (mock) y WebSocket (real).
        var mockClients = new Mock<IHubClients>();
        mockClients.Setup(c => c.All).Returns(Mock.Of<IClientProxy>());
        var mockHubContext = new Mock<IHubContext<ProductosHub>>();
        mockHubContext.Setup(c => c.Clients).Returns(mockClients.Object);
        services.AddSingleton(mockHubContext.Object);
        services.AddSingleton(new Mock<IEventPublisher>().Object);
        services.AddScoped<ProductosWebSocketHandler>();

        _provider = services.BuildServiceProvider();

        TiendaDbContext dbContext = _provider.GetRequiredService<TiendaDbContext>();
        await dbContext.Database.EnsureCreatedAsync();

        ICategoriaRepository categoriaRepo = _provider.GetRequiredService<ICategoriaRepository>();
        var categoria = new Categoria { Nombre = $"Test Cat {Guid.NewGuid():N}".Substring(0, 20) };
        await categoriaRepo.SaveAsync(categoria);
        _categoriaId = categoria.Id;

        _mediator = _provider.GetRequiredService<IMediator>();
    }

    [TearDown]
    public void TearDown() {
        _provider?.Dispose();
    }

    private const string DatabaseName = "it_producto_handler";
    private string _connectionString = string.Empty;
    private string _mongoConnectionString = string.Empty;
    private ServiceProvider? _provider;
    private IMediator? _mediator;
    private long _categoriaId;

    private static ProductoRequestDto NuevoProductoDto(string nombre) {
        return new ProductoRequestDto {
            Nombre = nombre,
            Descripcion = "Producto de prueba",
            Precio = 99.99m,
            Stock = 5,
            CategoriaId = 0 // se rellena en cada test con _categoriaId
        };
    }

    [Test]
    public async Task GetAll_SinProductos_RetornaResultadoPaginado() {
        var filter = new ProductoFilterDto(null, null, null, null, null);

        Result<PagedResult<ProductoDto>, DomainError> result = await _mediator!.Send(new GetAllProductosQuery(filter));

        PagedResult<ProductoDto> pagina = result switch {
            PagedResult<ProductoDto> v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        pagina.Should().NotBeNull();
        pagina.TotalCount.Should().BeGreaterThanOrEqualTo(0);
    }

    [Test]
    public async Task Create_ConDatosValidos_RetornaProductoCreado() {
        ProductoRequestDto dto = NuevoProductoDto("Laptop Test");
        dto = dto with { CategoriaId = _categoriaId };

        Result<ProductoDto, DomainError> result = await _mediator!.Send(new CreateProductoCommand(dto));

        ProductoDto productoCreado = result switch {
            ProductoDto v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        productoCreado.Should().NotBeNull();
        productoCreado.Nombre.Should().Be("Laptop Test");
        productoCreado.Id.Should().BeGreaterThan(0);
    }

    [Test]
    public async Task GetById_ConProductoExistente_RetornaProducto() {
        Result<ProductoDto, DomainError> createResult = await _mediator!.Send(new CreateProductoCommand(
            NuevoProductoDto("Buscar Test") with { CategoriaId = _categoriaId }));
        ProductoDto productoCreado = createResult switch {
            ProductoDto v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };

        Result<ProductoDto, DomainError> findResult =
            await _mediator.Send(new GetProductoByIdQuery(productoCreado.Id));

        ProductoDto productoEncontrado = findResult switch {
            ProductoDto v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        productoEncontrado.Nombre.Should().Be("Buscar Test");
    }

    [Test]
    public async Task GetById_ConProductoNoExistente_RetornaNotFound() {
        Result<ProductoDto, DomainError> result = await _mediator!.Send(new GetProductoByIdQuery(999999));

        (result is DomainError).Should().BeTrue("se esperaba error");
    }

    [Test]
    public async Task Update_ConDatosValidos_RetornaProductoActualizado() {
        Result<ProductoDto, DomainError> createResult = await _mediator!.Send(new CreateProductoCommand(
            NuevoProductoDto("Original") with { CategoriaId = _categoriaId }));
        ProductoDto productoCreado = createResult switch {
            ProductoDto v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };

        var updateDto = new ProductoRequestDto {
            Nombre = "Actualizado",
            Descripcion = "Producto actualizado",
            Precio = 149.99m,
            Stock = 10,
            CategoriaId = _categoriaId
        };
        Result<ProductoDto, DomainError> updateResult =
            await _mediator.Send(new UpdateProductoCommand(productoCreado.Id, updateDto));

        ProductoDto productoActualizado = updateResult switch {
            ProductoDto v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        productoActualizado.Nombre.Should().Be("Actualizado");
    }

    [Test]
    public async Task Delete_ConProductoExistente_RetornaExito() {
        Result<ProductoDto, DomainError> createResult = await _mediator!.Send(new CreateProductoCommand(
            NuevoProductoDto("Eliminar Test") with { CategoriaId = _categoriaId }));
        ProductoDto productoCreado = createResult switch {
            ProductoDto v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };

        Result<bool, DomainError> deleteResult = await _mediator.Send(new DeleteProductoCommand(productoCreado.Id));

        (deleteResult is DomainError).Should().BeFalse("se esperaba éxito");

        Result<ProductoDto, DomainError> findResult =
            await _mediator.Send(new GetProductoByIdQuery(productoCreado.Id));
        (findResult is DomainError).Should().BeTrue("se esperaba error");
    }

    [Test]
    public async Task Create_ConPrecioCero_RetornaErrorValidacion() {
        var dto = new ProductoRequestDto {
            Nombre = "Producto Precio Cero",
            Descripcion = "No debería crearse",
            Precio = 0m,
            Stock = 10,
            CategoriaId = _categoriaId
        };

        Result<ProductoDto, DomainError> result = await _mediator!.Send(new CreateProductoCommand(dto));

        (result is DomainError).Should().BeTrue("se esperaba error");
    }

    [Test]
    public async Task Create_ConStockNegativo_RetornaErrorValidacion() {
        var dto = new ProductoRequestDto {
            Nombre = "Producto Stock Negativo",
            Descripcion = "No debería crearse",
            Precio = 99.99m,
            Stock = -1,
            CategoriaId = _categoriaId
        };

        Result<ProductoDto, DomainError> result = await _mediator!.Send(new CreateProductoCommand(dto));

        (result is DomainError).Should().BeTrue("se esperaba error");
    }
}
