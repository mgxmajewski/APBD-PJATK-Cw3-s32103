using System.ComponentModel.DataAnnotations;
using APBD_PJATK_Cw3_s32103.Models;

namespace APBD_PJATK_Cw3_s32103.Tests.Models;

public class ReservationValidationTests
{
    private static IList<ValidationResult> Validate(Reservation reservation)
    {
        var context = new ValidationContext(reservation);
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(reservation, context, results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void Reservation_Validate_ReturnsError_WhenEndTimeBeforeStart()
    {
        var reservation = new Reservation
        {
            OrganizerName = "Jan Kowalski",
            Topic = "Test",
            Date = DateOnly.FromDateTime(DateTime.Today),
            StartTime = new TimeSpan(12, 0, 0),
            EndTime = new TimeSpan(10, 0, 0)
        };

        var results = Validate(reservation);

        Assert.Contains(results, r => r.MemberNames.Contains(nameof(Reservation.EndTime)));
    }

    [Fact]
    public void Reservation_Validate_ReturnsError_WhenEndTimeEqualToStart()
    {
        var reservation = new Reservation
        {
            OrganizerName = "Jan Kowalski",
            Topic = "Test",
            Date = DateOnly.FromDateTime(DateTime.Today),
            StartTime = new TimeSpan(10, 0, 0),
            EndTime = new TimeSpan(10, 0, 0)
        };

        var results = Validate(reservation);

        Assert.Contains(results, r => r.MemberNames.Contains(nameof(Reservation.EndTime)));
    }

    [Fact]
    public void Reservation_Validate_ReturnsNoErrors_WhenEndTimeAfterStart()
    {
        var reservation = new Reservation
        {
            OrganizerName = "Jan Kowalski",
            Topic = "Test",
            Date = DateOnly.FromDateTime(DateTime.Today),
            StartTime = new TimeSpan(10, 0, 0),
            EndTime = new TimeSpan(12, 0, 0)
        };

        var results = Validate(reservation);

        Assert.DoesNotContain(results, r => r.MemberNames.Contains(nameof(Reservation.EndTime)));
    }
}
