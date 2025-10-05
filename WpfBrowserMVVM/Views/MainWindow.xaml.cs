using System;
using System.Windows;
using System.Windows.Input;
using WpfBrowserMVVM.Services;
using WpfBrowserMVVM.ViewModels;

namespace WpfBrowserMVVM.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            BrowserFeatureControl.SetIE11Mode();
            InitializeComponent();
            DataContext = new MainViewModel();
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Browser.SuppressScriptErrors(true);
            var vm = (MainViewModel)DataContext;
            await vm.InitializeAsync();
            Browser.Navigate(vm.Address);
        }

        private void GoButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateTo(AddressBox.Text);
        }

        private void AddressBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                NavigateTo(AddressBox.Text);
        }

        private async void NavigateTo(string address)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(address)) return;

                if (!address.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    address = "https://" + address;

                Browser.Navigate(address);

                var vm = (MainViewModel)DataContext;
                await vm.AddHistoryAsync(address);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Navigation error:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void HistoryBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (Browser == null || ((MainViewModel)DataContext).History.Count == 0) return;
            if (((System.Windows.Controls.ListBox)sender).SelectedItem is WpfBrowserMVVM.Models.HistoryEntry entry)
            {
                Browser.Navigate(entry.Url);
                AddressBox.Text = entry.Url;
            }
        }
    }
}
