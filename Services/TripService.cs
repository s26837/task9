using Microsoft.EntityFrameworkCore;
using task9.Data;
using task9.Models;

namespace task9.Services;

public class TripService : ITripService
{
    private readonly AppDbContext _context;
    private readonly ILogger<TripService> _logger;

    public TripService(AppDbContext context, ILogger<TripService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<TripListResponse> GetTripsAsync(int page, int pageSize)
    {

        var totalTrips = await _context.Trips.CountAsync();
        var allPages = (int)Math.Ceiling(totalTrips / (double)pageSize);


        var trips = await _context.Trips
            .OrderByDescending(t => t.DateFrom)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(t => t.CountryTrips)
            .ThenInclude(ct => ct.Country)
            .Include(t => t.ClientTrips)
            .ThenInclude(ct => ct.Client)
            .Select(t => new TripDto
            {
                Name = t.Name,
                Description = t.Description,
                DateFrom = t.DateFrom,
                DateTo = t.DateTo,
                MaxPeople = t.MaxPeople,
                Countries = t.CountryTrips.Select(ct => new CountryDto
                {
                    Name = ct.Country.Name
                }).ToList(),
                Clients = t.ClientTrips.Select(ct => new ClientDto
                {
                    FirstName = ct.Client.FirstName,
                    LastName = ct.Client.LastName
                }).ToList()
            })
            .ToListAsync();

        return new TripListResponse
        {
            PageNum = page,
            PageSize = pageSize,
            AllPages = allPages,
            Trips = trips
        };
    }
}