using TiendaApi.Api.Results;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using TiendaApi.Api.Data;
using TiendaApi.Api.Dtos.Categorias;
using TiendaApi.Api.Dtos.Common;
using TiendaApi.Api.Errors;
using TiendaApi.Api.MediatR.Categorias.Commands;
using TiendaApi.Api.MediatR.Categorias.Queries;
using TiendaApi.Api.Infrastructures;
using TiendaApi.Api.Services.Cache;
using TiendaApi.Api.Services.Email;

namespace TiendaApi.Tests.Integration.TestContainers.Categorias.Services;

/// <summary>
///     Tests de integración de los handlers MediatR de Categorías con DI completo,
///     equivalentes a los <c>CategoriaServiceIntegrationTests</c> del proyecto sin CQRS.
///     Verifica los handlers con PostgreSQL + MongoDB reales usando Testcontainers.
///     🎓 El Controller envía al Mediator; aquí se envía igual que en producción.
/// </summary>
[TestFixture]
[Category("Integration")]
[NonParallelizable]
public class CategoriaHandlerIntegrationTests {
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
        services.AddMediatRHandlers();
        services.AddScoped<ICacheService, MemoryCacheService>();
        services.AddScoped<IEmailService, MemoryEmailService>();

        _provider = services.BuildServiceProvider();

        TiendaDbContext dbContext = _provider.GetRequiredService<TiendaDbContext>();
        await dbContext.Database.EnsureCreatedAsync();

        _mediator = _provider.GetRequiredService<IMediator>();
    }

    [TearDown]
    public void TearDown() {
        _provider?.Dispose();
    }

    private const string DatabaseName = "it_categoria_handler";
    private string _connectionString = string.Empty;
    private string _mongoConnectionString = string.Empty;
    private ServiceProvider? _provider;
    private IMediator? _mediator;

    [Test]
    public async Task GetAll_SinCategorias_RetornaResultadoPaginado() {
        Result<PagedResult<CategoriaDto>, DomainError> result =
            await _mediator!.Send(new GetAllCategoriasQuery(new CategoriaFilterDto()));

        PagedResult<CategoriaDto> pagina = result! switch {
            PagedResult<CategoriaDto> v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        pagina.Should().NotBeNull();
        pagina.TotalCount.Should().BeGreaterThanOrEqualTo(0);
    }

    [Test]
    public async Task Create_ConDatosValidos_RetornaCategoriaCreada() {
        var dto = new CategoriaRequestDto { Nombre = "Electronica Test" };

        Result<CategoriaDto, DomainError> result = await _mediator!.Send(new CreateCategoriaCommand(dto));

        CategoriaDto categoria = result switch {
            CategoriaDto v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        categoria.Should().NotBeNull();
        categoria.Nombre.Should().Be("Electronica Test");
        categoria.Id.Should().BeGreaterThan(0);
    }

    [Test]
    public async Task GetById_ConCategoriaExistente_RetornaCategoria() {
        Result<CategoriaDto, DomainError> createResult = await _mediator!.Send(
            new CreateCategoriaCommand(new CategoriaRequestDto { Nombre = "Buscar Test" }));

        CategoriaDto creado = createResult switch {
            CategoriaDto v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };

        Result<CategoriaDto, DomainError> findResult =
            await _mediator.Send(new GetCategoriaByIdQuery(creado.Id));

        CategoriaDto encontrada = findResult switch {
            CategoriaDto v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        encontrada.Nombre.Should().Be("Buscar Test");
    }

    [Test]
    public async Task GetById_ConCategoriaNoExistente_RetornaNotFound() {
        Result<CategoriaDto, DomainError> result = await _mediator!.Send(new GetCategoriaByIdQuery(999999));

        (result is DomainError).Should().BeTrue("se esperaba error");
    }

    [Test]
    public async Task Update_ConDatosValidos_RetornaCategoriaActualizada() {
        Result<CategoriaDto, DomainError> createResult = await _mediator!.Send(
            new CreateCategoriaCommand(new CategoriaRequestDto { Nombre = "Original" }));

        CategoriaDto creado = createResult switch {
            CategoriaDto v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };

        Result<CategoriaDto, DomainError> updateResult = await _mediator.Send(
            new UpdateCategoriaCommand(creado.Id, new CategoriaRequestDto { Nombre = "Actualizado" }));

        CategoriaDto actualizada = updateResult switch {
            CategoriaDto v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        actualizada.Nombre.Should().Be("Actualizado");
    }

    [Test]
    public async Task Delete_ConCategoriaExistente_RetornaExito() {
        Result<CategoriaDto, DomainError> createResult = await _mediator!.Send(
            new CreateCategoriaCommand(new CategoriaRequestDto { Nombre = "Eliminar Test" }));

        CategoriaDto creado = createResult switch {
            CategoriaDto v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };

        Result<bool, DomainError> deleteResult = await _mediator.Send(new DeleteCategoriaCommand(creado.Id));

        (deleteResult is DomainError).Should().BeFalse("se esperaba éxito");

        Result<CategoriaDto, DomainError> findResult =
            await _mediator.Send(new GetCategoriaByIdQuery(creado.Id));
        (findResult is DomainError).Should().BeTrue("se esperaba error");
    }

    [Test]
    public async Task Create_ConNombreDuplicado_RetornaConflicto() {
        var dto = new CategoriaRequestDto { Nombre = "Duplicado Test" };
        await _mediator!.Send(new CreateCategoriaCommand(dto));

        Result<CategoriaDto, DomainError> result = await _mediator.Send(new CreateCategoriaCommand(dto));

        (result is DomainError).Should().BeTrue("se esperaba error");
    }

    [Test]
    public async Task GetAll_ConFiltro_RetornaResultadosPaginados() {
        for (int i = 0; i < 5; i++) {
            await _mediator!.Send(new CreateCategoriaCommand(
                new CategoriaRequestDto { Nombre = $"Paged Test {i}" }));
        }

        var filter = new CategoriaFilterDto { Page = 1, Size = 3 };
        Result<PagedResult<CategoriaDto>, DomainError>
            result = await _mediator!.Send(new GetAllCategoriasQuery(filter));

        PagedResult<CategoriaDto> pagina = result! switch {
            PagedResult<CategoriaDto> v => v,
            DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
        };
        pagina.Items.Should().HaveCount(3);
        pagina.TotalCount.Should().BeGreaterThanOrEqualTo(5);
    }
}
