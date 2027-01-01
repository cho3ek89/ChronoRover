using ChronoRover.Models;

using System;
using System.ComponentModel.DataAnnotations;

namespace ChronoRover.Services.Settings;

public class AppSettingsValidator : IAppSettingsValidator
{
    public void EnsureValidity(AppSettings appSettings)
    {
        ArgumentNullException.ThrowIfNull(appSettings);

        if (!Enum.IsDefined(appSettings.SignalType))
        {
            throw new ValidationException($"Invalid SignalType: {appSettings.SignalType}.");
        }
    }
}