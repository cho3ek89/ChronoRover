using ChronoRover.Models;

namespace ChronoRover.Providers.Settings;

public interface IDefaultSignalTypeProvider
{
    SignalType GetSignalType();
}