# Build and test plan

[Project overview](../README.md) · [Windows app](../app/README.md)

## Phase 1 validation

1. Build and open the app on Windows 11. Confirm that both temperatures and the latest local sample time are visible and that the default interval is two seconds.
2. On the ASUS TUF Gaming A16 FA608UH, record the sensor names the app selects. Apply CPU and GPU load separately and confirm the corresponding readings update. Verify that the GPU reading comes from the RTX 5050.
3. Change the interval from two seconds to one second while the app is open. Compare successive sample timestamps and confirm the refresh rate changes. Confirm that invalid input leaves the previous interval in effect.
4. Use a test sensor source to make one reading disappear and return. Confirm that the affected field shows **Unavailable**, the other reading and timestamp continue updating, and the missing value reappears.
5. Inspect a sample to confirm its timestamp contains the date, time, and UTC offset and that a missing value stays empty.

## Test record

| Date | Build | CPU sensor | GPU sensor | Interval and missing-reading checks | Result |
| --- | --- | --- | --- | --- | --- |
| 2026-12-13 | Release, Windows x64 | Ryzen 7 260 package unavailable without PawnIO | RTX 5050 Laptop GPU / GPU Core updated from 38.8 °C to 46.7 °C during a short CUDA workload | Simulated readings passed the 2-to-1-second change, invalid input, missing sensor recovery, and timestamp checks | GPU and simulated checks passed before PawnIO was installed. |
| 2026-12-13 | Release, Windows x64 | Ryzen 7 260 package displayed 46.1 °C with PawnIO installed and the app running as administrator | RTX 5050 Laptop GPU displayed 45.9 °C in the same sample | Both readings and the local sample time were visible in the running app. | Live CPU and GPU readings verified. |
