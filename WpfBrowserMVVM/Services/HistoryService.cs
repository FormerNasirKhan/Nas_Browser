using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using WpfBrowserMVVM.Models;

namespace WpfBrowserMVVM.Services
{
    public class HistoryService
    {
        private readonly string _path;

        public HistoryService()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            _path = Path.Combine(appData, "WpfBrowserMVVM", "history.json");
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        }

        public async Task<List<HistoryEntry>> LoadAsync()
        {
            if (!File.Exists(_path)) return new List<HistoryEntry>();
            await using var fs = File.OpenRead(_path);
            return await JsonSerializer.DeserializeAsync<List<HistoryEntry>>(fs) ?? new List<HistoryEntry>();
        }

        public async Task SaveAsync(List<HistoryEntry> items)
        {
            await using var fs = File.Create(_path);
            await JsonSerializer.SerializeAsync(fs, items, new JsonSerializerOptions { WriteIndented = true });
        }

        public void Clear()
        {
            if (File.Exists(_path))
                File.Delete(_path);
        }
    }
}
