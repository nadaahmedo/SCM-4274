
using CoreWCF;
using System.Runtime.Serialization;
using Grpc.Core;
using ServiceB;

[ServiceContract]
public interface IEnrolmentSoapService
{
    [OperationContract]
    Task<SoapAvailabilityResponse> CheckAvailability(
        string resourceId,
        int seats);
}

[DataContract]
public class SoapAvailabilityResponse
{
    [DataMember(Order = 1)]
    public bool Success { get; set; }

    [DataMember(Order = 2)]
    public int AvailableSeats { get; set; }

    [DataMember(Order = 3)]
    public string Message { get; set; } = "";
}

[ServiceBehavior(IncludeExceptionDetailInFaults = true)]
public class EnrolmentSoapService : IEnrolmentSoapService
{
    private readonly CapacityService.CapacityServiceClient _client;

    public EnrolmentSoapService(
        CapacityService.CapacityServiceClient client)
    {
        _client = client;
    }

    public async Task<SoapAvailabilityResponse> CheckAvailability(
        string resourceId,
        int seats)
    {
        var response = await _client.CheckAvailabilityAsync(
            new CapacityRequest
            {
                ResourceId = resourceId,
                Seats = seats
            });

        if (response.Message == "Resource not found")
        {
            throw new FaultException("Resource not found");
        }

        return new SoapAvailabilityResponse
        {
            Success = response.Success,
            AvailableSeats = response.AvailableSeats,
            Message = response.Message
        };
    }
}
