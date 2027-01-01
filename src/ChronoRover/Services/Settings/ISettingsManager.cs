using ChronoRover.Models;

using SoundFlow.Structs;

namespace ChronoRover.Services.Settings;

public interface ISettingsManager
{
    SignalType SignalType { get; set; }

    AudioFormat AudioFormat { get; }

    void Initialize();
}