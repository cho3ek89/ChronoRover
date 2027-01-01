using ChronoRover.Models;

using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace ChronoRover.Services.Settings;

public class SettingsStreamer : ISettingsStreamer
{
    private readonly IAppSettingsValidator _validator;
    private readonly string _settingsDirectory;
    private readonly string _settingsFilePath;

    private readonly AppJsonContext _context;

    public SettingsStreamer(IAppSettingsValidator validator, string settingsDirectory)
    {
        _validator = validator;

        _settingsDirectory = settingsDirectory;
        _settingsFilePath = Path.Combine(_settingsDirectory, "settings.json");

        var serializerOptions = new JsonSerializerOptions { WriteIndented = true };
        _context = new AppJsonContext(serializerOptions);
    }

    public void Save(AppSettings settings)
    {
        _validator.EnsureValidity(settings);

        Directory.CreateDirectory(_settingsDirectory);

        using var stream = new FileStream(_settingsFilePath, GetSaveStreamOptions(false));

        JsonSerializer.Serialize(stream, settings, _context.AppSettings);
    }

    public async Task SaveAsync(AppSettings settings) => await SaveAsync(settings, CancellationToken.None);

    public async Task SaveAsync(AppSettings settings, CancellationToken cancellationToken)
    {
        _validator.EnsureValidity(settings);

        Directory.CreateDirectory(_settingsDirectory);

        await using var stream = new FileStream(_settingsFilePath, GetSaveStreamOptions(true));

        await JsonSerializer.SerializeAsync(stream, settings, _context.AppSettings, cancellationToken);
    }

    public bool IsSettingsFilePresent() => File.Exists(_settingsFilePath);

    public AppSettings Load()
    {
        using var stream = new FileStream(_settingsFilePath, GetLoadStreamOptions(false));

        var settings = JsonSerializer.Deserialize(stream, _context.AppSettings);

        _validator.EnsureValidity(settings);

        return settings;
    }

    public async Task<AppSettings> LoadAsync() => await LoadAsync(CancellationToken.None);

    public async Task<AppSettings> LoadAsync(CancellationToken cancellationToken)
    {
        await using var stream = new FileStream(_settingsFilePath, GetLoadStreamOptions(true));

        var settings = await JsonSerializer.DeserializeAsync(stream, _context.AppSettings, cancellationToken);

        _validator.EnsureValidity(settings);

        return settings;
    }

    private static FileStreamOptions GetSaveStreamOptions(bool async) => new()
    {
        Mode = FileMode.Create,
        Access = FileAccess.Write,
        Share = FileShare.None,
        Options = async ? FileOptions.Asynchronous : FileOptions.None,
    };

    private static FileStreamOptions GetLoadStreamOptions(bool async) => new()
    {
        Mode = FileMode.Open,
        Access = FileAccess.Read,
        Share = FileShare.Read,
        Options = async ? FileOptions.Asynchronous : FileOptions.None,
    };
}