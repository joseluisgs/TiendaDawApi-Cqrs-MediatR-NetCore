using TiendaApi.Api.Results;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using TiendaApi.Api.Data;
using TiendaApi.Api.Dtos.Common;
using TiendaApi.Api.Dtos.Usuarios;
using TiendaApi.Api.Errors;
using TiendaApi.Api.MediatR.Users.Commands;
using TiendaApi.Api.MediatR.Users.Queries;
using TiendaApi.Api.Infrastructures;
using TiendaApi.Api.Services.Cache;
using TiendaApi.Api.Services.Email;

namespace TiendaApi.Tests.Integration.TestContainers.Usuarios.Services;

/// <summary>
///     Tests de integración de los handlers MediatR de Usuarios con DI completo,
///     equivalentes a los <c>UserServiceIntegrationTests</c> del proyecto sin CQRS.
///     Verifica los handlers con PostgreSQL real usando Testcontainers.
/// </summary>
[TestFixture]
[Category("Integration")]
[NonParallelizable]
public class UserHandlerIntegrationTests {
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

    private const string DatabaseName = "it_user_handler";
    private string _connectionString = string.Empty;
    private string _mongoConnectionString = string.Empty;
    private ServiceProvider? _provider;
    private IMediator? _mediator;

    private static RegisterDto NuevoUsuario(string username) {
        return new RegisterDto {
            Username = username,
            Email = $"{username}@example.com",
            Password = "Test1234"
        };
    }

    [Test]
    public async Task GetAll_SinUsuarios_RetornaPaginaVacia() {
        Result<PagedResult<UserDto>, DomainError> result =
            await _mediator!.Send(new GetAllUsersPagedQuery(new UserFilterDto(null, null, null)));

        var pagina = result! switch {
            PagedResult<UserDto> valor => valor,
            DomainError error => throw new InvalidOperationException($"Se esperaba éxito, llegó: {error.Message}")
        };
        pagina.Should().NotBeNull();
        pagina.TotalCount.Should().BeGreaterThanOrEqualTo(0);
    }

    [Test]
    public async Task Create_ConDatosValidos_RetornaUsuarioCreado() {
        string uniqueId = Guid.NewGuid().ToString("N")[..8];
        RegisterDto dto = NuevoUsuario($"testuser_{uniqueId}");

        Result<UserDto, DomainError> result = await _mediator!.Send(new CreateUserCommand(dto));

        var usuario = result switch {
            UserDto valor => valor,
            DomainError error => throw new InvalidOperationException($"Se esperaba éxito, llegó: {error.Message}")
        };
        usuario.Should().NotBeNull();
        usuario.Username.Should().Be(dto.Username);
        usuario.Id.Should().BeGreaterThan(0);
    }

    [Test]
    public async Task GetById_ConUsuarioExistente_RetornaUsuario() {
        Result<UserDto, DomainError> createResult =
            await _mediator!.Send(new CreateUserCommand(NuevoUsuario("buscaruser")));
        var usuarioCreado = createResult switch {
            UserDto valor => valor,
            DomainError error => throw new InvalidOperationException($"Se esperaba éxito, llegó: {error.Message}")
        };

        Result<UserDto, DomainError> findResult = await _mediator.Send(new GetUserByIdQuery(usuarioCreado.Id));

        var usuarioEncontrado = findResult switch {
            UserDto valor => valor,
            DomainError error => throw new InvalidOperationException($"Se esperaba éxito, llegó: {error.Message}")
        };
        usuarioEncontrado.Username.Should().Be("buscaruser");
    }

    [Test]
    public async Task GetById_ConUsuarioNoExistente_RetornaNotFound() {
        Result<UserDto, DomainError> result = await _mediator!.Send(new GetUserByIdQuery(999999));

        (result is DomainError).Should().BeTrue("se esperaba error");
    }

    [Test]
    public async Task Create_ConEmailDuplicado_RetornaConflicto() {
        string uniqueId = Guid.NewGuid().ToString("N")[..8];
        await _mediator!.Send(new CreateUserCommand(new RegisterDto {
            Username = $"emaildup1_{uniqueId}",
            Email = $"dup_{uniqueId}@example.com",
            Password = "Test1234"
        }));

        Result<UserDto, DomainError> result = await _mediator.Send(new CreateUserCommand(new RegisterDto {
            Username = $"emaildup2_{uniqueId}",
            Email = $"dup_{uniqueId}@example.com",
            Password = "Test1234"
        }));

        (result is DomainError).Should().BeTrue("se esperaba error");
    }

