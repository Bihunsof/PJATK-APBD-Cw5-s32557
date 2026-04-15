using TrainingCenterApi.Models;

namespace TrainingCenterApi.Data;

public class AppDataStore
{
    public List<Room> Rooms { get; } =
    [
        new Room { Id = 1, Name = "Lab 101", BuildingCode = "A", Floor = 1, Capacity = 20, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Lab 204", BuildingCode = "B", Floor = 2, Capacity = 24, HasProjector = true, IsActive = true },
        new Room { Id = 3, Name = "Conference 1", BuildingCode = "A", Floor = 3, Capacity = 12, HasProjector = false, IsActive = true },
        new Room { Id = 4, Name = "Workshop Room", BuildingCode = "C", Floor = 1, Capacity = 30, HasProjector = true, IsActive = false },
        new Room { Id = 5, Name = "Consulting Room", BuildingCode = "B", Floor = 4, Capacity = 8, HasProjector = false, IsActive = true }
    ];

    public List<Reservation> Reservations { get; } =
    [
        new Reservation
        {
            Id = 1,
            RoomId = 2,
            OrganizerName = "Anna Kowalska",
            Topic = "Warsztaty z HTTP i REST",
            Date = new DateOnly(2026, 5, 10),
            StartTime = new TimeOnly(10, 0, 0),
            EndTime = new TimeOnly(12, 30, 0),
            Status = ReservationStatus.Confirmed
        },
        new Reservation
        {
            Id = 2,
            RoomId = 1,
            OrganizerName = "Jan Nowak",
            Topic = "Konsultacje projektowe",
            Date = new DateOnly(2026, 5, 11),
            StartTime = new TimeOnly(9, 0, 0),
            EndTime = new TimeOnly(10, 0, 0),
            Status = ReservationStatus.Planned
        },
        new Reservation
        {
            Id = 3,
            RoomId = 3,
            OrganizerName = "Maria Wiśniewska",
            Topic = "Spotkanie organizacyjne",
            Date = new DateOnly(2026, 5, 12),
            StartTime = new TimeOnly(14, 0, 0),
            EndTime = new TimeOnly(15, 30, 0),
            Status = ReservationStatus.Confirmed
        },
        new Reservation
        {
            Id = 4,
            RoomId = 5,
            OrganizerName = "Piotr Zieliński",
            Topic = "Mentoring 1:1",
            Date = new DateOnly(2026, 5, 12),
            StartTime = new TimeOnly(11, 0, 0),
            EndTime = new TimeOnly(12, 0, 0),
            Status = ReservationStatus.Cancelled
        }
    ];
}