using APBD_PJATK_Cw3_s32103.Data;
using APBD_PJATK_Cw3_s32103.Models;
using Microsoft.AspNetCore.Mvc;

namespace APBD_PJATK_Cw3_s32103.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly)
    {
        var rooms = AppData.Rooms.AsEnumerable();

        if (minCapacity.HasValue)
            rooms = rooms.Where(r => r.Capacity >= minCapacity.Value);

        if (hasProjector.HasValue)
            rooms = rooms.Where(r => r.HasProjector == hasProjector.Value);

        if (activeOnly.HasValue && activeOnly.Value)
            rooms = rooms.Where(r => r.IsActive);

        return Ok(rooms.ToList());
    }

    [HttpGet("building/{buildingCode}")]
    public IActionResult GetByBuilding([FromRoute] string buildingCode)
    {
        var rooms = AppData.Rooms
            .Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Ok(rooms);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById([FromRoute] int id)
    {
        var room = AppData.Rooms.FirstOrDefault(r => r.Id == id);
        if (room is null)
            return NotFound();

        return Ok(room);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Room room)
    {
        room.Id = AppData.Rooms.Count > 0
            ? AppData.Rooms.Max(r => r.Id) + 1
            : 1;

        AppData.Rooms.Add(room);

        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update([FromRoute] int id, [FromBody] Room room)
    {
        var existing = AppData.Rooms.FirstOrDefault(r => r.Id == id);
        if (existing is null)
            return NotFound();

        existing.Name = room.Name;
        existing.BuildingCode = room.BuildingCode;
        existing.Floor = room.Floor;
        existing.Capacity = room.Capacity;
        existing.HasProjector = room.HasProjector;
        existing.IsActive = room.IsActive;

        return Ok(existing);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete([FromRoute] int id)
    {
        var room = AppData.Rooms.FirstOrDefault(r => r.Id == id);
        if (room is null)
            return NotFound();

        var today = DateOnly.FromDateTime(DateTime.Today);
        var hasFutureReservations = AppData.Reservations
            .Any(res => res.RoomId == id && res.Date >= today);

        if (hasFutureReservations)
            return Conflict(new { message = "Cannot delete room with future reservations." });

        AppData.Rooms.Remove(room);
        return NoContent();
    }
}
