# Codex Meter for Windows

Codex Meter is a native Windows system tray widget that monitors your OpenAI Codex API usage, rate limits, and reset credits in real time. It sits quietly in your taskbar and provides a beautiful, native-feeling, borderless interface built with WPF.

This is the official Windows port of the [original macOS Codex Meter widget](https://github.com/webcoda-sydney/Codex-meter).

## Features

- 🔋 **Live Usage Gauges**: Real-time monitoring of your primary and weekly Codex plan limits.
- 🎨 **Beautiful Native UI**: Built with WPF, featuring a dark-mode fluent design, rounded corners, and semi-transparent window effects.
- ⚙️ **Customizable Views**: Choose between Circular, Horizontal Bar, or Battery meter visual styles.
- 🔄 **Auto-Refresh**: Configurable polling intervals keep your dashboard up to date in the background.
- ✨ **Spark Support**: Optionally display remaining limits for the Codex-Spark tier.
- 💳 **Reset Credit Bank**: Track the status and expiry of your granted capacity reset credits.
- 🌗 **Colour Tints**: Cycle through curated glowing accents (Aurora, Moss, Cinder) for a personalized look.

## Prerequisites

- Windows 10 or Windows 11
- [.NET 10.0 Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)

## Installation & Setup

1. **Download the latest release** from the [Releases](https://github.com/webcoda-sydney/Codex-meter/releases) page.
2. Extract the ZIP file to a folder of your choice.
3. Run `CodexMeter.exe`.

### Setting your Credentials

Since Codex API endpoints are private, the app requires your session token to fetch data:

1. Create a folder named `.codex` in your Windows User profile directory (e.g., `C:\Users\YourUsername\.codex`).
2. Inside that folder, create a file named `auth.json`.
3. Add the following JSON structure to the file, replacing `"YOUR_ACCESS_TOKEN"` with your actual Codex token:

```json
{
  "tokens": {
    "access_token": "YOUR_ACCESS_TOKEN"
  }
}
```

Once saved, right-click the Codex Meter icon in your system tray and select **Refresh Now**.

## Compiling from Source

To build the app yourself, you'll need the [.NET 10.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) installed.

```powershell
# Clone the repository
git clone https://github.com/webcoda-sydney/Codex-meter.git
cd Codex-meter/CodexMeter

# Build and run the app
dotnet run
```

## Architecture

This project is built using C# and WPF on .NET 10.0. 
- **MVVM Pattern**: Utilizes `CommunityToolkit.Mvvm` for clean separation of UI and logic via Source Generators.
- **System Tray**: Uses `Hardcodet.NotifyIcon.Wpf` to provide a robust tray icon and background lifecycle.
- **Settings**: Simple, portable JSON-based configuration saved to `%APPDATA%\CodexMeter\settings.json`.

## License

This project is open-sourced under the MIT License.
