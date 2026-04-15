using TrainingCenterApi.Data;
using TrainingCenterApi.Models;

namespace TrainingCenterApi.Services;

public class RoomService : IRoomService
{
    private readonly AppDataStore _dataStore;

    public RoomService(AppDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    public IEnumerable<Room> GetAll(int? minCapacity, bool? hasProjector, bool? activeOnly)
    {
        IEnumerable<Room> query = _dataStore.Rooms;

        if (minCapacity.HasValue)
            query = query.Where(r => r.Capacity >= minCapacity.Value);

        if (hasProjector.HasValue)
            query = query.Where(r => r.HasProjector == hasProjector.Value);

        if (activeOnly.HasValue && activeOnly.Value)
            query = query.Where(r => r.IsActive);

        return query;
    }

    public Room? GetById(int id)
    {
        return _dataStore.Rooms.FirstOrDefault(r => r.Id == id);
    }

    public IEnumerable<Room> GetByBuildingCode(string buildingCode)
    {
        return _dataStore.Rooms.Where(r =>
            string.Equals(r.BuildingCode, buildingCode, StringComparison.OrdinalIgnoreCase));
    }

    public Room Create(RoomCreateUpdateDto dto)
    {
        var newId = _dataStore.Rooms.Count == 0 ? 1 : _dataStore.Rooms.Max(r => r.Id) + 1;

        var room = new Room
        {
            Id = newId,
            Name = dto.Name,
            BuildingCode = dto.BuildingCode,
            Floor = dto.Floor,
            Capacity = dto.Capacity,
            HasProjector = dto.HasProjector,
            IsActive = dto.IsActive
        };

        _dataStore.Rooms.Add(room);
        return room;
    }

    public bool Update(int id, RoomCreateUpdateDto dto)
    {
        var room = GetById(id);
        if (room is null)
            return false;

        room.Name = dto.Name;
        room.BuildingCode = dto.BuildingCode;
        room.Floor = dto.Floor;
        room.Capacity = dto.Capacity;
        room.HasProjector = dto.HasProjector;
        room.IsActive = dto.IsActive;

        return true;
    }

    public bool Delete(int id)
    {
        var room = GetById(id);
        if (room is null)
            return false;

        var hasAnyReservations = _dataStore.Reservations.Any(r => r.RoomId == id);
        if (hasAnyReservations)
            return false;

        _dataStore.Rooms.Remove(room);
        return true;
    }
}