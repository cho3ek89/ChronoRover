using ChronoRover.Models;
using ChronoRover.Services.Settings;

using Moq;

using NUnit.Framework;

using System.IO;
using System.Threading.Tasks;

namespace ChronoRover.Tests.Services.Settings;

[TestFixture]
public class SettingsStreamerTests
{
    private readonly AppSettings _settings = new() { SignalType = SignalType.Jjy };

    private readonly string _testDataDirectory = Path.Combine("TestData", "Services", "Settings");

    private const string SettingsFileName = "settings.json";

    [Test]
    public void SaveWritesSettingsCorrectly()
    {
        var workingDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        var validator = new Mock<IAppSettingsValidator>();

        try
        {
            var streamer = new SettingsStreamer(validator.Object, workingDirectory);

            streamer.Save(_settings);

            var actualSettings = Path.Combine(workingDirectory, SettingsFileName);
            var expectedSettings = Path.Combine(_testDataDirectory, SettingsFileName);

            validator.Verify(x => x.EnsureValidity(_settings), Times.Once);

            Assert.AreEqual(
                File.ReadAllBytes(expectedSettings),
                File.ReadAllBytes(actualSettings));
        }
        finally
        {
            if (Directory.Exists(workingDirectory))
                Directory.Delete(workingDirectory, true);
        }
    }

    [Test]
    public async Task SaveAsyncWritesSettingsCorrectly()
    {
        var cancellationToken = TestContext.CurrentContext.CancellationToken;

        var workingDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        var validator = new Mock<IAppSettingsValidator>();

        try
        {
            var streamer = new SettingsStreamer(validator.Object, workingDirectory);

            await streamer.SaveAsync(_settings, cancellationToken);

            var actualSettings = Path.Combine(workingDirectory, SettingsFileName);
            var expectedSettings = Path.Combine(_testDataDirectory, SettingsFileName);

            validator.Verify(x => x.EnsureValidity(_settings), Times.Once);

            Assert.AreEqual(
                await File.ReadAllBytesAsync(expectedSettings, cancellationToken),
                await File.ReadAllBytesAsync(actualSettings, cancellationToken));
        }
        finally
        {
            if (Directory.Exists(workingDirectory))
                Directory.Delete(workingDirectory, true);
        }
    }

    [Test]
    public void LoadReadsSettingsCorrectly()
    {
        var validator = new Mock<IAppSettingsValidator>();

        var streamer = new SettingsStreamer(validator.Object, _testDataDirectory);

        var actualSettings = streamer.Load();

        validator.Verify(x => x.EnsureValidity(_settings), Times.Once);

        Assert.AreEqual(_settings, actualSettings);
    }

    [Test]
    public async Task LoadAsyncReadsSettingsCorrectly()
    {
        var cancellationToken = TestContext.CurrentContext.CancellationToken;

        var validator = new Mock<IAppSettingsValidator>();

        var streamer = new SettingsStreamer(validator.Object, _testDataDirectory);

        var actualSettings = await streamer.LoadAsync(cancellationToken);

        validator.Verify(x => x.EnsureValidity(_settings), Times.Once);

        Assert.AreEqual(_settings, actualSettings);
    }
}