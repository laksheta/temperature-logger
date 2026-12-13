# Windows app

[Project overview](../README.md) · [Visual overview](../visuals/README.md)

## Build and run

Install the .NET 10 SDK on Windows 11. Run these commands from the repository root.

```powershell
dotnet build app/TemperatureLogger.csproj --configuration Release
dotnet run --project app/TemperatureLogger.csproj --configuration Release
```

To package a self-contained Windows x64 executable, run the following command. Open `app/bin/publish/win-x64/TemperatureLogger.exe` when the build finishes.

```powershell
dotnet publish app/TemperatureLogger.csproj --configuration Release --runtime win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true --output app/bin/publish/win-x64
```

## Read temperatures

The window shows the CPU package temperature, NVIDIA GPU core temperature, and the local time of the latest sample. The refresh starts at two seconds. Enter a whole number from 1 to 3600 and select **Apply** to change it while the app is open. Hover over a reading for the sensor name or over the last sample time for its full timestamp and UTC offset.

The app reads sensors directly through LibreHardwareMonitorLib. It samples the CPU package or control sensor and selects an NVIDIA device for the GPU field. A missing reading displays **Unavailable** while the other reading continues to update.

The Ryzen package sensor uses PawnIO, and some sensor access may require administrator privileges. The NVIDIA GPU can report independently. [LibreHardwareMonitor sensor access](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor#librehardwaremonitorlib) · [PawnIO](https://pawnio.eu/)

## Later phases

Export timestamped samples to CSV. Use fresh samples in memory for any future Bluetooth fan control through the [cooling pad controller](https://github.com/laksheta/vortex-bluetooth-cooling-pad).
