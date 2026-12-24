# Architecture

**Status: proposed.** No code exists yet.

## Projects

| Project | Responsibility | May reference |
| --- | --- | --- |
| `src/Cocuyo.Core` | Models, configuration, themes, island contracts | Nothing |
| `src/Cocuyo.Windows` | AppBar, native taskbar, windows, media, audio | Core |
| `src/Cocuyo.App` | WPF views, islands, composition, tray icon | Core, Windows |
| `src/Cocuyo.Watchdog` | Restores the native taskbar after a crash | Minimal native code |

Tests live in `tests/`, bundled themes in `themes/` and the configuration schema
in `schemas/`.

## Concepts

- **Bar:** the whole surface. Owns position, mode and reserved space.
- **Dock:** a group of islands. Separators divide islands inside a dock.
- **Island:** one feature, with full and compact views, an optional panel, a
  priority and a lifecycle.

When space runs out, islands compact in priority order. Integrations go first,
then weather. Apps and time are last.

## Updates

```text
Windows event or service -> Cocuyo.Windows -> island state -> WPF view
configuration saved      -> validate       -> apply, or keep the last valid one
```

## Known risks

| Risk | Response |
| --- | --- |
| WPF may not combine system blur with large rounded corners | Prototype first; fall back to plain translucency or reconsider the UI framework |
| Windows has no official API to replace the taskbar | Isolate the code, keep it opt-in, and add a watchdog |
| There is no official API to list other apps' tray icons | Research separately; expect it to depend on Windows internals |
| Windows updates may change shell behavior | Check supported builds and fail back to the native taskbar |

Bloom's public documentation reports a working tray integration based on the
registry and UI Automation. It shows that the feature is possible, not that the
approach is stable. Bloom is licensed under GPL-3.0: do not copy its code.
