namespace VeterinaryAPI.Services;

public static class ClinicRules
{
    public static bool ValidVaccination(DateOnly date, DateOnly? nextDate)
    {
        return date != default && (nextDate == null || nextDate >= date);
    }

    public static bool ValidPrice(decimal price)
    {
        return price >= 0 && price <= 10000000 && decimal.Round(price, 2) == price;
    }
}
