# Phase 2 · Recording and temperature history

[Project overview](../../README.md) · [Windows app](../../app/README.md)

**Status** · Complete in v0.2.0

Record a session and review CPU and GPU temperature history in the app. The live readings, chart, and CSV use the same temperature samples.

## Recording workflow

1. Select **Start recording** to take a sample and begin a new session. Each fresh sample adds to the chart using the current sampling interval.
2. Select **Stop recording** to freeze the session chart for review. The session stays available until you start another recording or close the app.
3. Select **Export CSV** and choose a destination to save the recorded session.

## Chart and CSV

Show the CPU and GPU as separate lines on one chart. Use elapsed time on the horizontal axis and temperature in °C on the vertical axis. Hover over a point to see the local sample time and temperature. Plot samples at their actual times so changes to the sampling interval are visible. When a sensor is unavailable, leave a gap in its line and keep plotting the other sensor.

Export one CSV row per recorded sample with the columns `timestamp`, `cpu_temp_c`, and `gpu_temp_c`. Write the full timestamp with its UTC offset and leave unavailable readings blank.

## Acceptance checks

- [x] Record a session and change the interval from two seconds to five seconds. Compare the spacing on the chart with the exported timestamps.
- [x] Stop recording and hover over an earlier point. Confirm that the chart is available for review and that the point matches the corresponding CSV row.
- [x] Simulate a missing GPU sample. Confirm that the GPU line has a gap, the CPU line continues, and the CSV row has an empty GPU field.
- [x] Open the exported CSV in a spreadsheet and check that both temperature columns contain numeric values for available readings.

Verified on 2026-12-14 with simulated sensor readings in the Windows app. The checks covered the 2-to-5-second interval change, the frozen chart after stopping, hover selection, and the missing GPU gap. Excel text import preserved numeric temperatures, the full timestamp as text, and the empty GPU cell.
