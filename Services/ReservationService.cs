using TrainingCenterApi.Data;
using TrainingCenterApi.Models;

namespace TrainingCenterApi.Services;

public class ReservationService : IReservationService
{
    private readonly AppDataStore _dataStore;

    public ReservationService(AppDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    public IEnumerable<Reservation> GetAll(DateOnly? date, ReservationStatus? status, int? roomId)
    {
        IEnumerable<Reservation> query = _dataStore.Reservations;

        if (date.HasValue)
            query = query.Where(r => r.Date == date.Value);

        if (status.HasValue)
            query = query.Where(r => r.Status == status.Value);

        if (roomId.HasValue)
            query = query.Where(r => r.RoomId == roomId.Value);

        return query;
    }

    public Reservation? GetById(int id)
    {
        return _dataStore.Reservations.FirstOrDefault(r => r.Id == id);
    }

    public (bool Success, int StatusCode, string? Error, Reservation? Reservation) Create(ReservationCreateUpdateDto dto)
    {
        var room = _dataStore.Rooms.FirstOrDefault(r => r.Id == dto.RoomId);
        if (room is null)
            return (false, 404, "Room does not exist.", null);

        if (!room.IsActive)
            return (false, 409, "Cannot create reservation for inactive room.", null);

        if (HasConflict(dto.RoomId, dto.Date, dto.StartTime, dto.EndTime, null))
            return (false, 409, "Reservation time conflicts with an existing reservation.", null);

        var newId = _dataStore.Reservations.Count == 0 ? 1 : _dataStore.Reservations.Max(r => r.Id) + 1;

        var reservation = new Reservation
        {
            Id = newId,
            RoomId = dto.RoomId,
            OrganizerName = dto.OrganizerName,
            Topic = dto.Topic,
            Date = dto.Date,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Status = dto.Status
        };

        _dataStore.Reservations.Add(reservation);
        return (true, 201, null, reservation);
    }

    public (bool Success, int StatusCode, string? Error) Update(int id, ReservationCreateUpdateDto dto)
    {
        var reservation = GetById(id);
        if (reservation is null)
            return (false, 404, "Reservation not found.");

        var room = _dataStore.Rooms.FirstOrDefault(r => r.Id == dto.RoomId);
        if (room is null)
            return (false, 404, "Room does not exist.");

        if (!room.IsActive)
            return (false, 409, "Cannot assign reservation to inactive room.");

        if (HasConflict(dto.RoomId, dto.Date, dto.StartTime, dto.EndTime, id))
            return (false, 409, "Reservation time conflicts with an existing reservation.");

        reservation.RoomId = dto.RoomId;
        reservation.OrganizerName = dto.OrganizerName;
        reservation.Topic = dto.Topic;
        reservation.Date = dto.Date;
        reservation.StartTime = dto.StartTime;
        reservation.EndTime = dto.EndTime;
        reservation.Status = dto.Status;

        return (true, 200, null);
    }

    public bool Delete(int id)
    {
        var reservation = GetById(id);
        if (reservation is null)
            return false;

        _dataStore.Reservations.Remove(reservation);
        return true;
    }

    private bool HasConflict(int roomId, DateOnly date, TimeOnly startTime, TimeOnly endTime, int? ignoredReservationId)
    {
        return _dataStore.Reservations.Any(r =>
            r.RoomId == roomId &&
            r.Date == date &&
            (!ignoredReservationId.HasValue || r.Id != ignoredReservationId.Value) &&
            startTime < r.EndTime &&
            endTime > r.StartTime);
    }
}