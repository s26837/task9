using Microsoft.AspNetCore.Mvc;
using task9.Models;
using task9.Services;

namespace task9.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    private readonly IClientService _clientService;
    private readonly ILogger<ClientsController> _logger;

    public ClientsController(IClientService clientService, ILogger<ClientsController> logger)
    {
        _clientService = clientService;
        _logger = logger;
    }

    /// DELETE /api/clients/{idClient}
    /// Deletes a client if they have no assigned trips
    [HttpDelete("{idClient}")]
    public async Task<ActionResult<ApiResponse>> DeleteClient(int idClient)
    {
        var (success, message) = await _clientService.DeleteClientAsync(idClient);

        if (!success)
        {
            return BadRequest(new ApiResponse { Success = false, Message = message });
        }

        return Ok(new ApiResponse { Success = true, Message = message });
    }
}