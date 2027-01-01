using ChronoRover.Models;
using ChronoRover.Providers.Settings;
using ChronoRover.UI.Models.Messages;

using CommunityToolkit.Mvvm.Messaging;

using Microsoft.Extensions.Logging;

using SoundFlow.Structs;

using System;

namespace ChronoRover.Services.Settings;

public class SettingsManager(
    IDefaultSignalTypeProvider defaultSignalTypeProvider,
    ISettingsStreamer settingsStreamer,
    IMessenger messenger,
    ILogger<SettingsManager> logger) : ISettingsManager
{
    private SignalType _signalType = defaultSignalTypeProvider.GetSignalType();

    public SignalType SignalType
    {
        get => _signalType;
        set
        {
            if (_signalType == value)
                return;

            var prevValue = _signalType;
            _signalType = value;

            messenger.Send(new SignalTypeChangedMessage(value, prevValue));

            SaveSettings();
        }
    }

    public AudioFormat AudioFormat
    {
        get
        {
            var format = AudioFormat.Broadcast;
            format.SampleRate = 44100;
            return format;
        }
    }

    public void Initialize()
    {
        try
        {
            if (settingsStreamer.IsSettingsFilePresent())
            {
                logger.LogDebug("Loading settings from file.");

                var settings = settingsStreamer.Load();
                _signalType = settings.SignalType;
            }
            else
            {
                logger.LogDebug("Settings file not found. Saving defaults.");

                SaveSettings();
            }
        }
        catch (Exception e)
        {
            logger.LogError(e, "Initializing settings failed.");
        }
    }

    private void SaveSettings()
    {
        try
        {
            logger.LogDebug("Saving settings to file.");

            settingsStreamer.Save(new AppSettings
            {
                SignalType = _signalType
            });
        }
        catch (Exception e)
        {
            logger.LogError(e, "Saving settings failed.");
        }
    }
}