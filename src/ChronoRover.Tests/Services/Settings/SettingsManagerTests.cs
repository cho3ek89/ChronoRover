using ChronoRover.Models;
using ChronoRover.Providers.Settings;
using ChronoRover.Services.Settings;
using ChronoRover.Tests.TestUtils;
using ChronoRover.UI.Models.Messages;

using CommunityToolkit.Mvvm.Messaging;

using Microsoft.Extensions.Logging;

using Moq;

using NUnit.Framework;

using SoundFlow.Enums;
using SoundFlow.Structs;

using System.IO;

namespace ChronoRover.Tests.Services.Settings;

[TestFixture]
public class SettingsManagerTests
{
    private const SignalType DefaultSignalType = SignalType.Dcf77;

    private Mock<IDefaultSignalTypeProvider> _defaultSignalTypeProvider;
    private Mock<ISettingsStreamer> _settingsStreamer;
    private Mock<IMessenger> _messenger;
    private SettingsManager _manager;

    [SetUp]
    public void SetUp()
    {
        _defaultSignalTypeProvider = new Mock<IDefaultSignalTypeProvider>();
        _defaultSignalTypeProvider.Setup(x => x.GetSignalType()).Returns(DefaultSignalType);

        _settingsStreamer = new Mock<ISettingsStreamer>();

        _messenger = new Mock<IMessenger>();

        _manager = new SettingsManager(
            _defaultSignalTypeProvider.Object,
            _settingsStreamer.Object,
            _messenger.Object,
            Mock.Of<ILogger<SettingsManager>>());
    }

    [Test]
    public void ConstructorUsesDefaultSignalType()
    {
        Assert.AreEqual(DefaultSignalType, _manager.SignalType);
    }

    [Test]
    public void SignalTypeSetterUpdatesValue()
    {
        _manager.SignalType = SignalType.Wwvb;

        Assert.AreEqual(SignalType.Wwvb, _manager.SignalType);
    }

    [Test]
    public void SignalTypeSetterSendsChangedMessage()
    {
        _manager.SignalType = SignalType.Wwvb;

        _messenger.Verify(
            m => m.Send(It.IsAny<SignalTypeChangedMessage>(), It.IsAny<AnyToken>()),
            Times.Once);
    }

    [Test]
    public void SignalTypeSetterDoesNotSendMessageWhenValueIsUnchanged()
    {
        _manager.SignalType = DefaultSignalType;

        _messenger.Verify(
            m => m.Send(It.IsAny<SignalTypeChangedMessage>(), It.IsAny<AnyToken>()),
            Times.Never);
    }

    [Test]
    public void SignalTypeSetterSavesSettingsWhenChanged()
    {
        _manager.SignalType = SignalType.Bpc;

        _settingsStreamer.Verify(
            x => x.Save(It.Is<AppSettings>(settings => settings.SignalType == SignalType.Bpc)),
            Times.Once);
    }

    [Test]
    public void SignalTypeSetterDoesNotSaveSettingsWhenValueIsUnchanged()
    {
        _manager.SignalType = DefaultSignalType;

        _settingsStreamer.Verify(
            x => x.Save(It.IsAny<AppSettings>()),
            Times.Never);
    }

    [Test]
    public void SignalTypeSetterDoesNotThrowWhenSavingFails()
    {
        _settingsStreamer
            .Setup(x => x.Save(It.IsAny<AppSettings>()))
            .Throws<IOException>();

        Assert.DoesNotThrow(() =>
            _manager.SignalType = SignalType.Msf);

        Assert.AreEqual(SignalType.Msf, _manager.SignalType);
    }

    [Test]
    public void AudioFormatGetterReturnsCorrectFormat()
    {
        var format = _manager.AudioFormat;

        Assert.AreEqual(SampleFormat.S16, format.Format);
        Assert.AreEqual(1, format.Channels);
        Assert.AreEqual(ChannelLayout.Mono, format.Layout);
        Assert.AreEqual(44100, format.SampleRate);
    }

    [Test]
    public void InitializeLoadsSettingsWhenFileExists()
    {
        var expectedSettings = new AppSettings
        {
            SignalType = SignalType.Bpc,
        };

        _settingsStreamer
            .Setup(x => x.IsSettingsFilePresent())
            .Returns(true);

        _settingsStreamer
            .Setup(x => x.Load())
            .Returns(expectedSettings);

        _manager.Initialize();

        Assert.AreEqual(expectedSettings.SignalType, _manager.SignalType);
    }

    [Test]
    public void InitializeSavesDefaultSettingsWhenFileDoesNotExist()
    {
        _settingsStreamer
            .Setup(x => x.IsSettingsFilePresent())
            .Returns(false);

        _manager.Initialize();

        _settingsStreamer.Verify(
            x => x.Save(It.Is<AppSettings>(settings => settings.SignalType == DefaultSignalType)),
            Times.Once);
    }

    [Test]
    public void InitializeDoesNotSendChangedMessageWhenLoadingSettings()
    {
        _settingsStreamer
            .Setup(x => x.IsSettingsFilePresent())
            .Returns(true);

        _settingsStreamer
            .Setup(x => x.Load())
            .Returns(new AppSettings
            {
                SignalType = SignalType.Jjy,
            });

        _manager.Initialize();

        _messenger.Verify(
            m => m.Send(It.IsAny<SignalTypeChangedMessage>(), It.IsAny<AnyToken>()),
            Times.Never);
    }

    [Test]
    public void InitializeKeepsDefaultSignalTypeWhenLoadingFails()
    {
        _settingsStreamer
            .Setup(x => x.IsSettingsFilePresent())
            .Returns(true);

        _settingsStreamer
            .Setup(x => x.Load())
            .Throws<IOException>();

        Assert.DoesNotThrow(() => _manager.Initialize());

        Assert.AreEqual(DefaultSignalType, _manager.SignalType);
    }

    [Test]
    public void InitializeDoesNotThrowWhenSavingDefaultsFails()
    {
        _settingsStreamer
            .Setup(x => x.IsSettingsFilePresent())
            .Returns(false);

        _settingsStreamer
            .Setup(x => x.Save(It.IsAny<AppSettings>()))
            .Throws<IOException>();

        Assert.DoesNotThrow(() => _manager.Initialize());
    }
}