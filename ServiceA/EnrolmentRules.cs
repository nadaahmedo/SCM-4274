
public static class EnrolmentRules
{
    public static bool IsValidSeatCount(int seats)
    {
        return seats >= 1 && seats <= 5;
    }

    public static bool HasActiveEnrolment(
        IEnumerable<Enrolment> enrolments,
        string teamId,
        string courseId,
        Guid? excludedId = null)
    {
        return enrolments.Any(e =>
            e.Id != excludedId &&
            e.TeamId == teamId &&
            e.CourseId == courseId &&
            e.Status == "Active");
    }
}
