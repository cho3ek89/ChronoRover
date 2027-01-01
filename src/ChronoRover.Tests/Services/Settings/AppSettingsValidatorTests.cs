using ChronoRover.Models;
using ChronoRover.Services.Settings;

using NUnit.Framework;

using System;
using System.ComponentModel.DataAnnotations;

namespace ChronoRover.Tests.Services.Settings;

[TestFixture]
public class AppSettingsValidatorTests
{
    private readonly AppSettingsValidator _validator = new();

    [TestCase(SignalType.Dcf77)]
    [TestCase(SignalType.Wwvb)]
    [TestCase(SignalType.Jjy)]
    [TestCase(SignalType.Bpc)]
    [TestCase(SignalType.Msf)]
    public void EnsureValidityDoesNotThrowWhenSettingsAreValid(SignalType signalType)
    {
        var settings = new AppSettings
        {
            SignalType = signalType,
        };

        Assert.DoesNotThrow(() => _validator.EnsureValidity(settings));
    }

    [Test]
    public void EnsureValidityThrowsWhenSettingsAreNull()
    {
        Assert.Throws<ArgumentNullException>(() => _validator.EnsureValidity(null));
    }

    [TestCase(0)]
    [TestCase(6)]
    [TestCase(366)]
    public void EnsureValidityThrowsWhenSignalTypeIsInvalid(int signalType)
    {
        var settings = new AppSettings
        {
            SignalType = (SignalType)signalType,
        };

        var exception = Assert.Throws<ValidationException>(() => _validator.EnsureValidity(settings));

        Assert.That(
            exception!.Message,
            Is.EqualTo($"Invalid SignalType: {(SignalType)signalType}."));
    }
}