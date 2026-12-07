using System.Security.Claims;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PR9.Dtos;
using PR9.Services;

namespace PR9.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service) => _service = service;

    [HttpGet]
    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<ProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken ct = default)
    {
        var (items, total) = await _service.GetAllAsync(page, pageSize, ct);
        Response.Headers["X-Total-Count"] = total.ToString();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    [MapToApiVersion("1.0")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
        await _service.GetByIdAsync(id, ct) is { } item ? Ok(item) : NotFound();

    [HttpGet("{id:int}")]
    [MapToApiVersion("2.0")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ProductV2Dto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByIdV2(int id, CancellationToken ct) =>
        await _service.GetByIdV2Async(id, ct) is { } item ? Ok(item) : NotFound();

    [HttpPost]
    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create(CreateProductDto dto, CancellationToken ct)
    {
        try
        {
            var result = await _service.CreateAsync(dto, ct);
            return CreatedAtAction(
                nameof(GetById),
                new Dictionary<string, object> { ["id"] = result.Id, ["api-version"] = "1.0" },
                result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(int id, UpdateProductDto dto, CancellationToken ct)
    {
        try
        {
            var result = await _service.UpdateAsync(id, dto, ct);
            return result is null ? NotFound() : NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPatch("{id:int}")]
    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Patch(int id, PatchProductDto dto, CancellationToken ct)
    {
        try
        {
            var result = await _service.PatchAsync(id, dto, ct);
            return result is null ? NotFound() : NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
        await _service.DeleteAsync(id, ct) ? NoContent() : NotFound();

    [HttpPost("{id:int}/reserve")]
    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    [Authorize]
    public async Task<IActionResult> Reserve(int id, ReserveProductDto dto, CancellationToken ct)
    {
        if (!User.IsInRole("Admin"))
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out var currentUserId))
            {
                dto.UserId = currentUserId;
            }
        }

        try
        {
            return Ok(await _service.ReserveProductAsync(id, dto.UserId, dto.Quantity, ct));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("reservations/{reservationId:int}/cancel")]
    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    [Authorize]
    public async Task<IActionResult> CancelReservation(int reservationId, CancellationToken ct)
    {
        var isAdmin = User.IsInRole("Admin");
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdClaim, out var currentUserId))
        {
            return Unauthorized();
        }

        try
        {
            var result = await _service.CancelReservationAsync(reservationId, currentUserId, isAdmin, ct);
            return result is null ? NotFound() : NoContent();
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
