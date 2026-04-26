namespace WebAppDiplomchick.Services;

public static class EquipmentStatusService
{
    public static string GetStatus(DateTime? nextDate)
    {
        if (nextDate == null)
            return "Active";

        if (nextDate < DateTime.Now)
            return "Critical";

        if (nextDate < DateTime.Now.AddDays(5))
            return "Warning";

        return "Active";
    }
}