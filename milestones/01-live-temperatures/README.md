# First milestone · Live temperatures

[Project overview](../../README.md) · [Build and test plan](../../tests/README.md)

The first milestone is a live display with an adjustable sampling interval.

- [ ] Read and display the CPU package or control temperature and the discrete GPU temperature in °C.
- [x] Show the local time of the latest sample. Keep the full timestamp and its UTC offset in the sample.
- [x] Use a two-second default interval and apply interval changes while the app is running.
- [x] Show **Unavailable** for a missing sensor and keep refreshing any sensor still reporting.

The RTX 5050 reading was verified under load. The Ryzen package reading was unavailable on the test laptop without PawnIO. Bench validation of the CPU reading is pending.
