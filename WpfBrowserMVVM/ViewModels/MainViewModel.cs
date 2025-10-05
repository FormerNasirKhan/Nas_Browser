using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfBrowserMVVM.Models;
using WpfBrowserMVVM.Services;

namespace WpfBrowserMVVM.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly HistoryService _historyService = new();
        private readonly CookieService _cookieService = new();

        [ObservableProperty] private string _address = "https://www.google.com";
        [ObservableProperty] private string _title = "Nas Browser";

        public ObservableCollection<HistoryEntry> History { get; } = new();

        public async Task InitializeAsync()
        {
            var items = await _historyService.LoadAsync();
            foreach (var h in items.OrderByDescending(x => x.Timestamp))
                History.Add(h);
        }

        // ✅ This is the ONLY AddHistoryAsync method
        [RelayCommand]
        public async Task AddHistoryAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return;

            History.Insert(0, new HistoryEntry
            {
                Url = url,
                Title = url,
                Timestamp = DateTime.Now
            });

            await _historyService.SaveAsync(History.ToList());
        }

        [RelayCommand]
        public async Task ClearHistoryAsync()
        {
            History.Clear();
            _historyService.Clear();
            await _historyService.SaveAsync(History.ToList());
        }

        [RelayCommand]
        public void ClearCookies()
        {
            _cookieService.ClearCookies();
        }
    }
}
