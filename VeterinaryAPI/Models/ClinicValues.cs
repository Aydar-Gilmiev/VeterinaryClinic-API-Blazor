namespace VeterinaryAPI.Models;

public static class Roles
{
    public const string Admin = "Admin";

    public const string Registrar = "Registrar";

    public const string Doctor = "Doctor";
}

public static class AppointmentStatuses
{
    public const string Planned = "Запланирован";

    public const string Waiting = "Ожидание";

    public const string InProgress = "На приёме";

    public const string Completed = "Завершён";

    public const string Cancelled = "Отменён";
}