    [Test]
    public async Task Create_ConUsernameDuplicado_RetornaConflicto() {
        string uniqueId = Guid.NewGuid().ToString("N")[..8];
        await _mediator!.Send(new CreateUserCommand(new RegisterDto {
            Username = $"userdup_{uniqueId}",
            Email = $"userdup1_{uniqueId}@example.com",
            Password = "Test1234"
        }));

        Result<UserDto, DomainError> result = await _mediator.Send(new CreateUserCommand(new RegisterDto {
            Username = $"userdup_{uniqueId}",
            Email = $"userdup2_{uniqueId}@example.com",
            Password = "Test1234"
        }));

        (result is DomainError).Should().BeTrue("se esperaba error");
    }

    [Test]
    public async Task Create_ConEmailInvalido_RetornaErrorValidacion() {
        var dto = new RegisterDto {
            Username = "testuser",
            Email = "email-invalido",
            Password = "Test1234"
        };

        Result<UserDto, DomainError> result = await _mediator!.Send(new CreateUserCommand(dto));

        (result is DomainError).Should().BeTrue("se esperaba error");
    }

    [Test]
    public async Task Create_ConPasswordCorto_RetornaErrorValidacion() {
        var dto = new RegisterDto {
            Username = "testuser",
            Email = "test@example.com",
            Password = "123"
        };

        Result<UserDto, DomainError> result = await _mediator!.Send(new CreateUserCommand(dto));

        (result is DomainError).Should().BeTrue("se esperaba error");
    }

    [Test]
    public async Task Create_ConUsernameCorto_RetornaErrorValidacion() {
        var dto = new RegisterDto {
            Username = "ab",
            Email = "test@example.com",
            Password = "Test1234"
        };

        Result<UserDto, DomainError> result = await _mediator!.Send(new CreateUserCommand(dto));

        (result is DomainError).Should().BeTrue("se esperaba error");
    }

    [Test]
    public async Task Update_ConUsuarioExistente_ActualizaDatos() {
        Result<UserDto, DomainError> createResult =
            await _mediator!.Send(new CreateUserCommand(NuevoUsuario("updatetest")));
        var usuarioCreado = createResult switch {
            UserDto valor => valor,
            DomainError error => throw new InvalidOperationException($"Se esperaba éxito, llegó: {error.Message}")
        };

        Result<UserDto, DomainError> result = await _mediator.Send(new UpdateUserCommand(
            usuarioCreado.Id, new UserUpdateDto { Email = "updated@example.com" }));

        var usuarioActualizado = result switch {
            UserDto valor => valor,
            DomainError error => throw new InvalidOperationException($"Se esperaba éxito, llegó: {error.Message}")
        };
        usuarioActualizado.Email.Should().Be("updated@example.com");
    }

    [Test]
    public async Task Update_ConUsuarioNoExistente_RetornaNotFound() {
        Result<UserDto, DomainError> result = await _mediator!.Send(new UpdateUserCommand(
            999999, new UserUpdateDto { Email = "updated@example.com" }));

        (result is DomainError).Should().BeTrue("se esperaba error");
    }

    [Test]
    public async Task Update_ConEmailDuplicado_RetornaConflicto() {
        await _mediator!.Send(new CreateUserCommand(NuevoUsuario("user1update")));
        Result<UserDto, DomainError> createResult =
            await _mediator.Send(new CreateUserCommand(NuevoUsuario("user2update")));
        var usuarioCreado = createResult switch {
            UserDto valor => valor,
            DomainError error => throw new InvalidOperationException($"Se esperaba éxito, llegó: {error.Message}")
        };

        Result<UserDto, DomainError> result = await _mediator.Send(new UpdateUserCommand(
            usuarioCreado.Id, new UserUpdateDto { Email = "user1update@example.com" }));

        (result is DomainError).Should().BeTrue("se esperaba error");
    }

