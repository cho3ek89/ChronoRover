using ChronoRover.Models;

using System.Threading;
using System.Threading.Tasks;

namespace ChronoRover.Services.Settings;

public interface ISettingsStreamer
{
    void Save(AppSettings settings);

    Task SaveAsync(AppSettings settings);

    Task SaveAsync(AppSettings settings, CancellationToken cancellationToken);

    bool IsSettingsFilePresent();

    AppSettings Load();

    Task<AppSettings> LoadAsync();

    Task<AppSettings> LoadAsync(CancellationToken cancellationToken);
}