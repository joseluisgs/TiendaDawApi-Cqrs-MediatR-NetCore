using Asp.Versioning;
using TiendaApi.Api.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using TiendaApi.Api.Dtos.Categorias;
using TiendaApi.Api.Dtos.Common;
using TiendaApi.Api.Errors;
using TiendaApi.Api.Extensions;
using TiendaApi.Api.MediatR.Categorias.Commands;
using TiendaApi.Api.MediatR.Categorias.Queries;
using TiendaApi.Api.Helpers.Pagination;
using TiendaApi.Api.Models;

namespace TiendaApi.Api.Controllers;

/// <summary>
///     Controlador de API para gestión de categorías de productos.
///     Endpoints: CRUD paginado de categorías.
/// </summary>
/// <remarks>
///     🎓 ANTES vs AHORA:
///     ANTES:  CategoriasController(ICategoriaService service, ILogger logger)
///     AHORA:  CategoriasController(IMediator mediator)
///     El Controller ya no conoce ningún detalle de implementación.
///     Solo sabe que puede "enviar" peticiones al Mediator.
/// </remarks>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[Produces("application/json")]
public class CategoriasController(IMediator mediator) : ControllerBase {
    /// <summary>
    ///     Obtiene el listado paginado de categorías con filtros y ordenación.
    /// </summary>
    /// <param name="nombre">Filtro por nombre (búsqueda parcial).</param>
    /// <param name="isDeleted">Filtra por estado de eliminación lógica.</param>
    /// <param name="page">Índice de página (base 0).</param>
    /// <param name="size">Tamaño de página.</param>
    /// <param name="sortBy">Campo de ordenación.</param>
    /// <param name="direction">Dirección de ordenación (asc/desc).</param>
    [HttpGet]
    [OutputCache(Duration = 60, Tags = new[] { "categorias" })]
    [ProducesResponseType(typeof(PagedResult<CategoriaDto>), StatusCodes.Status200OK)]
    [AllowAnonymous]
    public async Task<ActionResult<PagedResult<CategoriaDto>>> GetAll(
        [FromQuery] string? nombre = null,
        [FromQuery] bool? isDeleted = null,
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sortBy = "id",
        [FromQuery] string direction = "asc") {
        var filter = new CategoriaFilterDto {
            Nombre = nombre,
            IsDeleted = isDeleted,
            Page = page,
            Size = size,
            SortBy = sortBy,
            Direction = direction
        };

        Result<PagedResult<CategoriaDto>, DomainError> resultado =
            await mediator.Send(new GetAllCategoriasQuery(filter));
        if (resultado is not PagedResult<CategoriaDto> categorias) {
            return resultado is DomainError error
                ? error.ToHttpResult<PagedResult<CategoriaDto>>()
                : new ObjectResult(new { message = "Error interno" })
                    { StatusCode = StatusCodes.Status500InternalServerError };
        }

        // ETag lo gestiona OutputCache ([OutputCache] attribute)
        string linkHeader = PaginationLinksHelper.CreateLinkHeader(categorias, Request, sortBy, direction);
        if (!string.IsNullOrEmpty(linkHeader)) {
            Response.Headers.Append("Link", linkHeader);
        }

        return categorias;
    }

    /// <summary>
    ///     Obtiene una categoría por su identificador.
    /// </summary>
    /// <param name="id">Identificador de la categoría.</param>
    [HttpGet("{id}")]
    [OutputCache(Duration = 60, Tags = new[] { "categorias" })]
    [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [AllowAnonymous]
    public async Task<ActionResult<CategoriaDto>> GetById(long id) {
        Result<CategoriaDto, DomainError> resultado = await mediator.Send(new GetCategoriaByIdQuery(id));
        return resultado switch {
            CategoriaDto categoria => categoria,
            DomainError error => error.ToHttpResult<CategoriaDto>()
        };
    }

    /// <summary>
    ///     Crea una nueva categoría (solo administradores).
    /// </summary>
    /// <param name="dto">Datos de la categoría a crear.</param>
    [HttpPost]
    [Authorize(Roles = UserRoles.ADMIN)]
    [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoriaDto>> Create([FromBody] CategoriaRequestDto dto) {
        Result<CategoriaDto, DomainError> resultado = await mediator.Send(new CreateCategoriaCommand(dto));
        return resultado switch {
            CategoriaDto categoria => CreatedAtAction(nameof(GetById), new { id = categoria.Id }, categoria),
            DomainError error => error.ToHttpResult<CategoriaDto>()
        };
    }

    /// <summary>
    ///     Actualiza una categoría existente (solo administradores).
    /// </summary>
    /// <param name="id">Identificador de la categoría.</param>
    /// <param name="dto">Datos actualizados de la categoría.</param>
    [HttpPut("{id}")]
    [Authorize(Roles = UserRoles.ADMIN)]
    [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoriaDto>> Update(long id, [FromBody] CategoriaRequestDto dto) {
        Result<CategoriaDto, DomainError> resultado = await mediator.Send(new UpdateCategoriaCommand(id, dto));
        return resultado switch {
            CategoriaDto categoria => categoria,
            DomainError error => error.ToHttpResult<CategoriaDto>()
        };
    }

    /// <summary>
    ///     Elimina una categoría por su identificador (solo administradores).
    /// </summary>
    /// <param name="id">Identificador de la categoría.</param>
    [HttpDelete("{id}")]
    [Authorize(Roles = UserRoles.ADMIN)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult> Delete(long id) {
        Result<bool, DomainError> resultado = await mediator.Send(new DeleteCategoriaCommand(id));
        return resultado switch {
            bool => NoContent(),
            DomainError error => error switch {
                NotFoundError => NotFound(new { message = error.Message }),
                ForbiddenError => StatusCode(StatusCodes.Status403Forbidden, new { message = error.Message }),
                // Regla de negocio (p.ej. categoría con productos asociados): 422 como
                // en el resto de controladores (ToHttpResult) y en la api normal.
                BusinessRuleError => StatusCode(StatusCodes.Status422UnprocessableEntity, new { message = error.Message }),
                ValidationError or ConflictError or UnauthorizedError or InternalError =>
                    StatusCode(StatusCodes.Status500InternalServerError, new { message = error.Message })
            }
        };
    }
}
