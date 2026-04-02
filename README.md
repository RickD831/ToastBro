# ToastBro

A Windows system tray app that pops a "Toasted!" notification on demand — inspired by the classic gag from 90s arcade fighting games — with sound, animation, and configurable behavior.

<img src="ToastBro/ToastBro.png" width="70%">

## Features

- **System tray** — lives quietly in your taskbar; double-click or right-click to trigger
- **Global hotkey** — Ctrl+Shift+T fires it from anywhere
- **Stream Deck / external trigger** — launch the exe with `--toast` to signal the running instance
- **Settings UI** — popup duration, screen corner, optional screen shake, start with Windows
- **Multi-variant support** — drop extra `ToastBro*.png` and `ToastedBruh*.mp3` files next to the exe; one is picked randomly each time

## Requirements

- Windows 10/11
- [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8)

## Usage

Download the [latest release](#), extract, and run `ToastBro.exe`. It starts in the system tray.

| Action | How |
|--------|-----|
| Trigger toast | Double-click tray icon, or Ctrl+Shift+T |
| Open settings | Right-click tray icon → Settings |
| Stream Deck button | Point to `ToastBro.exe` with argument `--toast` |
| Add image variants | Drop `ToastBro2.png`, `ToastBro3.png`, etc. next to the exe |
| Add sound variants | Drop `ToastedBruh2.mp3`, `ToastedBruh3.mp3`, etc. next to the exe |

## Building from source

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8).

```bash
dotnet publish -c Release -r win-x64 --no-self-contained
```

Output: `bin\Release\net8.0-windows\win-x64\publish\`

Copy that folder somewhere permanent. The exe needs to stay alongside the `.png` and `.mp3` files.
