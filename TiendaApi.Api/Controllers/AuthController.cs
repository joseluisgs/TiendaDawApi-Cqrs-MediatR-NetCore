using System.Security.Claims;
using Asp.Versioning;
using TiendaApi.Api.Results;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using TiendaApi.Api.Dtos.Auth;
using TiendaApi.Api.Dtos.Usuarios;
using TiendaApi.Api.Errors;
using TiendaApi.Api.Extensions;
using TiendaApi.Api.MediatR.Auth.Commands;
using TiendaApi.Api.Services.Auth;

namespace TiendaApi.Api.Controllers;

/// <summary>
///     Controlador de API para autenticación de usuarios.
///     Endpoints: SignUp (registro) y SignIn (login) con JWT.
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[Produces("application/json")]
public class AuthController(
    IMediator mediator,
    IAuthService authService,
    IAuthenticationSchemeProvider schemeProvider,
    IAuthenticationService authenticationService,
    ILogger<AuthController> logger
) : ControllerBase {
    /// <summary>
    ///     Registra un nuevo usuario en el sistema.
    /// </summary>
    [HttpPost("signup")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthResponseDto>> SignUp([FromBody] RegisterDto dto) {
        logger.LogInformation("Signup request received for user: {Username}", dto.Username);

        Result<AuthResponseDto, DomainError> resultado = await mediator.Send(new SignUpCommand(dto));

        return resultado switch {
            AuthResponseDto response => CreatedAtAction(nameof(SignUp), response),
            DomainError error => error.ToHttpResult<AuthResponseDto>()
        };
    }

    /// <summary>
    ///     Inicia sesión y devuelve un token JWT.
    /// </summary>
    [HttpPost("signin")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponseDto>> SignIn([FromBody] LoginDto dto) {
        logger.LogInformation("Petición de inicio de sesión recibida para usuario: {Username}", dto.Username);

        Result<AuthResponseDto, DomainError> resultado = await mediator.Send(new SignInCommand(dto));

        return resultado switch {
            AuthResponseDto response => response,
            DomainError error => error.ToHttpResult<AuthResponseDto>()
        };
    }

    /// <summary>
    ///     Inicia login externo con un proveedor OAuth 2.0 (Google, GitHub, Microsoft).
    ///     Redirige al usuario al proveedor para que autentique.
    /// </summary>
    /// <param name="provider">Nombre del proveedor: "Google", "GitHub" o "Microsoft".</param>
    /// <returns>302 Redirect al proveedor OAuth, o 404 si el proveedor no está configurado.</returns>
    [HttpGet("external/{provider}")]
    [ProducesResponseType(StatusCodes.Status302Found)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ExternalLogin([FromRoute] string provider) {
        AuthenticationScheme? scheme = await schemeProvider.GetSchemeAsync(provider);
        if (scheme is null) {
            logger.LogWarning("Proveedor OAuth no configurado: {Provider}", provider);
            return NotFound($"Proveedor '{provider}' no está configurado");
        }

        string? redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Auth");
        var properties = new AuthenticationProperties { RedirectUri = redirectUrl };

        logger.LogInformation("Iniciando login externo con {Provider}", provider);
        return Challenge(properties, provider);
    }

    /// <summary>
    ///     Callback del proveedor OAuth 2.0. Procesa la respuesta del proveedor,
    ///     busca/crea el usuario local y devuelve un JWT propio.
    /// </summary>
    /// <returns>200 OK con token JWT, o 400 si hay errores.</returns>
    [HttpGet("external-callback")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AuthResponseDto>> ExternalLoginCallback() {
        // 🎓 NO autenticar contra un esquema fijo que pueda no estar registrado:
        // AuthenticateAsync con un esquema sin registrar LANZA excepción (→ 500
        // vía manejador global). Iteramos SOLO los esquemas que hayan quedado
        // registrados; si las puertas OAuth están desactivadas no hay ninguno
        // y el resultado es el BadRequest controlado de abajo (400).
        var authenticateResult = AuthenticateResult.NoResult();
        foreach (AuthenticationScheme scheme in await schemeProvider.GetAllSchemesAsync()) {
            if (scheme.Name is "Bearer" or "Cookies") {
                continue;
            }

            authenticateResult = await authenticationService.AuthenticateAsync(
                HttpContext, scheme.Name);
            if (authenticateResult.Succeeded) {
                break;
            }
        }

        if (!authenticateResult.Succeeded || authenticateResult.Principal is null) {
            logger.LogWarning("Login externo falló: sin principal autenticado");
            return BadRequest("No se pudo autenticar con el proveedor externo");
        }

        IEnumerable<Claim> claims = authenticateResult.Principal.Claims;
        var externalLogin = new ExternalLoginDto(
            authenticateResult.Properties?.Items[".AuthScheme"] ?? "Unknown",
            claims.FirstOrDefault(c => c.Type.EndsWith("nameidentifier"))?.Value
            ?? claims.FirstOrDefault(c => c.Type.EndsWith("sub"))?.Value
            ?? string.Empty,
            claims.FirstOrDefault(c => c.Type.EndsWith("email"))?.Value,
            claims.FirstOrDefault(c => c.Type.EndsWith("name"))?.Value,
            claims.FirstOrDefault(c => c.Type.EndsWith("picture"))?.Value
        );

        Result<AuthResponseDto, DomainError> resultado = await authService.LoginExternalAsync(externalLogin);

        return resultado switch {
            AuthResponseDto response => response,
            DomainError error => error.ToHttpResult<AuthResponseDto>()
        };
    }
}
