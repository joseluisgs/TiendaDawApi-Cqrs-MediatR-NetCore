using TiendaApi.Api.Results;
using FluentValidation;
using FluentValidation.Results;
using TiendaApi.Api.Dtos.Auth;
using TiendaApi.Api.Dtos.Usuarios;
using TiendaApi.Api.Errors;
using TiendaApi.Api.Models;
using TiendaApi.Api.Repositories.Auth;
using TiendaApi.Api.Repositories.Usuarios;
using AuthErrors = TiendaApi.Api.Errors.Auth.AuthError;

namespace TiendaApi.Api.Services.Auth;

/// <summary>
///     Servicio de autenticación usando Patrón Result.
///     Encapsula la lógica de autenticación con Programación Orientada al Resultado.
/// </summary>
public class AuthService(
    IUserRepository userRepository,
    IUserLoginRepository userLoginRepository,
    IJwtService jwtService,
    ILogger<AuthService> logger,
    IValidator<RegisterDto> registerValidator,
    IValidator<LoginDto> loginValidator
) : IAuthService {
    /// <summary>
    ///     Registra un nuevo usuario.
    ///     Devuelve: AuthResponseDto o error Validation/Conflict
    /// </summary>
    public async Task<Result<AuthResponseDto, DomainError>> SignUpAsync(RegisterDto dto) {
        string? sanitizedUsername = dto.Username?.Replace("\n", "").Replace("\r", "");
        logger.LogInformation("SignUp request for username: {Username}", sanitizedUsername);

        Result<bool, DomainError> validationResult = await ValidateRegistrationAsync(dto);
        if (validationResult is DomainError validationError) {
            return validationError;
        }

        Result<bool, DomainError> duplicateCheck = await CheckDuplicatesAsync(dto);
        if (duplicateCheck is DomainError duplicateError) {
            return duplicateError;
        }

        string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, 11);

        var user = new User {
            UserName = dto.Username!,
            Email = dto.Email!,
            PasswordHash = passwordHash,
            Role = UserRoles.USER,
            IsDeleted = false
        };

        User savedUser = await userRepository.SaveAsync(user);
        AuthResponseDto authResponse = GenerateAuthResponse(savedUser);

        logger.LogInformation("User registered successfully: {Username}", sanitizedUsername);

        return authResponse;
    }

    /// <summary>
    ///     Autentica un usuario existente.
    ///     Devuelve: AuthResponseDto o error Validation/Unauthorized/NotFound
    /// </summary>
    public async Task<Result<AuthResponseDto, DomainError>> SignInAsync(LoginDto dto) {
        string? sanitizedUsername = dto.Username?.Replace("\n", "").Replace("\r", "");
        logger.LogInformation("SignIn request for username: {Username}", sanitizedUsername);

        Result<bool, DomainError> validationResult = await ValidateLoginAsync(dto);
        if (validationResult is DomainError validationError) {
            return validationError;
        }

        User? user = await userRepository.FindByUsernameAsync(dto.Username!);
        if (user is null) {
            logger.LogWarning("SignIn fallido: Usuario no encontrado - {Username}", sanitizedUsername);
            return 
                AuthErrors.CredencialesInvalidas()
            ;
        }

        bool passwordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
        if (!passwordValid) {
            logger.LogWarning("SignIn fallido: Password inválido - {Username}", sanitizedUsername);
            return 
                AuthErrors.CredencialesInvalidas()
            ;
        }

        AuthResponseDto authResponse = GenerateAuthResponse(user);
        logger.LogInformation("Usuario inició sesión correctamente: {Username}", sanitizedUsername);

        return authResponse;
    }

    /// <summary>
    ///     Inicia sesión con un proveedor externo (OAuth 2.0).
    ///     Flujo: buscar vinculación → buscar por email → crear usuario → generar JWT.
    ///     Devuelve: AuthResponseDto o error BusinessRule
    /// </summary>
    public async Task<Result<AuthResponseDto, DomainError>> LoginExternalAsync(ExternalLoginDto info) {
        logger.LogInformation("Login externo con {Provider}", info.LoginProvider);

        if (string.IsNullOrWhiteSpace(info.Email)) {
            return 
                new BusinessRuleError("El proveedor no devolvió email; no se puede identificar al usuario");
        }

        // 1. ¿Ya existe una vinculación a este login externo?
        UserLogin? userLogin = await userLoginRepository.FindByProviderAsync(
            info.LoginProvider, info.ProviderKey);

        User? user = null;
        if (userLogin is not null) {
            user = await userRepository.FindByIdAsync(userLogin.UserId);
        }

        // 2. ¿Existe ya un usuario local con ese email? → Vincular en vez de duplicar
        if (user is null) {
            user = await userRepository.FindByEmailAsync(info.Email);
        }

        // 3. Primera vez: se crea la cuenta local, sin contraseña real
        if (user is null) {
            string username = info.Name ?? info.Email.Split('@')[0];
            user = new User {
                UserName = username,
                Email = info.Email,
                // Dummy hash: el login normal fallará, pero no hay NullReferenceException
                PasswordHash = $"OAUTH-{info.LoginProvider}",
                Avatar = info.Avatar,
                Role = "USER",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await userRepository.SaveAsync(user);
            logger.LogInformation("Usuario OAuth creado: {Email} ({Provider})", info.Email, info.LoginProvider);
        }

        // 4. Vincular login externo si no existe
        if (userLogin is null) {
            await userLoginRepository.SaveAsync(new UserLogin {
                UserId = user.Id,
                LoginProvider = info.LoginProvider,
                ProviderKey = info.ProviderKey,
                ProviderDisplayName = info.LoginProvider,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
        }

        // 5. Generar JWT propio (mismo flujo que login normal)
        return GenerateAuthResponse(user);
    }

    /// <summary>
    ///     Valida el registro usando FluentValidation.
    ///     Devuelve: true (éxito) o error Validation
    /// </summary>
    private async Task<Result<bool, DomainError>> ValidateRegistrationAsync(RegisterDto dto) {
        ValidationResult validationResult = await registerValidator.ValidateAsync(dto);

        if (!validationResult.IsValid) {
            var errors = validationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                );

            return 
                AuthErrors.ValidacionConCampos(errors)
            ;
        }

        return true;
    }

    /// <summary>
    ///     Valida el login usando FluentValidation.
    ///     Devuelve: true (éxito) o error Validation
    /// </summary>
    private async Task<Result<bool, DomainError>> ValidateLoginAsync(LoginDto dto) {
        ValidationResult validationResult = await loginValidator.ValidateAsync(dto);

        if (!validationResult.IsValid) {
            var errors = validationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                );

            return 
                AuthErrors.ValidacionConCampos(errors)
            ;
        }

        return true;
    }

    /// <summary>
    ///     Verifica duplicados de username y email.
    ///     Devuelve: true (éxito) o error Conflict
    /// </summary>
    private async Task<Result<bool, DomainError>> CheckDuplicatesAsync(RegisterDto dto) {
        User? existingUser = await userRepository.FindByUsernameAsync(dto.Username!);
        if (existingUser is not null) {
            return AuthErrors.UsernameExistente(dto.Username!);
        }

        User? existingEmail = await userRepository.FindByEmailAsync(dto.Email!);
        if (existingEmail is not null) {
            return AuthErrors.EmailExistente(dto.Email!);
        }

        return true;
    }

    /// <summary>
    ///     Genera la respuesta de autenticación con token JWT.
    ///     Devuelve: AuthResponseDto
    /// </summary>
    private AuthResponseDto GenerateAuthResponse(User user) {
        string token = jwtService.GenerateToken(user);

        var userDto = new UserDto(
            user.Id,
            user.UserName ?? string.Empty,
            user.Email ?? string.Empty,
            user.Avatar ?? string.Empty,
            user.Role,
            user.CreatedAt
        );

        return new AuthResponseDto(token, userDto);
    }
}
