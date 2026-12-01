# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

ShortTextHelper is a small Windows Forms tray utility (C#, .NET Framework 4.8, old-style non-SDK `.csproj`) for storing reusable text snippets. The user picks a snippet in a grid; its text is copied to the clipboard, a usage counter is incremented, and the window hides to the system tray. There are no tests and no third-party dependencies. The directory is a git repository; build output, installer output and the `.pfx` signing key are in `.gitignore`.

## Build and run

The project is a classic MSBuild project, so `dotnet build` is not the intended toolchain; use Visual Studio's MSBuild:

```powershell
# from the solution root
& "$(& "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -prerelease -find MSBuild\**\Bin\MSBuild.exe)" ShortTextHelper.sln /p:Configuration=Debug
.\ShortTextHelper\bin\Debug\ShortTextHelper.exe
```

**Installer (NSIS):** run `installer\build.ps1`. It does a Release build, copies `LICENSE` to `installer\build\LICENSE.txt` with a UTF-8 BOM and CRLF endings (NSIS needs the BOM for Polish characters), and runs `makensis`. Output goes to `installer\out\ShortTextHelper-Setup-<version>.exe`, and the version is read from the built exe. `installer\ShortTextHelper.nsi` must stay UTF-8 with BOM.
- The installer is per-machine (Program Files, HKLM uninstall entry). Its optional autostart writes the per-user HKCU `Run` value; installers up to 26.12.1 wrote HKLM, and current ones delete both on install and uninstall and is translated into the same 5 languages as the app; new installer texts need a `LangString` for each language.
- It never kills a running ShortTextHelper, because unsaved changes are only written when the window closes; it asks the user to close the app instead.
- The uninstaller keeps user data in `%APPDATA%\ShortTextHelper`.
- To preview the pages without UAC while the app is running: `makensis /DSKIP_APP_CHECK ShortTextHelper.nsi "/XRequestExecutionLevel user" "/XOutFile <path>"`.

Legacy distribution uses ClickOnce publishing (`PublishUrl` = `C:\Temp\ShortTextHelper\`, manifest signed with `ShortTextHelper_TemporaryKey.pfx`). The version is maintained by hand in two places that should be kept in sync: `AssemblyVersion`/`AssemblyFileVersion` in `Properties/AssemblyInfo.cs` (shown in the window title as `APPIT v.x.x.x.x`) and `ApplicationVersion`/`ApplicationRevision` in the `.csproj`. The scheme is date-based (`YY.MM.DD.rev`). When `rev` is 0, the window title, installer file name and the Apps & features entry show only three parts (e.g. `26.12.1`).

New source files must be added to the `.csproj` `<Compile Include=...>` list by hand, because old-style projects do not glob.

## Architecture

- **The `DataGridView` is the in-memory source of truth.** `WndMain` loads `StorageModel` once at startup into grid rows, and every create/edit/delete/usage change mutates the grid cells directly. On `FormClosing`, if the `Modified` flag is set, `StorageModel.LoadItems(Grid.Rows)` rebuilds the model from the grid (sorted by usages, descending) and saves it. There is no save on change; data is only persisted when the window closes.
- Grid cells are accessed by column name (`TitleColumn`, `TextColumn`, `UsagesColumn`, `TakeColumn`, defined in `WndMain.Designer.cs`). Renaming columns in the designer breaks `StorageModel.LoadItems` and `WndMain`.
- **Persistence** (`Classes/Storage.cs`): XML via `XmlSerializer` to `%APPDATA%\ShortTextHelper\storage.xml`, UTF-16 encoded. The path is shown in the status bar (`tsslPath`) and reused as the save path. In `ShortTextItemModel`, `TextContent` is `[XmlIgnore]` and is serialized as Base64 UTF-8 through `TextContentEncoded`. Keep that property pair intact so existing user files still load.
- `WndEditItem` is a modal dialog used for both create (parameterless ctor) and edit (ctor taking a `ShortTextItemModel`); the result is read from `editItem.Data` after `DialogResult.OK`.
- **Look and feel** (`Classes/Theme.cs`, `ModernToolStripRenderer.cs`, `FlatButton.cs`): a flat Windows 11-style theme applied at runtime from each form's `ApplyTheme()`, called right after `InitializeComponent()`. The mode (System/Light/Dark) comes from options; System follows the Windows app mode (registry `AppsUseLightTheme`). Set the environment variable `SHORTTEXTHELPER_THEME=light|dark` to force one when testing. Colors come from `Theme` fields, so don't hardcode colors in designer files. Toolbar icons are glyphs from Segoe Fluent Icons / Segoe MDL2 Assets via `Theme.Glyph`; the `icons8-*.png` resources are only a fallback. The grid's look (flat header, row hover, the rounded "Copy" button, the empty-state message) is drawn in `WndMain` handlers (`Grid_CellPainting`, `Grid_CellFormatting`, `Grid_Paint`).
- **Options** (`WndOptions`, opened by the gear button `tsbSettings`): language (or automatic), theme (System/Light/Dark), start with Windows, start maximized. Language, theme and start-maximized are stored in `storage.xml` (`StorageModel.Language`/`Theme`/`StartMaximized`) and written immediately when the options window is confirmed (`WndMain.SaveData`). Start with Windows is not stored there: `Classes/Autostart.cs` reads and writes the HKCU `Run` value `ShortTextHelper`, and can only remove a legacy HKLM value with admin rights. Start maximized shows the window at launch instead of starting hidden in the tray. Changing the theme re-runs `Theme.SetMode` + `ApplyTheme()` live, so `ApplyTheme` methods must stay idempotent.
- **Localization** (`Classes/Localization.cs`): the UI comes in en, pl, de, es and it. Every user-visible text is a property of `Strings` that calls `Pick(en, pl, de, es, it)`, with the arguments in the order of `Localization.Supported`. Don't hardcode UI text in forms or designer files; texts are applied in each form's `ApplyTexts()` (main window) or constructor/`ApplyTheme()` (edit window). The chosen language is saved as `Language` in `storage.xml` (null means follow the Windows display language). Set the environment variable `SHORTTEXTHELPER_LANG=de` (etc.) to force a language when testing. Product name and window title are not translated.
- **DPI**: `Program.Main` calls `SetProcessDPIAware()`. Forms scale through `AutoScaleMode.Font`, with Segoe UI 9.75pt and `AutoScaleDimensions` 7×17. Pixel values set in code (grid column widths, row heights, paddings, ToolStrip item sizes) are not scaled automatically and must be wrapped in `Theme.S(px)`.
- Tray behaviour: `notifyIcon` is always visible. The app starts hidden in the tray: `SetVisibleCore` blocks showing until the first tray click, but still creates the handle so Windows shutdown closes (and saves) the form. A left click on the tray icon toggles the window (`ToggleWindow`); if a dialog is open, the click activates the dialog instead of hiding. The right-click menu (`BuildTrayMenu`) has Show/Hide and Exit; Exit calls `Close()`, so `WndMain_FormClosing` still saves. Minimizing, double-clicking a row, or clicking "Copy" also hides the window.

## Conventions

- Any action that changes grid data must call `SetModified()`, or the change is lost when the window closes.
- Some comments are in Polish.
