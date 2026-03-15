# PartsVisual

PartsVisual is a BepInEx mod for inspecting and visualizing ship or unit parts in tactical scenes.

Does it work? Yeah, does it give accurate positions and info? Not really. This is unfinished mod that was mostly a testbed for part detection and overlay tools. It can be useful for quick visual reference but the data is not guaranteed to be correct or comprehensive. Use it as a rough guide rather than a precise tool.

## Goal

Its goal is to make internal part layout and hit locations easier to inspect by adding hover detection, part highlighting, overlays, markers, and tooltip panels.

## Usage

- Start a tactical scene with a unit you want to inspect.
- Press the configured tool hotkey to enable the overlay. The default key is `F8`.
- Hover over ship parts to see tooltip data and highlighted selection feedback.
- Left-click to place a marker on a part or hit point.
- Right-click to clear the current marker.

## Main Areas

- renderer and collider scanning for parts
- hover and marker interaction tools
- tactical overlays and information panels
- optional synthetic colliders for better selection coverage

## Build And Deployment

- Build with `C:\Windows\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe PartsVisual\PartsVisual.sln /p:Configuration=Release`
- Release output is written to `PartsVisual\src\bin\dist`
- The project includes an optional post-build deploy step when `GamePluginsPath` or `WOTS_GAME_PLUGINS_PATH` is set