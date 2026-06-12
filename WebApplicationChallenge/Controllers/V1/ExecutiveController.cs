using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Api.Dtos;
using Api.Filters;
using Api.Requests;
using Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.V1;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class ExecutiveController(IExecutiveService executiveService) : ControllerBase
{
    [HttpGet("clientes")]
    public async Task<ActionResult<PaginatedDto<ClientDto>>> GetClientes(
        [FromQuery] ClientFilter? filters,
        [FromQuery] PaginationFilters pagination,
        CancellationToken cancellationToken)
    {
        var result = await executiveService.GetAllClientsAsync(filters, pagination, cancellationToken);
        return Ok(result);
    }

    [HttpGet("clientes/estatus/{estatus}")]
    public async Task<ActionResult<IEnumerable<ClientDto>>> GetClientesByEstatus(
        bool estatus,
        CancellationToken cancellationToken)
    {
        var result = await executiveService.GetClientsByStatusAsync(estatus, cancellationToken);
        return Ok(result);
    }

    [HttpPost("clientes")]
    public async Task<ActionResult<ClientDto>> CreateCliente(
        [FromBody] CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        var executiveId = int.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);
        var result = await executiveService.CreateClientAsync(request, executiveId, cancellationToken);
        return CreatedAtAction(nameof(GetClientes), result);
    }

    // se puede crear una clase para no tener que pasar directamente "true" o "false" en postman y 
    // mejor pasarlo como json.
    [HttpPut("clientes/{id}/estatus")]
    public async Task<ActionResult<ClientDto>> UpdateClienteEstatus(
        int id,
        [FromBody] bool isActive,
        CancellationToken cancellationToken)
    {
        var result = await executiveService.UpdateClientStatusAsync(id, isActive, cancellationToken);

        if (result is null) return NotFound();

        return Ok(result);
    }
}

