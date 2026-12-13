# Build and test plan

[Project overview](../README.md) · [Windows app design](../app/README.md)

## Phase 1 validation

1. Build and open the app on Windows 11. Confirm that both temperatures and the latest local sample time are visible and that the default interval is two seconds.
2. On the ASUS TUF Gaming A16 FA608UH, record the sensor names the app selects. Apply CPU and GPU load separately and confirm the corresponding readings update. Verify that the GPU reading comes from the RTX 5050.
3. Change the interval from two seconds to five seconds while the app is open. Compare successive sample timestamps and confirm the refresh rate changes. Confirm that invalid input leaves the previous interval in effect.
4. Use a test sensor source to make one reading disappear and return. Confirm that the affected field shows **Unavailable**, the other reading and timestamp continue updating, and the missing value reappears.
5. Inspect a sample to confirm its timestamp contains the date, time, and UTC offset and that a missing value stays empty.

## Test record

| Date | Build | CPU sensor | GPU sensor | Interval and missing-reading checks | Result |
| --- | --- | --- | --- | --- | --- |
| | | | | | Pending |
