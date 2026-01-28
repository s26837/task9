namespace task9.Services;

public interface IClientService
{
    Task<(bool success, string message)> DeleteClientAsync(int idClient);
    Task<(bool success, string message)> AssignClientToTripAsync(Models.AssignClientToTripRequest request);
}