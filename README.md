# Cocuyo

A customizable taskbar replacement for Windows 11, built from independent
islands: your apps, the time, the song that is playing and, later, your own
integrations.

> **Status: planning.** There is nothing to install yet. The first milestone is
> a prototype that validates the glass effect and its resource usage.

## Goals

- Place the bar at the top or bottom of the screen.
- Keep it fixed to the edge, or floating and hidden until it is needed.
- Arrange islands into one or more docks.
- Customize layout and appearance through a text file that reloads on save.
- Stay close to 0% CPU while idle.
- Work without accounts, telemetry or a server of our own.

## Documentation

- [Architecture](docs/architecture.md)
- [Configuration](docs/configuration.md)
- [Decisions](docs/decisions.md)
- [Contributing](CONTRIBUTING.md)
- [Rules for AI agents](AGENTS.md)
- [Security](SECURITY.md)

## Technology

C#, WPF and .NET 10, on Windows 11. The glass prototype may lead us to revisit
WPF; see [the decision log](docs/decisions.md).

## License

Cocuyo is licensed under the [GNU General Public License v3.0](LICENSE).
