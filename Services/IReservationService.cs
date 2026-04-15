using TrainingCenterApi.Models;

namespace TrainingCenterApi.Services;

public interface IReservationService
{
    IEnumerable<Reservation> GetAll(DateOnly? date, ReservationStatus? status, int? roomId);
    Reservation? GetById(int id);
    (bool Success, int StatusCode, string? Error, Reservation? Reservation) Create(ReservationCreateUpdateDto dto);
    (bool Success, int StatusCode, string? Error) Update(int id, ReservationCreateUpdateDto dto);
    bool Delete(int id);
}