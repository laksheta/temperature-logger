# Phase 2 · Recording and temperature history

[Project overview](../../README.md) · [Windows app](../../app/README.md)

**Status** · Planned

Record a session and review CPU and GPU temperature history in the app. The live readings, chart, and CSV use the same temperature samples.

## Recording workflow

1. Select **Start recording** to begin a new session. Each fresh sample adds to the chart using the current sampling interval.
2. Select **Stop recording** to freeze the session chart for review. The session stays available until you start another recording or close the app.
3. Select **Export CSV** and choose a destination to save the recorded session.

## Chart and CSV

Show the CPU and GPU as separate lines on one chart. Use elapsed time on the horizontal axis and temperature in °C on the vertical axis. Hover over a point to see the local sample time and temperature. Plot samples at their actual times so changes to the sampling interval are visible. When a sensor is unavailable, leave a gap in its line and keep plotting the other sensor.

Export one CSV row per recorded sample with the columns `timestamp`, `cpu_temp_c`, and `gpu_temp_c`. Write the full timestamp with its UTC offset and leave unavailable readings blank.

## Acceptance checks

- [ ] Record a session and change the interval from two seconds to five seconds. Compare the spacing on the chart with the exported timestamps.
- [ ] Stop recording and hover over an earlier point. Confirm that the chart is available for review and that the point matches the corresponding CSV row.
- [ ] Simulate a missing GPU sample. Confirm that the GPU line has a gap, the CPU line continues, and the CSV row has an empty GPU field.
- [ ] Open the exported CSV in a spreadsheet and check that both temperature columns contain numeric values for available readings.
