# Glass dock prototype

Answers issue #3 (HU-01): can WPF show a floating glass dock with large rounded
corners at a low cost? This code is throwaway. It does not reserve screen space
or touch the native taskbar, and CI does not build it.

## Variants

| Mode | Technique | Blur | Corners |
| --- | --- | --- | --- |
| `composition` | `Windows.UI.Composition` host backdrop in its own window, below a transparent WPF window | Yes | 18 px, antialiased |
| `system` | Documented DWM acrylic backdrop | Looked almost solid gray here | Set by Windows, about 8 px |
| `translucent` | Layered WPF window with a translucent fill | No | 18 px |

Captures, taken over the same scene:

![Composition](captures/composition.png)
![System](captures/system.png)
![Translucent](captures/translucent.png)

At 150% scaling, `composition` keeps its size, position, corners and sharpness:

![Composition at 150%](captures/composition-150.png)

## Measurements

Windows 11 build 26300, Ryzen 7 5700G, RTX 3060, 1920x1080 at 120 Hz, 100%
scaling, .NET SDK 10.0.405, Release build. Two runs of 6 seconds each, shown as
`run 1 / run 2`. CPU is a share of the whole processor. GPU is the 3D engine.

| Scene | Dock | App CPU % | App GPU % | App memory MB | DWM CPU % | DWM GPU % |
| --- | --- | --- | --- | --- | --- | --- |
| Still | none | | | | 0.38 / 0.02 | 0.04 / 0 |
| Still | translucent | 0.77 / 0 | 0 / 0 | 27.7 / 24.2 | 0.25 / 0 | 0 / 0 |
| Still | system | 0 / 0 | 0 / 0 | 25.2 / 24.7 | 0.05 / 0.03 | 0 / 0 |
| Still | composition | 0 / 0 | 0 / 0 | 24.8 / 24.9 | 0.03 / 0.02 | 0 / 0 |
| Moving | none | | | | 0.34 / 0.43 | 0.10 / 0.09 |
| Moving | translucent | 0 / 0 | 0 / 0 | 24.2 / 24.1 | 0.75 / 0.69 | 0.11 / 0.10 |
| Moving | system | 0 / 0 | 0 / 0 | 25.0 / 24.7 | 0.85 / 1.00 | 0.10 / 0.12 |
| Moving | composition | 0 / 0 | 0 / 0 | 24.9 / 25.0 | 0.68 / 0.46 | 0.14 / 0.14 |

The Desktop Window Manager (DWM) draws the blur, so its cost appears there. The
desktop was in normal use, so small differences between rows are noise. Memory is
the private working set of a dock with fixed content; the real app will use more.
After these runs the composition tint was darkened to improve text contrast.
That changes one color value and was not measured again.

## Recommendation

Keep WPF and use the composition backdrop. It matches the approved design, uses
documented Windows APIs, and added no measurable idle cost.

## Not verified

- Changing the scaling or resolution while the dock is running, and moving between
  monitors. The 150% test started the dock after the change.
- Integrated or older GPUs, and laptops on battery.
- Behavior when transparency effects are off in Windows. A solid fallback is needed.
- Animating the size of the backdrop and the WPF window together.
- Several docks at once.

## Run it

On Windows 11 with the .NET 10 SDK, from this folder:

```powershell
dotnet build -c Release
powershell -ExecutionPolicy Bypass -File capture.ps1
powershell -ExecutionPolicy Bypass -File measure.ps1
```