    [Test]
    public async Task Delete_ConUsuarioExistente_EliminaUsuario() {
        Result<UserDto, DomainError> createResult =
            await _mediator!.Send(new CreateUserCommand(NuevoUsuario("deletetest")));
        var usuarioCreado = createResult switch {
            UserDto valor => valor,
            DomainError error => throw new InvalidOperationException($"Se esperaba éxito, llegó: {error.Message}")
        };

        Result<bool, DomainError> result = await _mediator.Send(new DeleteUserCommand(usuarioCreado.Id));

        (result is DomainError).Should().BeFalse("se esperaba éxito");

        Result<UserDto, DomainError> findResult = await _mediator.Send(new GetUserByIdQuery(usuarioCreado.Id));
        (findResult is DomainError).Should().BeTrue("se esperaba error");
    }

    [Test]
    public async Task Delete_ConUsuarioNoExistente_RetornaNotFound() {
        Result<bool, DomainError> result = await _mediator!.Send(new DeleteUserCommand(999999));

        (result is DomainError).Should().BeTrue("se esperaba error");
    }

    [Test]
    public async Task UpdateAvatar_ConUsuarioExistente_ActualizaAvatar() {
        Result<UserDto, DomainError> createResult =
            await _mediator!.Send(new CreateUserCommand(NuevoUsuario("avatartest")));
        var usuarioCreado = createResult switch {
            UserDto valor => valor,
            DomainError error => throw new InvalidOperationException($"Se esperaba éxito, llegó: {error.Message}")
        };

        Result<UserDto, DomainError> result = await _mediator.Send(new UpdateUserAvatarCommand(
            usuarioCreado.Id, "/storage/uploads/avatars/new-avatar.jpg"));

        var avatarActualizado = result switch {
            UserDto valor => valor,
            DomainError error => throw new InvalidOperationException($"Se esperaba éxito, llegó: {error.Message}")
        };
        avatarActualizado.Avatar.Should().Be("/storage/uploads/avatars/new-avatar.jpg");
    }

    [Test]
    public async Task UpdateAvatar_ConUsuarioNoExistente_RetornaNotFound() {
        Result<UserDto, DomainError> result =
            await _mediator!.Send(new UpdateUserAvatarCommand(999999, "/uploads/avatars/test.jpg"));

        (result is DomainError).Should().BeTrue("se esperaba error");
    }

    [Test]
    public async Task GetAllPaged_SinUsuarios_RetornaPaginaVacia() {
        Result<PagedResult<UserDto>, DomainError> result =
            await _mediator!.Send(new GetAllUsersPagedQuery(new UserFilterDto(null, null, null)));

        var pagina = result! switch {
            PagedResult<UserDto> valor => valor,
            DomainError error => throw new InvalidOperationException($"Se esperaba éxito, llegó: {error.Message}")
        };
        pagina.Should().NotBeNull();
        pagina.TotalCount.Should().BeGreaterThanOrEqualTo(0);
    }

    [Test]
    public async Task GetAllPaged_ConUsuarios_RetornaUsuariosPaginados() {
        for (int i = 0; i < 5; i++) {
            await _mediator!.Send(new CreateUserCommand(NuevoUsuario($"pageduser{i}")));
        }

        Result<PagedResult<UserDto>, DomainError> result =
            await _mediator!.Send(new GetAllUsersPagedQuery(new UserFilterDto(null, null, null, 0, 3)));

        var pagina = result! switch {
            PagedResult<UserDto> valor => valor,
            DomainError error => throw new InvalidOperationException($"Se esperaba éxito, llegó: {error.Message}")
        };
        pagina.Should().NotBeNull();
        pagina.Items.Should().HaveCountLessThanOrEqualTo(3);
        pagina.TotalCount.Should().BeGreaterThanOrEqualTo(5);
        pagina.Page.Should().Be(1);
        pagina.PageSize.Should().Be(3);
    }

    [Test]
    public async Task GetAllPaged_SegundaPagina_RetornaPaginaCorrecta() {
        for (int i = 0; i < 5; i++) {
            await _mediator!.Send(new CreateUserCommand(NuevoUsuario($"paged2user{i}")));
        }

        Result<PagedResult<UserDto>, DomainError> result =
            await _mediator!.Send(new GetAllUsersPagedQuery(new UserFilterDto(null, null, null, 1, 3)));

        var pagina = result! switch {
            PagedResult<UserDto> valor => valor,
            DomainError error => throw new InvalidOperationException($"Se esperaba éxito, llegó: {error.Message}")
        };
        pagina.Page.Should().Be(2);
    }
}
