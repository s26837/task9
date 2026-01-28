using task9.Models;

namespace task9.Services;

public interface ITripService
{
    Task<TripListResponse> GetTripsAsync(int page, int pageSize);
}