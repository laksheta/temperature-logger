# Temperature Logger

A Windows 11 desktop app for monitoring CPU and GPU temperatures, reviewing recorded sessions on a chart, and exporting them to CSV.

## Download and run

1. Download [TemperatureLogger.exe for Windows x64](https://github.com/laksheta/temperature-logger/releases/latest/download/TemperatureLogger.exe).
2. Open the downloaded file from File Explorer. The app is self-contained and runs directly.

### If CPU package shows Unavailable

Some CPU sensors, including the Ryzen 7 260 package sensor, need the PawnIO driver.

1. Download and install the signed **Official edition**. [PawnIO download](https://pawnio.eu/)
2. Close and reopen Temperature Logger.
3. If the reading is still unavailable, right-click `TemperatureLogger.exe` and select **Run as administrator**. [LibreHardwareMonitor sensor access](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor#librehardwaremonitorlib)

![Temperature Logger displaying an example CPU and GPU recording with an in-app history chart](visuals/temperature-logger.png)

*Example recording rendered in Temperature Logger.*

[Visual overview](visuals/README.md)

## Status

Phase 2 recording, history, and CSV export are available in v0.2.0. Live Ryzen 7 260 package and RTX 5050 GPU temperatures were verified on the ASUS TUF Gaming A16 FA608UH. The CPU reading was verified with PawnIO installed and the app running as administrator.

## Project files

- [Build and run the Windows app](app/README.md)
- [First milestone · Live temperatures](milestones/01-live-temperatures/README.md)
- [Phase 2 · Recording and temperature history](milestones/02-recording-and-history/README.md)
- [Build and test plan](tests/README.md)
- [Bluetooth Vortex Cooling Pad](https://github.com/laksheta/vortex-bluetooth-cooling-pad) · Companion fan controller project
