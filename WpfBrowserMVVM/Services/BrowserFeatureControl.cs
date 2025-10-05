using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.Reflection;

namespace WpfBrowserMVVM.Services
{
    public static class BrowserFeatureControl
    {
        private const string FEATURE_BROWSER_EMULATION = @"Software\Microsoft\Internet Explorer\Main\FeatureControl\FEATURE_BROWSER_EMULATION";

        public static void SetIE11Mode()
        {
            try
            {
                string appName = Process.GetCurrentProcess().ProcessName + ".exe";
                using (var key = Registry.CurrentUser.CreateSubKey(FEATURE_BROWSER_EMULATION, true))
                {
                    // 11001 = IE11 Edge mode
                    key?.SetValue(appName, 11001, RegistryValueKind.DWord);
                }
            }
            catch (Exception)
            {
                // silently ignore, app will still run in fallback mode
            }
        }
    }
}
