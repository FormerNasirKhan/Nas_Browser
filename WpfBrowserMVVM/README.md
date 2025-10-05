# WPF Browser (MVVM, .NET 8)

A minimal, production-ready starter for a desktop browser using **WPF + MVVM + WebView2**.

## Features
- .NET 8, MVVM (CommunityToolkit.Mvvm)
- WebView2 (Chromium/Edge) rendering
- Back/Forward/Reload, URL bar
- **History** (persisted to `%LOCALAPPDATA%\WpfBrowserMVVM\history.json`)
- **Clear Cookies** button (uses WebView2 CookieManager + ClearBrowsingData when available)
- Clear History

## Prereqs
- Windows 10/11
- .NET 8 SDK
- Microsoft Edge WebView2 Runtime (usually preinstalled, otherwise install from Microsoft)

## Get started
```bash
dotnet build
dotnet run
```
or open the solution in Visual Studio and press F5.

## NuGet packages
- `Microsoft.Web.WebView2` (embedded Chromium engine)
- `CommunityToolkit.Mvvm` (INPC + commands)

## Notes
- Cookie clearing calls `CoreWebView2.CookieManager.DeleteAllCookies()` and, if available on your runtime, `Profile.ClearBrowsingDataAsync(Cookies)`.
- History is capped to 500 entries for simplicity; adjust in `MainViewModel`.
- You can extend with tabs by hosting multiple WebView2 controls (or a custom tab item holding URL + history) and a `SelectedTabIndex` in the VM.