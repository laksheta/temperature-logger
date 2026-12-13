namespace TemperatureLogger;

internal readonly record struct TemperatureSample(
    DateTimeOffset Timestamp,
    TemperatureReading? Cpu,
    TemperatureReading? Gpu);

internal readonly record struct TemperatureReading(float Celsius, string DeviceName, string SensorName);
