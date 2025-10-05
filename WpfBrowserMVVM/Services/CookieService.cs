using System;
using System.Runtime.InteropServices;
using System.Windows;

namespace WpfBrowserMVVM.Services
{
    public class CookieService
    {
        // Import InternetSetOption from wininet.dll to clear session cookies and cache
        [DllImport("wininet.dll", SetLastError = true)]
        private static extern bool InternetSetOption(IntPtr hInternet, int dwOption, IntPtr lpBuffer, int dwBufferLength);

        private const int INTERNET_OPTION_END_BROWSER_SESSION = 42;

        /// <summary>
        /// Clears all cookies and temporary internet data for the WebBrowser control.
        /// This affects Internet Explorer session data as well.
        /// </summary>
        public void ClearCookies()
        {
            try
            {
                // Clear all cookies and temporary data for IE / WebBrowser
                bool result = InternetSetOption(IntPtr.Zero, INTERNET_OPTION_END_BROWSER_SESSION, IntPtr.Zero, 0);

                if (result)
                {
                    MessageBox.Show("Cookies and browsing session cleared successfully.",
                        "Cookies Cleared", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Failed to clear cookies. Try running as administrator.",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error clearing cookies:\n{ex.Message}",
                    "Exception", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
