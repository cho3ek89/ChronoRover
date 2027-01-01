using ChronoRover.Models;

using CommunityToolkit.Mvvm.Messaging.Messages;

namespace ChronoRover.UI.Models.Messages;

public class SignalTypeChangedMessage(SignalType newValue, SignalType oldValue)
    : ValueChangedMessage<(SignalType, SignalType)>((newValue, oldValue))
{
    public void Deconstruct(out SignalType newValue, out SignalType oldValue)
    {
        newValue = Value.Item1;
        oldValue = Value.Item2;
    }
}