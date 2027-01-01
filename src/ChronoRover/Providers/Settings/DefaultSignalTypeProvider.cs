using ChronoRover.Models;
using ChronoRover.Providers.TimeZone;

namespace ChronoRover.Providers.Settings;

public class DefaultSignalTypeProvider(
    ITimeZoneProvider timeZoneProvider) : IDefaultSignalTypeProvider
{
    public SignalType GetSignalType()
    {
        var timeZone = timeZoneProvider.GetLocalTimeZone();
        var offset = timeZone.BaseUtcOffset.TotalHours;

        return offset switch
        {
            < -1 => SignalType.Wwvb,
            < 1 => SignalType.Msf,
            < 4 => SignalType.Dcf77,
            < 9 => SignalType.Bpc,
            _ => SignalType.Jjy
        };
    }
}