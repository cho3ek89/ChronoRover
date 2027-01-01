using ChronoRover.Models;
using ChronoRover.Services.Settings;
using ChronoRover.UI.Models.Messages;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;

using System.Diagnostics.CodeAnalysis;

namespace ChronoRover.UI.Signal.ViewModels;

public partial class SignalTypeViewModel : ObservableObject
{
    [ObservableProperty]
    [SuppressMessage("ReSharper", "MemberCanBeMadeStatic.Global")]
    public partial SignalType SignalType { get; private set; }

    public SignalTypeViewModel(IMessenger messenger, ISettingsManager settingsManager)
    {
        SignalType = settingsManager.SignalType;

        messenger.Register<SignalTypeChangedMessage>(this, void (_, message) =>
        {
            var (newValue, _) = message;
            SignalType = newValue;
        });
    }
}