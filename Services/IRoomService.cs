using TrainingCenterApi.Models;

namespace TrainingCenterApi.Services;

public interface IRoomService
{
    IEnumerable<Room> GetAll(int? minCapacity, bool? hasProjector, bool? activeOnly);
    Room? GetById(int id);
    IEnumerable<Room> GetByBuildingCode(string buildingCode);
    Room Create(RoomCreateUpdateDto dto);
    bool Update(int id, RoomCreateUpdateDto dto);
    bool Delete(int id);
}