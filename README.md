# ShortTextHelper

A small Windows tray utility for storing reusable text snippets. Pick a snippet from the list and its text is copied to the clipboard, ready to paste anywhere. The window then hides back to the system tray.

![Main window](docs/screenshots/main-light.png)

<details>
<summary>More screenshots</summary>

| | Light | Dark |
|---|---|---|
| Main window | ![](docs/screenshots/main-light.png) | ![](docs/screenshots/main-dark.png) |
| Edit snippet | ![](docs/screenshots/edit-light.png) | ![](docs/screenshots/edit-dark.png) |
| Options | ![](docs/screenshots/options-light.png) | ![](docs/screenshots/options-dark.png) |

</details>

## Features

- Store snippets with a title and text; create, edit and delete them from the main window.
- One click on **Copy** (or a double-click on a row) puts the text on the clipboard and hides the window.
- Usage counter per snippet; the list is sorted by the most used.
- Lives in the system tray: left-click the tray icon to show or hide the window, right-click for the menu.
- Light and dark theme (or follow the Windows setting), in a flat Windows 11 style.
- UI in English, Polish, German, Spanish and Italian (or follow the Windows display language).
- Options: start with Windows, start with the window shown instead of hidden in the tray.

## Requirements

- Windows 10 or 11
- .NET Framework 4.8

## Installation

Download `ShortTextHelper-Setup-<version>.exe` from the [Releases](https://github.com/askowron/ShortTextHelper/releases) page and run it. The installer can optionally set the app to start with Windows.

## Data

Snippets and settings are stored in `%APPDATA%\ShortTextHelper\storage.xml`. Changes are saved when the window is closed or the app exits (also on Windows shutdown). Uninstalling keeps this file.

## Building from source

The project is a classic (non-SDK) MSBuild project, so build it with Visual Studio or its MSBuild rather than `dotnet build`:

```powershell
& "$(& "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -prerelease -find MSBuild\**\Bin\MSBuild.exe)" ShortTextHelper.sln /p:Configuration=Release
.\ShortTextHelper\bin\Release\ShortTextHelper.exe
```

To build the installer, install [NSIS](https://nsis.sourceforge.io/) and run:

```powershell
.\installer\build.ps1
```

The output is written to `installer\out\`.

For testing, the environment variables `SHORTTEXTHELPER_LANG` (`en`, `pl`, `de`, `es`, `it`) and `SHORTTEXTHELPER_THEME` (`light`, `dark`) force the UI language and theme.

## License

[MIT](LICENSE) © 2021-2026 APPIT Adam Skowroński
