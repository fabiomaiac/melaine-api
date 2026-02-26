using Microsoft.AspNetCore.Mvc;
using Melaine.Api.Responses;
using Melaine.Domain.DTOs;
using Melaine.Domain.Interfaces.Services;

namespace Melaine.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _service;

    public CustomersController(ICustomerService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCustomerRequest request)
    {
        var result = await _service.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            ApiResponse<CustomerResponse>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _service.GetByIdAsync(id);

        if (result is null)
            return NotFound(ApiResponse<object>.Fail("NOT_FOUND", "Cliente não encontrado."));

        return Ok(ApiResponse<CustomerResponse>.Ok(result));
    }

    [HttpGet]
    public async Task<IActionResult> GetPaged(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? query = null,
        [FromQuery] string? state = null,
        [FromQuery] string? city = null)
    {
        var result = await _service.GetPagedAsync(page, pageSize, query, state, city);
        return Ok(ApiResponse<PagedCustomerResponse>.Ok(result));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCustomerRequest request)
    {
        var result = await _service.UpdateAsync(id, request);
        return Ok(ApiResponse<CustomerResponse>.Ok(result));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}