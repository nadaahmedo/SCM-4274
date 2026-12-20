
using System;
using System.Runtime.Serialization;

[DataContract]
public record Enrolment
{
    [DataMember(Order = 1)]
    public Guid Id { get; init; }

    [DataMember(Order = 2)]
    public string TeamId { get; init; } = "";

    [DataMember(Order = 3)]
    public string CourseId { get; init; } = "";

    [DataMember(Order = 4)]
    public int Seats { get; init; }

    [DataMember(Order = 5)]
    public string ResourceId { get; init; } = "";

    [DataMember(Order = 6)]
    public string Status { get; init; } = "";

    public Enrolment() { }

    public Enrolment(
        Guid id,
        string teamId,
        string courseId,
        int seats,
        string resourceId,
        string status)
    {
        Id = id;
        TeamId = teamId;
        CourseId = courseId;
        Seats = seats;
        ResourceId = resourceId;
        Status = status;
    }
}
