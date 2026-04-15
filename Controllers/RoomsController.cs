using Microsoft.AspNetCore.Mvc;
using TrainingCenterApi.Models;
using TrainingCenterApi.Services;

namespace TrainingCenterApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly IRoomService _roomService;

    public RoomsController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Room>> GetAll(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly)
    {
        var rooms = _roomService.GetAll(minCapacity, hasProjector, activeOnly);
        return Ok(rooms);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Room> GetById([FromRoute] int id)
    {
        var room = _roomService.GetById(id);
        if (room is null)
            return NotFound();

        return Ok(room);
    }

    [HttpGet("building/{buildingCode}")]
    public ActionResult<IEnumerable<Room>> GetByBuilding([FromRoute] string buildingCode)
    {
        var rooms = _roomService.GetByBuildingCode(buildingCode);
        return Ok(rooms);
    }

    [HttpPost]
    public ActionResult<Room> Create([FromBody] RoomCreateUpdateDto dto)
    {
        var room = _roomService.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update([FromRoute] int id, [FromBody] RoomCreateUpdateDto dto)
    {
        var updated = _roomService.Update(id, dto);
        if (!updated)
            return NotFound();

        return Ok();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete([FromRoute] int id)
    {
        var deleted = _roomService.Delete(id);
        if (!deleted)
            return Conflict("Room cannot be deleted because it does not exist or has related reservations.");

        return NoContent();
    }
}