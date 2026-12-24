# Configuration

**Status: proposed.** Names may change before the first release.

Files live in `%USERPROFILE%\.config\cocuyo\`: `config.json` and a `themes`
folder. The configuration is JSON with comments and reloads when it is saved.

```jsonc
{
  "theme": "glass",
  "bar": {
    "position": "bottom", // "top" or "bottom"
    "mode": "fixed"       // "fixed" or "autoHide"
  },
  "docks": [
    { "islands": ["music"] },
    { "islands": ["apps", "weather", "system"] }
  ],
  "nativeTaskbar": {
    "hide": false
  }
}
```

- An invalid file never breaks the bar. The last valid configuration stays in
  use, and the user is told what to correct.
- Themes contain data only: colors, typography, sizes, corners and opacity.
- A theme does not change the bar's position or mode.
- Islands that run user commands are out of scope until their security is designed.
