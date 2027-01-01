using ChronoRover.Models;

namespace ChronoRover.Services.Settings;

public interface IAppSettingsValidator
{
    void EnsureValidity(AppSettings appSettings);
}