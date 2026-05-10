using APBD_PJATK_Cw3_s32103.Models;

namespace APBD_PJATK_Cw3_s32103.Data;

public static class AppData
{
    public static List<Room> Rooms { get; } = SeedRooms();
    public static List<Reservation> Reservations { get; } = SeedReservations();

    public static void Reset()
    {
        Rooms.Clear();
        Rooms.AddRange(SeedRooms());
        Reservations.Clear();
        Reservations.AddRange(SeedReservations());
    }

    private static List<Room> SeedRooms() => new()
    {
        new Room { Id = 1, Name = "Sala A1",   BuildingCode = "A", Floor = 1, Capacity = 30,  HasProjector = true,  IsActive = true  },
        new Room { Id = 2, Name = "Sala A2",   BuildingCode = "A", Floor = 1, Capacity = 15,  HasProjector = false, IsActive = true  },
        new Room { Id = 3, Name = "Lab B101",  BuildingCode = "B", Floor = 1, Capacity = 24,  HasProjector = true,  IsActive = true  },
        new Room { Id = 4, Name = "Sala B201", BuildingCode = "B", Floor = 2, Capacity = 20,  HasProjector = false, IsActive = false },
        new Room { Id = 5, Name = "Aula C",    BuildingCode = "C", Floor = 0, Capacity = 100, HasProjector = true,  IsActive = false }
    };

    private static List<Reservation> SeedReservations() => new()
    {
        new Reservation
        {
            Id = 1, RoomId = 1, OrganizerName = "Anna Kowalska",
            Topic = "Warsztaty z HTTP i REST",
            Date = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(11, 0, 0),
            Status = "confirmed"
        },
        new Reservation
        {
            Id = 2, RoomId = 1, OrganizerName = "Piotr Nowak",
            Topic = "Szkolenie z ASP.NET Core",
            Date = DateOnly.FromDateTime(DateTime.Today.AddDays(3)),
            StartTime = new TimeSpan(13, 0, 0), EndTime = new TimeSpan(15, 30, 0),
            Status = "planned"
        },
        new Reservation
        {
            Id = 3, RoomId = 2, OrganizerName = "Maria Wiśniewska",
            Topic = "Konsultacje projektowe",
            Date = DateOnly.FromDateTime(DateTime.Today.AddDays(2)),
            StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(11, 30, 0),
            Status = "confirmed"
        },
        new Reservation
        {
            Id = 4, RoomId = 3, OrganizerName = "Tomasz Zając",
            Topic = "Wykład z baz danych",
            Date = DateOnly.FromDateTime(DateTime.Today.AddDays(-2)),
            StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(10, 0, 0),
            Status = "confirmed"
        },
        new Reservation
        {
            Id = 5, RoomId = 2, OrganizerName = "Katarzyna Lewandowska",
            Topic = "Przegląd kodu",
            Date = DateOnly.FromDateTime(DateTime.Today.AddDays(5)),
            StartTime = new TimeSpan(14, 0, 0), EndTime = new TimeSpan(16, 0, 0),
            Status = "planned"
        }
    };
}
