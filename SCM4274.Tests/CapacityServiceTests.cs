
using Xunit;
using ServiceB;

public class CapacityServiceTests
{
    private readonly global::ServiceB.Services.CapacityService service = new();

    private async Task Reset()
    {
        await service.ResetCapacity(new ResetRequest(), null!);
    }

    [Fact]
    public async Task CheckAvailability_ShouldReturnSuccess_WhenSeatsAreAvailable()
    {
        await Reset();

        var result = await service.CheckAvailability(
            new CapacityRequest
            {
                ResourceId = "4274-R1",
                Seats = 2
            },
            null!);

        Assert.True(result.Success);
        Assert.Equal(4294, result.AvailableSeats);
    }

    [Fact]
    public async Task ReserveSeats_ShouldDecreaseCapacity()
    {
        await Reset();

        var result = await service.ReserveSeats(
            new CapacityRequest
            {
                ResourceId = "4274-R1",
                Seats = 4
            },
            null!);

        Assert.True(result.Success);
        Assert.Equal(4290, result.AvailableSeats);
    }

    [Fact]
    public async Task ReleaseSeats_ShouldIncreaseCapacity()
    {
        await Reset();

        await service.ReserveSeats(
            new CapacityRequest
            {
                ResourceId = "4274-R1",
                Seats = 4
            },
            null!);

        var result = await service.ReleaseSeats(
            new CapacityRequest
            {
                ResourceId = "4274-R1",
                Seats = 2
            },
            null!);

        Assert.True(result.Success);
        Assert.Equal(4292, result.AvailableSeats);
    }

    [Fact]
    public async Task ReserveSeats_ShouldFail_WhenResourceDoesNotExist()
    {
        await Reset();

        var result = await service.ReserveSeats(
            new CapacityRequest
            {
                ResourceId = "Unknown",
                Seats = 2
            },
            null!);

        Assert.False(result.Success);
        Assert.Equal("Resource not found", result.Message);
    }

    [Fact]
    public async Task CheckAvailability_ShouldFail_WhenSeatsAreInvalid()
    {
        await Reset();

        var result = await service.CheckAvailability(
            new CapacityRequest
            {
                ResourceId = "4274-R1",
                Seats = 0
            },
            null!);

        Assert.False(result.Success);
        Assert.Equal("Invalid seats number", result.Message);
    }

    [Fact]
    public async Task ReserveSeats_ShouldFail_WhenCapacityIsInsufficient()
    {
        await Reset();

        var result = await service.ReserveSeats(
            new CapacityRequest
            {
                ResourceId = "4274-R1",
                Seats = 5000
            },
            null!);

        Assert.False(result.Success);

        var availability = await service.CheckAvailability(
            new CapacityRequest
            {
                ResourceId = "4274-R1",
                Seats = 1
            },
            null!);

        Assert.Equal(4294, availability.AvailableSeats);
    }
}
