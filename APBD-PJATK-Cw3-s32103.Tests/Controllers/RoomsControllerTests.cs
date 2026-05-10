using APBD_PJATK_Cw3_s32103.Controllers;
using APBD_PJATK_Cw3_s32103.Data;
using APBD_PJATK_Cw3_s32103.Models;
using Microsoft.AspNetCore.Mvc;

namespace APBD_PJATK_Cw3_s32103.Tests.Controllers;

public class RoomsControllerTests
{
    private readonly RoomsController _controller;

    public RoomsControllerTests()
    {
        AppData.Reset();
        _controller = new RoomsController();
    }

    [Fact]
    public void GetAll_ReturnsOk_WithAllRooms()
    {
        var result = _controller.GetAll(null, null, null) as OkObjectResult;

        Assert.NotNull(result);
        var rooms = Assert.IsAssignableFrom<List<Room>>(result.Value);
        Assert.Equal(5, rooms.Count);
    }

    [Fact]
    public void GetById_ReturnsOk_WhenRoomExists()
    {
        var result = _controller.GetById(1) as OkObjectResult;

        Assert.NotNull(result);
        var room = Assert.IsType<Room>(result.Value);
        Assert.Equal(1, room.Id);
    }

    [Fact]
    public void GetById_ReturnsNotFound_WhenRoomMissing()
    {
        var result = _controller.GetById(999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void GetByBuilding_ReturnsOnlyMatchingRooms()
    {
        var result = _controller.GetByBuilding("A") as OkObjectResult;

        Assert.NotNull(result);
        var rooms = Assert.IsAssignableFrom<List<Room>>(result.Value);
        Assert.All(rooms, r => Assert.Equal("A", r.BuildingCode));
        Assert.Equal(2, rooms.Count);
    }

    [Fact]
    public void Search_FiltersCorrectly_ByMinCapacityAndProjector()
    {
        var result = _controller.GetAll(minCapacity: 24, hasProjector: true, activeOnly: true) as OkObjectResult;

        Assert.NotNull(result);
        var rooms = Assert.IsAssignableFrom<List<Room>>(result.Value);
        Assert.All(rooms, r =>
        {
            Assert.True(r.Capacity >= 24);
            Assert.True(r.HasProjector);
            Assert.True(r.IsActive);
        });
    }

    [Fact]
    public void Post_Returns201_AndAddsRoom()
    {
        var newRoom = new Room
        {
            Name = "Nowa Sala",
            BuildingCode = "D",
            Floor = 3,
            Capacity = 20,
            HasProjector = false,
            IsActive = true
        };
        var countBefore = AppData.Rooms.Count;

        var result = _controller.Create(newRoom) as CreatedAtActionResult;

        Assert.NotNull(result);
        Assert.Equal(201, result.StatusCode);
        Assert.Equal(countBefore + 1, AppData.Rooms.Count);
    }

    [Fact]
    public void Delete_Returns409_WhenFutureReservationsExist()
    {
        var result = _controller.Delete(1);

        Assert.IsType<ConflictObjectResult>(result);
    }

    [Fact]
    public void Delete_Returns204_WhenNoFutureReservations()
    {
        AppData.Reservations.RemoveAll(r => r.RoomId == 3);

        var result = _controller.Delete(3);

        Assert.IsType<NoContentResult>(result);
        Assert.DoesNotContain(AppData.Rooms, r => r.Id == 3);
    }

    [Fact]
    public void Delete_Returns404_WhenRoomNotFound()
    {
        var result = _controller.Delete(999);

        Assert.IsType<NotFoundResult>(result);
    }
}
