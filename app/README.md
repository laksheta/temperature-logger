# Windows app

[Project overview](../README.md) · [Visual overview](../visuals/README.md)

## Download and run

Download [TemperatureLogger.exe for Windows x64](https://github.com/laksheta/temperature-logger/releases/latest/download/TemperatureLogger.exe) from GitHub Releases, then open it in File Explorer. The executable includes the .NET runtime and runs directly.

For the Ryzen package temperature, install the signed [PawnIO driver](https://pawnio.eu/). If the CPU field still shows **Unavailable**, close the app and open it using **Run as administrator**.

## Build from source

Install the .NET 10 SDK on Windows 11. Run these commands from the repository root.

```powershell
dotnet build app/TemperatureLogger.csproj --configuration Release
dotnet run --project app/TemperatureLogger.csproj --configuration Release
```

To package a self-contained Windows x64 executable, run the following command. Open `app/bin/publish/win-x64/TemperatureLogger.exe` when the build finishes.

```powershell
dotnet publish app/TemperatureLogger.csproj --configuration Release --runtime win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true --output app/bin/publish/win-x64
```

## Read temperatures

The window shows the CPU package temperature, NVIDIA GPU core temperature, and the local time of the latest sample. The refresh starts at two seconds. Enter a whole number from 1 to 3600 and select **Apply** to change it while the app is open. Select **Refresh now** to take a fresh sample immediately. Automatic sampling resumes at the selected interval. Hover over a reading for the sensor name or over the last sample time for its full timestamp and UTC offset.

The app reads sensors directly through LibreHardwareMonitorLib. It samples the CPU package or control sensor and selects an NVIDIA device for the GPU field. A missing reading displays **Unavailable** while the other reading continues to update.

The Ryzen package sensor uses PawnIO, and some sensor access may require administrator privileges. The NVIDIA GPU can report independently. [LibreHardwareMonitor sensor access](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor#librehardwaremonitorlib) · [PawnIO](https://pawnio.eu/)

## Record and review a session

1. Select **Start recording** to take a sample and begin plotting CPU and GPU temperatures.
2. Watch the chart while recording. **Refresh now** adds a sample, and changes to the sampling interval appear in the spacing between points. Hover over the chart to see a sample's local time and temperatures.
3. Select **Stop recording** to keep the chart available for review. Select **Export CSV** and choose a location to save the session.

The chart uses elapsed time and shows gaps for unavailable sensors. The session stays in memory until you start another recording or close the app.

The CSV columns are `timestamp`, `cpu_temp_c`, and `gpu_temp_c`. Timestamps include the UTC offset, and missing readings are blank. If your spreadsheet uses a different regional format, import the file with a comma delimiter and a period decimal separator. Import the timestamp column as text to preserve the full offset.
