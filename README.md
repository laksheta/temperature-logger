# Temperature Logger

A Windows 11 desktop app for reading CPU and GPU temperatures directly. The first milestone is a live display with an adjustable sampling interval. Later releases will add CSV logging and use live samples for optional fan control.

[Visual overview](visuals/README.md)

## Status

The repository is ready for Phase 1 development. The first test machine is an ASUS TUF Gaming A16 FA608UH with a Ryzen 7 260 and an NVIDIA GeForce RTX 5050 Laptop GPU.

## First milestone · Live temperatures

- [ ] Read and display the CPU package or control temperature and the discrete GPU temperature in °C.
- [ ] Show the local time of the latest sample. Keep the full timestamp and its UTC offset in the sample.
- [ ] Use a two-second default interval and apply interval changes while the app is running.
- [ ] Show **Unavailable** for a missing sensor and keep refreshing any sensor still reporting.

## Project files

- [Windows app design](app/README.md)
- [Build and test plan](tests/README.md)
- [Bluetooth Vortex Cooling Pad](https://github.com/laksheta/vortex-bluetooth-cooling-pad) · Companion fan controller project
