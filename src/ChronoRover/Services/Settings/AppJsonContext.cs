using ChronoRover.Models;

using System.Text.Json.Serialization;

namespace ChronoRover.Services.Settings;

[JsonSerializable(typeof(AppSettings))]
public partial class AppJsonContext : JsonSerializerContext;