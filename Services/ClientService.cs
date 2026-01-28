
using Microsoft.EntityFrameworkCore;
using task9.Data;
using task9.Models;

namespace task9.Services;

public class ClientService : IClientService
{
    private readonly AppDbContext _context;
    private readonly ILogger<ClientService> _logger;

    public ClientService(AppDbContext context, ILogger<ClientService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<(bool success, string message)> DeleteClientAsync(int idClient)
    {
        var client = await _context.Clients
            .Include(c => c.ClientTrips)
            .FirstOrDefaultAsync(c => c.IdClient == idClient);

        if (client == null)
        {
            return (false, $"Client with ID {idClient} does not exist");
        }
        
        if (client.ClientTrips.Any())
        {
            return (false, "Cannot delete client with assigned trips");
        }

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Client {ClientId} deleted successfully", idClient);
        return (true, "Client deleted successfully");
    }

    public async Task<(bool success, string message)> AssignClientToTripAsync(AssignClientToTripRequest request)
    {
        var trip = await _context.Trips.FindAsync(request.IdTrip);
        if (trip == null)
        {
            return (false, $"Trip with ID {request.IdTrip} does not exist");
        }

        
        if (trip.DateFrom <= DateTime.Now)
        {
            return (false, "Cannot register for a trip that has already started or occurred");
        }

       
        var existingClient = await _context.Clients
            .FirstOrDefaultAsync(c => c.Pesel == request.Pesel);

        if (existingClient != null)
        {
            return (false, $"Client with PESEL {request.Pesel} already exists");
        }
        
        var existingRegistration = await _context.ClientTrips
            .AnyAsync(ct => ct.IdTrip == request.IdTrip && 
                           _context.Clients.Any(c => c.Pesel == request.Pesel && c.IdClient == ct.IdClient));

        if (existingRegistration)
        {
            return (false, "Client is already registered for this trip");
        }
        
        var newClient = new Client
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Telephone = request.Telephone,
            Pesel = request.Pesel
        };

        _context.Clients.Add(newClient);
        await _context.SaveChangesAsync(); 
        
        var clientTrip = new ClientTrip
        {
            IdClient = newClient.IdClient,
            IdTrip = request.IdTrip,
            RegisteredAt = DateTime.Now,
            PaymentDate = request.PaymentDate
        };

        _context.ClientTrips.Add(clientTrip);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Client {ClientId} assigned to trip {TripId}",
            newClient.IdClient, request.IdTrip
        );

        return (true, "Client successfully assigned to trip");
    }
}