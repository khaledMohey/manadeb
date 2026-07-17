namespace WDMS.Application.Common;

public static class DateRangeHelper
{
    public static (DateTime FromInclusive, DateTime ToExclusive) Normalize(DateTime from, DateTime to)
    {
        var start = from.Date;
        var end = to.Date.AddDays(1);
        if (end <= start) end = start.AddDays(1);
        return (start, end);
    }
}
