# Visual overview

[Project overview](../README.md) · [Windows app design](../app/README.md)

```mermaid
flowchart LR
    CPU["CPU package or control sensor"] --> Reader["LibreHardwareMonitorLib"]
    GPU["Discrete GPU sensor"] --> Reader
    Interval["Editable sampling interval"] --> Reader
    Reader --> Sample["Timestamped CPU and GPU sample"]
    Sample --> Display["Live Windows display"]
```
