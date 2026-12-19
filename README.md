# NeoShell

A minimalist dark Windows 11 desktop-shell prototype built with C# and WPF.

## Current prototype (v0.1.0)

- Borderless, full-screen desktop-style window.
- Dark desktop canvas and bottom taskbar.
- Live clock and date.
- CPU and RAM usage widget (Windows API).
- Calendar widget with month navigation.
- Weather widget placeholder (live provider integration is planned).
- Buttons to launch Explorer, Settings, and Notepad.
- GitHub Actions workflow to build a Windows x64 artifact.

> This is an application prototype, not yet a replacement for `explorer.exe`.
> Keep the Windows shell enabled while testing. Shell replacement, taskbar/window
> management, desktop icons, and recovery handling are later milestones.

## Requirements

- Windows 10/11 x64
- .NET 8 SDK

## Run locally

```powershell
dotnet restore
dotnet run --project src/NeoShell.App/NeoShell.App.csproj
```

## Publish a standalone folder

```powershell
dotnet publish src/NeoShell.App/NeoShell.App.csproj -c Release -r win-x64 --self-contained true
```

The output is under:

`src/NeoShell.App/bin/Release/net8.0-windows/win-x64/publish/`

## Repository layout

```text
.github/workflows/build.yml   CI build
src/NeoShell.App/             WPF application
config/settings.json          User-facing defaults
```

## Roadmap

1. **v0.1** Desktop prototype, widgets, bottom dock.
2. **v0.2** Settings window, wallpaper selection, widget layout persistence.
3. **v0.3** App launcher, search, pinned applications.
4. **v0.4** Window enumeration, active-window indicators, tray integration.
5. **v0.5** File manager integration and desktop shortcuts.
6. **v1.0** Optional shell registration with explicit recovery path and rollback.

## Safety

Do not terminate Explorer or change the Windows `Winlogon` shell registry value
while using this prototype. A real shell replacement must include startup,
crash recovery, safe mode/recovery instructions, and a tested way to restore
`explorer.exe`.
