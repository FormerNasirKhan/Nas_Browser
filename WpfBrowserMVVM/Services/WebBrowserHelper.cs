using System.Reflection;
using System.Windows.Controls;

namespace WpfBrowserMVVM.Services
{
    public static class WebBrowserHelper
    {
        public static void SuppressScriptErrors(this WebBrowser webBrowser, bool hide = true)
        {
            if (webBrowser == null) return;

            // Use reflection to access the underlying ActiveX control
            var axIWebBrowser2 = webBrowser.GetType()
                .InvokeMember("AxIWebBrowser2",
                              BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetProperty,
                              null, webBrowser, new object[] { });

            if (axIWebBrowser2 == null) return;

            axIWebBrowser2.GetType().InvokeMember("Silent",
                BindingFlags.SetProperty, null, axIWebBrowser2, new object[] { hide });
        }
    }
}
