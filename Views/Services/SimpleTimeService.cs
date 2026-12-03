namespace ViewTask.Services;

public class SimpleTimeService : ITimeService
{
    public static DateTime NowInUkraine()
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Kyiv");
        return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zone);
    }

    public DateTime GetTimeForTomorrow() => NowInUkraine().AddDays(1);
}
