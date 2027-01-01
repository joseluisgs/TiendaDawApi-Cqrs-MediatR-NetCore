using TiendaApi.Api.Results;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using Moq;
using TiendaApi.Api.Dtos.Usuarios;
using TiendaApi.Api.Errors;
using TiendaApi.Api.Models;
using TiendaApi.Api.Repositories.Auth;
using TiendaApi.Api.Repositories.Usuarios;
using TiendaApi.Api.Services.Auth;

namespace TiendaApi.Tests.Unit.Services.Auth;

/// <summary>
///     Tests unitarios para AuthService usando Patrón Result.
/// </summary>
[TestFixture]
[Category("Unit")]
[Category("Service")]
[Category("Auth")]
public class AuthServiceTests {
    [SetUp]
    public void Setup() {
        _mockUserRepository = new Mock<IUserRepository>();
        _mockJwtService = new Mock<IJwtService>();
        _mockLogger = new Mock<ILogger<AuthService>>();
        _mockRegisterValidator = new Mock<IValidator<RegisterDto>>();
        _mockLoginValidator = new Mock<IValidator<LoginDto>>();

        // Configuración por defecto: validación pasa
        _mockRegisterValidator.Setup(v => v.ValidateAsync(It.IsAny<RegisterDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        _mockLoginValidator.Setup(v => v.ValidateAsync(It.IsAny<LoginDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        // Mock de JWT siempre retorna un token
        _mockJwtService.Setup(x => x.GenerateToken(It.IsAny<User>()))
            .Returns("test-jwt-token");

        CreateService();
    }

    private Mock<IUserRepository> _mockUserRepository = null!;
    private Mock<IJwtService> _mockJwtService = null!;
    private Mock<ILogger<AuthService>> _mockLogger = null!;
    private Mock<IValidator<RegisterDto>> _mockRegisterValidator = null!;
    private Mock<IValidator<LoginDto>> _mockLoginValidator = null!;
    private IAuthService _authService = null!;

    private void CreateService() {
        _authService = new AuthService(
            _mockUserRepository.Object,
            new Mock<IUserLoginRepository>().Object,
            _mockJwtService.Object,
            _mockLogger.Object,
            _mockRegisterValidator.Object,
            _mockLoginValidator.Object
        );
    }

    [Test]
    public async Task SignUpAsync_ConDatosValidos_DebeRetornarExito() {
        var registerDto = new RegisterDto {
            Username = "newuser",
            Email = "newuser@test.com",
            Password = "Password123!"
        };

        _mockUserRepository.Setup(x => x.FindByUsernameAsync(It.IsAny<string>()))
            .ReturnsAsync((User?)null);

        _mockUserRepository.Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((User?)null);

        var savedUser = new User {
            Id = 1,
            UserName = registerDto.Username,
            Email = registerDto.Email,
            PasswordHash = "hashedpassword",
            Role = UserRoles.USER,
            CreatedAt = DateTime.UtcNow
        };

        _mockUserRepository.Setup(x => x.SaveAsync(It.IsAny<User>()))
            .ReturnsAsync(savedUser);

        Result<AuthResponseDto, DomainError> result = await _authService.SignUpAsync(registerDto);

        var respuesta = result switch {
            AuthResponseDto valor => valor,
            DomainError error => throw new InvalidOperationException($"Se esperaba éxito, llegó: {error.Message}")
        };
        respuesta.Token.Should().Be("test-jwt-token");
        respuesta.User.Username.Should().Be("newuser");
        respuesta.User.Email.Should().Be("newuser@test.com");
        respuesta.User.Role.Should().Be(UserRoles.USER);
    }

    [Test]
    public async Task SignUpAsync_ConUsernameVacio_DebeRetornarErrorValidacion() {
        var registerDto = new RegisterDto {
            Username = "",
            Email = "test@test.com",
            Password = "Password123!"
        };

        // Configurar validator para que falle
        _mockRegisterValidator.Setup(v => v.ValidateAsync(registerDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(new[] {
                new ValidationFailure("Username", "El nombre de usuario es obligatorio")
            }));

        Result<AuthResponseDto, DomainError> result = await _authService.SignUpAsync(registerDto);

        if (result is not DomainError error) throw new InvalidOperationException("Se esperaba un error");
        error.Should().BeOfType<ValidationError>();
        ((ValidationError)error).ValidationErrors.Should().ContainKey("Username");
    }

    [Test]
    public async Task SignUpAsync_ConUsernameCorto_DebeRetornarErrorValidacion() {
        var registerDto = new RegisterDto {
            Username = "ab",
            Email = "test@test.com",
            Password = "Password123!"
        };

        _mockRegisterValidator.Setup(v => v.ValidateAsync(registerDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(new[] {
                new ValidationFailure("Username", "El nombre de usuario debe tener al menos 3 caracteres")
            }));

        Result<AuthResponseDto, DomainError> result = await _authService.SignUpAsync(registerDto);

        if (result is not DomainError error) throw new InvalidOperationException("Se esperaba un error");
        error.Should().BeOfType<ValidationError>();
        ((ValidationError)error).ValidationErrors.Should().ContainKey("Username");
    }

    [Test]
    public async Task SignUpAsync_ConEmailInvalido_DebeRetornarErrorValidacion() {
        var registerDto = new RegisterDto {
            Username = "testuser",
            Email = "invalidemail",
            Password = "Password123!"
        };

        _mockRegisterValidator.Setup(v => v.ValidateAsync(registerDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(new[] {
                new ValidationFailure("Email", "Debe ser un correo electrónico válido")
            }));

        Result<AuthResponseDto, DomainError> result = await _authService.SignUpAsync(registerDto);

        if (result is not DomainError error) throw new InvalidOperationException("Se esperaba un error");
        error.Should().BeOfType<ValidationError>();
        ((ValidationError)error).ValidationErrors.Should().ContainKey("Email");
    }

    [Test]
    public async Task SignUpAsync_ConPasswordCorto_DebeRetornarErrorValidacion() {
        var registerDto = new RegisterDto {
            Username = "testuser",
            Email = "test@test.com",
            Password = "12345"
        };

        _mockRegisterValidator.Setup(v => v.ValidateAsync(registerDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(new[] {
                new ValidationFailure("Password", "La contraseña debe tener al menos 8 caracteres")
            }));

        Result<AuthResponseDto, DomainError> result = await _authService.SignUpAsync(registerDto);

        if (result is not DomainError error) throw new InvalidOperationException("Se esperaba un error");
        error.Should().BeOfType<ValidationError>();
        ((ValidationError)error).ValidationErrors.Should().ContainKey("Password");
    }

    [Test]
    public async Task SignUpAsync_ConUsernameDuplicado_DebeRetornarConflicto() {
        var registerDto = new RegisterDto {
            Username = "existinguser",
            Email = "new@test.com",
            Password = "Password123!"
        };

        var existingUser = new User {
            Id = 1,
            UserName = "existinguser",
            Email = "existing@test.com"
        };

        _mockUserRepository.Setup(x => x.FindByUsernameAsync("existinguser"))
            .ReturnsAsync(existingUser);

        Result<AuthResponseDto, DomainError> result = await _authService.SignUpAsync(registerDto);

        if (result is not DomainError error) throw new InvalidOperationException("Se esperaba un error");
        error.Should().BeOfType<ConflictError>();
        error.Message.Should().Contain("Ya existe un nombre de usuario con el valor");
    }

    [Test]
    public async Task SignUpAsync_ConEmailDuplicado_DebeRetornarConflicto() {
        var registerDto = new RegisterDto {
            Username = "newuser",
            Email = "existing@test.com",
            Password = "Password123!"
        };

        _mockUserRepository.Setup(x => x.FindByUsernameAsync(It.IsAny<string>()))
            .ReturnsAsync((User?)null);

        var existingUser = new User {
            Id = 1,
            UserName = "existinguser",
            Email = "existing@test.com"
        };

        _mockUserRepository.Setup(x => x.FindByEmailAsync("existing@test.com"))
            .ReturnsAsync(existingUser);

        Result<AuthResponseDto, DomainError> result = await _authService.SignUpAsync(registerDto);

        if (result is not DomainError error) throw new InvalidOperationException("Se esperaba un error");
        error.Should().BeOfType<ConflictError>();
        error.Message.Should().Contain("Ya existe un email con el valor");
    }

    [Test]
    public async Task SignInAsync_ConCredencialesValidas_DebeRetornarExito() {
        var loginDto = new LoginDto {
            Username = "testuser",
            Password = "Password123!"
        };

        string passwordHash = BCrypt.Net.BCrypt.HashPassword("Password123!", 11);

        var user = new User {
            Id = 1,
            UserName = "testuser",
            Email = "test@test.com",
            PasswordHash = passwordHash,
            Role = UserRoles.USER,
            CreatedAt = DateTime.UtcNow
        };

        _mockUserRepository.Setup(x => x.FindByUsernameAsync("testuser"))
            .ReturnsAsync(user);

        Result<AuthResponseDto, DomainError> result = await _authService.SignInAsync(loginDto);

        var respuesta = result switch {
            AuthResponseDto valor => valor,
            DomainError error => throw new InvalidOperationException($"Se esperaba éxito, llegó: {error.Message}")
        };
        respuesta.Token.Should().Be("test-jwt-token");
        respuesta.User.Username.Should().Be("testuser");
    }

    [Test]
    public async Task SignInAsync_ConUsernameVacio_DebeRetornarErrorValidacion() {
        var loginDto = new LoginDto {
            Username = "",
            Password = "Password123!"
        };

        _mockLoginValidator.Setup(v => v.ValidateAsync(loginDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(new[] {
                new ValidationFailure("Username", "El nombre de usuario es obligatorio")
            }));

        Result<AuthResponseDto, DomainError> result = await _authService.SignInAsync(loginDto);

        if (result is not DomainError error) throw new InvalidOperationException("Se esperaba un error");
        error.Should().BeOfType<ValidationError>();
        ((ValidationError)error).ValidationErrors.Should().ContainKey("Username");
    }

    [Test]
    public async Task SignInAsync_ConPasswordVacio_DebeRetornarErrorValidacion() {
        var loginDto = new LoginDto {
            Username = "testuser",
            Password = ""
        };

        _mockLoginValidator.Setup(v => v.ValidateAsync(loginDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(new[] {
                new ValidationFailure("Password", "La contraseña es obligatoria")
            }));

        Result<AuthResponseDto, DomainError> result = await _authService.SignInAsync(loginDto);

        if (result is not DomainError error) throw new InvalidOperationException("Se esperaba un error");
        error.Should().BeOfType<ValidationError>();
        ((ValidationError)error).ValidationErrors.Should().ContainKey("Password");
    }

    [Test]
    public async Task SignInAsync_ConUsuarioNoExistente_DebeRetornarNoAutorizado() {
        var loginDto = new LoginDto {
            Username = "nonexistent",
            Password = "Password123!"
        };

        _mockUserRepository.Setup(x => x.FindByUsernameAsync("nonexistent"))
            .ReturnsAsync((User?)null);

        Result<AuthResponseDto, DomainError> result = await _authService.SignInAsync(loginDto);

        if (result is not DomainError error) throw new InvalidOperationException("Se esperaba un error");
        error.Should().BeOfType<UnauthorizedError>();
    }

    [Test]
    public async Task SignInAsync_ConPasswordIncorrecto_DebeRetornarNoAutorizado() {
        var loginDto = new LoginDto {
            Username = "testuser",
            Password = "WrongPassword123!"
        };

        string passwordHash = BCrypt.Net.BCrypt.HashPassword("Password123!", 11);

        var user = new User {
            Id = 1,
            UserName = "testuser",
            Email = "test@test.com",
            PasswordHash = passwordHash,
            Role = UserRoles.USER
        };

        _mockUserRepository.Setup(x => x.FindByUsernameAsync("testuser"))
            .ReturnsAsync(user);

        Result<AuthResponseDto, DomainError> result = await _authService.SignInAsync(loginDto);

        if (result is not DomainError error) throw new InvalidOperationException("Se esperaba un error");
        error.Should().BeOfType<UnauthorizedError>();
    }
}
