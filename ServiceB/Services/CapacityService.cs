
using Grpc.Core;

namespace ServiceB.Services;

public class CapacityService : global::ServiceB.CapacityService.CapacityServiceBase
{
    private static readonly Dictionary<string, int> initialCapacities = new()
    {
        { "4274-R1", 4294 },
        { "4274-R2", 4299 },
        { "4274-R3", 4304 }
    };

    private static readonly Dictionary<string, int> capacities =
        new(initialCapacities);

    public override Task<CapacityResponse> CheckAvailability(
        CapacityRequest request, ServerCallContext context)
    {
        if (request.Seats < 1)
        {
            return Task.FromResult(new CapacityResponse
            {
                Success = false,
                Message = "Invalid seats number"
            });
        }

        if (!capacities.ContainsKey(request.ResourceId))
        {
            return Task.FromResult(new CapacityResponse
            {
                Success = false,
                Message = "Resource not found"
            });
        }

        int available = capacities[request.ResourceId];

        return Task.FromResult(new CapacityResponse
        {
            Success = available >= request.Seats,
            AvailableSeats = available,
            Message = available >= request.Seats
                ? "Seats are available"
                : "Not enough seats"
        });
    }

    public override Task<CapacityResponse> ReserveSeats(
        CapacityRequest request, ServerCallContext context)
    {
        if (!capacities.ContainsKey(request.ResourceId))
        {
            return Task.FromResult(new CapacityResponse
            {
                Success = false,
                Message = "Resource not found"
            });
        }

        int available = capacities[request.ResourceId];

        if (request.Seats < 1 || available < request.Seats)
        {
            return Task.FromResult(new CapacityResponse
            {
                Success = false,
                AvailableSeats = available,
                Message = "Not enough seats"
            });
        }

        capacities[request.ResourceId] -= request.Seats;

        return Task.FromResult(new CapacityResponse
        {
            Success = true,
            AvailableSeats = capacities[request.ResourceId],
            Message = "Seats reserved successfully"
        });
    }

    public override Task<CapacityResponse> ReleaseSeats(
        CapacityRequest request, ServerCallContext context)
    {
        if (!capacities.ContainsKey(request.ResourceId))
        {
            return Task.FromResult(new CapacityResponse
            {
                Success = false,
                Message = "Resource not found"
            });
        }

        if (request.Seats < 1)
        {
            return Task.FromResult(new CapacityResponse
            {
                Success = false,
                Message = "Invalid seats number"
            });
        }

        capacities[request.ResourceId] += request.Seats;

        return Task.FromResult(new CapacityResponse
        {
            Success = true,
            AvailableSeats = capacities[request.ResourceId],
            Message = "Seats released successfully"
        });
    }

    public override Task<CapacityResponse> ResetCapacity(
        ResetRequest request, ServerCallContext context)
    {
        foreach (var item in initialCapacities)
        {
            capacities[item.Key] = item.Value;
        }

        return Task.FromResult(new CapacityResponse
        {
            Success = true,
            Message = "All capacities have been reset successfully"
        });
    }
}
