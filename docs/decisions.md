# Decision log

Add new decisions at the end. To change one, add an entry that replaces it.

| ID | Date | Decision | Reason |
| --- | --- | --- | --- |
| D01 | 2026-12-23 | C#, WPF and .NET 10; build and test on Windows | Direct access to Windows APIs |
| D02 | 2026-12-23 | No accounts, telemetry or own server | Privacy and simplicity |
| D03 | 2026-12-23 | Appearance and layout come from local files | Users can build their own look |
| D04 | 2026-12-23 | Code and documentation in English; visible text in Spanish | Open collaboration, Spanish-speaking first users |
| D05 | 2026-12-23 | Cocuyo will replace the native taskbar, in stages | Never leave the user without essential functions |
| D06 | 2026-12-24 | Two modes: `fixed` at the edge, `autoHide` floating | Each mode has a shape that suits it |
| D07 | 2026-12-24 | Features are islands grouped into docks | Integrations can grow independently |
| D08 | 2026-12-24 | Apps, weather, system and time share the main dock | Keeps taskbar functions together |
| D09 | 2026-12-24 | Prototype the glass effect before building the app | It is the main technical risk of WPF |
| D10 | 2026-12-24 | Public, open-source repository | Anyone can try it and contribute |
| D11 | 2026-12-24 | `main` and `develop` change only through pull requests | Every change is reviewed and checked |
| D12 | 2026-12-24 | Felix approves pull requests opened by others; pull requests opened by Felix need no approval | Felix owns the project |
| D13 | 2026-12-24 | License the project under GPL-3.0 | Distributed modified versions must remain open |
| D14 | 2026-12-24 | Keep WPF, with a `Windows.UI.Composition` backdrop for the glass (confirms D01) | The [prototype](../prototypes/glass-dock/README.md) matched the design at no measurable idle cost |

## Open

- Minimum supported Windows 11 build.
- Glass behavior at 150% scaling and with Windows transparency effects off.
