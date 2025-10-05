using System;

namespace WpfBrowserMVVM.Models
{
    public class HistoryEntry
    {
        public DateTime Timestamp { get; set; }
        public string Url { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
    }
}
