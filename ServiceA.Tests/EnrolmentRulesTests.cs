
using Xunit;

public class EnrolmentRulesTests
{
    [Theory]
    [InlineData(1, true)]
    [InlineData(2, true)]
    [InlineData(5, true)]
    [InlineData(0, false)]
    [InlineData(6, false)]
    public void IsValidSeatCount_ShouldCheckSeatLimit(
        int seats,
        bool expected)
    {
        var result = EnrolmentRules.IsValidSeatCount(seats);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void HasActiveEnrolment_ShouldReturnTrue_WhenDuplicateExists()
    {
        var items = new List<Enrolment>
        {
            new Enrolment(
                Guid.NewGuid(),
                "Team05",
                "Course05",
                2,
                "4274-R2",
                "Active")
        };

        var result = EnrolmentRules.HasActiveEnrolment(
            items,
            "Team05",
            "Course05");

        Assert.True(result);
    }

    [Fact]
    public void HasActiveEnrolment_ShouldReturnFalse_WhenNoDuplicateExists()
    {
        var items = new List<Enrolment>();

        var result = EnrolmentRules.HasActiveEnrolment(
            items,
            "Team05",
            "Course05");

        Assert.False(result);
    }
}
