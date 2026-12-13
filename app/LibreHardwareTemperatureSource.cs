using System.Diagnostics;
using LibreHardwareMonitor.Hardware;

namespace TemperatureLogger;

internal sealed class LibreHardwareTemperatureSource : IDisposable
{
    private static readonly string[] CpuSensorNames =
    [
        "CPU Package",
        "Core (Tctl/Tdie)",
        "Core (Tdie)",
        "Core (Tctl)",
        "CPU (Tctl/Tdie)",
        "CPU (Tdie)",
        "CPU (Tctl)"
    ];

    private static readonly string[] GpuSensorNames = ["GPU Core"];

    private readonly Computer computer = new() { IsCpuEnabled = true, IsGpuEnabled = true };
    private readonly object sync = new();
    private bool isOpen;
    private bool isDisposed;

    public TemperatureSample Read()
    {
        lock (sync)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            if (!isOpen)
            {
                try
                {
                    computer.Open();
                    isOpen = true;
                }
                catch (Exception error)
                {
                    Debug.WriteLine(error);
                    computer.Close();
                    return new TemperatureSample(DateTimeOffset.Now, null, null);
                }
            }

            var hardware = computer.Hardware;
            var cpu = hardware.FirstOrDefault(device => device.HardwareType == HardwareType.Cpu);
            var gpu = hardware.FirstOrDefault(device => device.HardwareType == HardwareType.GpuNvidia);
            var cpuReading = ReadTemperature(cpu, CpuSensorNames);
            var gpuReading = ReadTemperature(gpu, GpuSensorNames);
            return new TemperatureSample(DateTimeOffset.Now, cpuReading, gpuReading);
        }
    }

    private static TemperatureReading? ReadTemperature(IHardware? device, string[] sensorNames)
    {
        if (device is null)
        {
            return null;
        }

        try
        {
            // A failed driver read can leave Value unchanged. A successful update
            // repopulates Min even when the temperature stays the same.
            foreach (var sensor in device.Sensors)
            {
                if (sensor.SensorType == SensorType.Temperature)
                {
                    sensor.ResetMin();
                }
            }

            device.Update();

            var sensors = device.Sensors;
            foreach (var name in sensorNames)
            {
                var sensor = Array.Find(sensors, candidate =>
                    candidate.SensorType == SensorType.Temperature &&
                    candidate.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

                // An inaccessible processor register can be reported as zero by the provider.
                if (sensor?.Min is not null && sensor.Value is float value && float.IsFinite(value) && value != 0)
                {
                    return new TemperatureReading(value, device.Name, sensor.Name);
                }
            }
        }
        catch (Exception error)
        {
            Debug.WriteLine(error);
        }

        return null;
    }

    public void Dispose()
    {
        lock (sync)
        {
            if (isDisposed)
            {
                return;
            }

            computer.Close();
            isDisposed = true;
        }
    }
}
