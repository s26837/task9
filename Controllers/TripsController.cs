using Microsoft.AspNetCore.Mvc;
using task9.Models;
using task9.Services;

namespace task9.Controllers;

[ApiController]
[Route("api/trips")]
public class TripsController : ControllerBase
{
    private readonly ITripService _tripService;
    private readonly IClientService _clientService;
    private readonly ILogger<TripsController> _logger;

    public TripsController(
        ITripService tripService,
        IClientService clientService,
        ILogger<TripsController> logger)
    {
        _tripService = tripService;
        _clientService = clientService;
        _logger = logger;
    }
    
    /// GET /api/trips
    /// Returns paginated list of trips sorted by DateFrom descending
    [HttpGet]
    public async Task<ActionResult<TripListResponse>> GetTrips(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1)
            return BadRequest(new ApiResponse { Success = false, Message = "Page must be >= 1" });

        if (pageSize < 1 || pageSize > 100)
            return BadRequest(new ApiResponse { Success = false, Message = "PageSize must be between 1 and 100" });

        var result = await _tripService.GetTripsAsync(page, pageSize);
        return Ok(result);
    }

    /// POST /api/trips/{idTrip}/clients
    /// Assigns a new client to a trip
    [HttpPost("{idTrip}/clients")]
    public async Task<ActionResult<ApiResponse>> AssignClientToTrip(
        int idTrip,
        [FromBody] AssignClientToTripRequest request)
    {
        // Validate request
        if (string.IsNullOrWhiteSpace(request.FirstName))
            return BadRequest(new ApiResponse { Success = false, Message = "FirstName is required" });

        if (string.IsNullOrWhiteSpace(request.LastName))
            return BadRequest(new ApiResponse { Success = false, Message = "LastName is required" });

        if (string.IsNullOrWhiteSpace(request.Email))
            return BadRequest(new ApiResponse { Success = false, Message = "Email is required" });

        if (string.IsNullOrWhiteSpace(request.Pesel) || request.Pesel.Length != 11)
            return BadRequest(new ApiResponse { Success = false, Message = "PESEL must be 11 characters" });
        
        request.IdTrip = idTrip;

        var (success, message) = await _clientService.AssignClientToTripAsync(request);

        if (!success)
        {
            return BadRequest(new ApiResponse { Success = false, Message = message });
        }

        return Ok(new ApiResponse { Success = true, Message = message });
    }
}