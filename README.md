# Temperature Logger

A Windows 11 desktop app for reading CPU and GPU temperatures directly. Later releases will add CSV logging and use live samples for optional fan control.

![Temperature Logger on Windows showing an RTX 5050 reading and an unavailable CPU package reading](visuals/temperature-logger.png)

[Visual overview](visuals/README.md)

## Status

The Phase 1 Windows app builds and runs. Live RTX 5050 temperatures are verified on the ASUS TUF Gaming A16 FA608UH. The Ryzen 7 260 package reading still needs a hardware check.

## Project files

- [Build and run the Windows app](app/README.md)
- [First milestone · Live temperatures](milestones/01-live-temperatures/README.md)
- [Build and test plan](tests/README.md)
- [Bluetooth Vortex Cooling Pad](https://github.com/laksheta/vortex-bluetooth-cooling-pad) · Companion fan controller project
