using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Shift.Core.Services;

namespace Shift.Data.Services;

public class SettingsService : ISettingsService
{
    private class SettingsData
    {
        public Guid? LastActiveBusinessId { get; set; }
    }

    private readonly string _settingsFilePath;

    public SettingsService()
    {
        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var shiftDir = Path.Combine(appDataPath, "Shift");
        if (!Directory.Exists(shiftDir))
            Directory.CreateDirectory(shiftDir);
            
        _settingsFilePath = Path.Combine(shiftDir, "settings.json");
    }

    public async Task<Guid?> GetLastActiveBusinessIdAsync()
    {
        if (!File.Exists(_settingsFilePath))
            return null;

        try
        {
            var json = await File.ReadAllTextAsync(_settingsFilePath);
            var data = JsonSerializer.Deserialize<SettingsData>(json);
            return data?.LastActiveBusinessId;
        }
        catch
        {
            return null;
        }
    }

    public async Task SetLastActiveBusinessIdAsync(Guid? businessId)
    {
        var data = new SettingsData { LastActiveBusinessId = businessId };
        var json = JsonSerializer.Serialize(data);
        await File.WriteAllTextAsync(_settingsFilePath, json);
    }
}
