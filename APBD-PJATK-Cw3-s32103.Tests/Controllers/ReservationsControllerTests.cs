using APBD_PJATK_Cw3_s32103.Controllers;
using APBD_PJATK_Cw3_s32103.Data;
using APBD_PJATK_Cw3_s32103.Models;
using Microsoft.AspNetCore.Mvc;

namespace APBD_PJATK_Cw3_s32103.Tests.Controllers;

public class ReservationsControllerTests
{
    private readonly ReservationsController _controller;

    public ReservationsControllerTests()
    {
        AppData.Reset();
        _controller = new ReservationsController();
    }

    [Fact]
    public void GetAll_ReturnsOk_WithAllReservations()
    {
        var result = _controller.GetAll(null, null, null) as OkObjectResult;

        Assert.NotNull(result);
        var reservations = Assert.IsAssignableFrom<List<Reservation>>(result.Value);
        Assert.Equal(5, reservations.Count);
    }

    [Fact]
    public void GetById_ReturnsOk_WhenReservationExists()
    {
        var result = _controller.GetById(1) as OkObjectResult;

        Assert.NotNull(result);
        var reservation = Assert.IsType<Reservation>(result.Value);
        Assert.Equal(1, reservation.Id);
    }

    [Fact]
    public void GetById_ReturnsNotFound_WhenMissing()
    {
        var result = _controller.GetById(999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void Search_FiltersBy_StatusAndRoomId()
    {
        var result = _controller.GetAll(null, "confirmed", roomId: 1) as OkObjectResult;

        Assert.NotNull(result);
        var reservations = Assert.IsAssignableFrom<List<Reservation>>(result.Value);
        Assert.All(reservations, r =>
        {
            Assert.Equal("confirmed", r.Status);
            Assert.Equal(1, r.RoomId);
        });
    }

    [Fact]
    public void Post_Returns404_WhenRoomNotFound()
    {
        var reservation = new Reservation
        {
            RoomId = 999,
            OrganizerName = "Test",
            Topic = "Test",
            Date = DateOnly.FromDateTime(DateTime.Today.AddDays(10)),
            StartTime = new TimeSpan(9, 0, 0),
            EndTime = new TimeSpan(11, 0, 0)
        };

        var result = _controller.Create(reservation);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public void Post_Returns400_WhenRoomInactive()
    {
        var reservation = new Reservation
        {
            RoomId = 4,
            OrganizerName = "Test",
            Topic = "Test",
            Date = DateOnly.FromDateTime(DateTime.Today.AddDays(10)),
            StartTime = new TimeSpan(9, 0, 0),
            EndTime = new TimeSpan(11, 0, 0)
        };

        var result = _controller.Create(reservation);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void Post_Returns409_WhenTimeOverlap()
    {
        var reservation = new Reservation
        {
            RoomId = 1,
            OrganizerName = "Overlap Test",
            Topic = "Overlap",
            Date = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            StartTime = new TimeSpan(10, 0, 0),
            EndTime = new TimeSpan(12, 0, 0)
        };

        var result = _controller.Create(reservation);

        Assert.IsType<ConflictObjectResult>(result);
    }

    [Fact]
    public void Post_Returns201_WhenValid()
    {
        var reservation = new Reservation
        {
            RoomId = 1,
            OrganizerName = "Anna Kowalska",
            Topic = "Nowe szkolenie",
            Date = DateOnly.FromDateTime(DateTime.Today.AddDays(10)),
            StartTime = new TimeSpan(9, 0, 0),
            EndTime = new TimeSpan(11, 0, 0),
            Status = "planned"
        };
        var countBefore = AppData.Reservations.Count;

        var result = _controller.Create(reservation) as CreatedAtActionResult;

        Assert.NotNull(result);
        Assert.Equal(201, result.StatusCode);
        Assert.Equal(countBefore + 1, AppData.Reservations.Count);
    }

    [Fact]
    public void Delete_Returns204_WhenReservationExists()
    {
        var result = _controller.Delete(1);

        Assert.IsType<NoContentResult>(result);
        Assert.DoesNotContain(AppData.Reservations, r => r.Id == 1);
    }

    [Fact]
    public void Delete_Returns404_WhenReservationNotFound()
    {
        var result = _controller.Delete(999);

        Assert.IsType<NotFoundResult>(result);
    }
}
