# Windows app

[Project overview](../README.md) · [Visual overview](../visuals/README.md)

## Phase 1

Use C# and LibreHardwareMonitorLib to read sensors directly. Keep sensor access separate from the window so the same samples can later feed CSV export or a fan controller.

- Read the CPU package or control sensor. On the Ryzen 7 260, start by checking the reported CPU package and Tctl/Tdie sensors.
- Select the discrete NVIDIA GPU on the first test laptop. The integrated GPU must never fill in for a missing RTX 5050 reading.
- Create one sample per refresh with a `DateTimeOffset` timestamp and nullable CPU and GPU temperatures in °C. The sampling interval is a separate setting.
- Display both readings and the latest local sample time. Start at two seconds and apply a valid, positive interval change while the app is open.
- Show **Unavailable** for an absent reading, keep refreshing the other sensor, and show the temperature again when the reading returns.

## Later phases

Export timestamped samples to CSV. Use fresh samples in memory for any future Bluetooth fan control through the [cooling pad controller](https://github.com/laksheta/vortex-bluetooth-cooling-pad).
