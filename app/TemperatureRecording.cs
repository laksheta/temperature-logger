using System.Diagnostics;
using System.Globalization;

namespace TemperatureLogger;

internal readonly record struct RecordedTemperature(TimeSpan Elapsed, TemperatureSample Sample);

internal sealed class TemperatureRecording
{
    private readonly List<RecordedTemperature> samples = [];
    private long startedAt;

    public IReadOnlyList<RecordedTemperature> Samples => samples;
    public bool IsRecording { get; private set; }

    public void Start()
    {
        samples.Clear();
        startedAt = Stopwatch.GetTimestamp();
        IsRecording = true;
    }

    public void Stop() => IsRecording = false;

    public bool Add(TemperatureSample sample)
    {
        if (!IsRecording)
        {
            return false;
        }

        samples.Add(new RecordedTemperature(Stopwatch.GetElapsedTime(startedAt), sample));
        return true;
    }

    public void ExportCsv(string path)
    {
        var destination = Path.GetFullPath(path);
        var folder = Path.GetDirectoryName(destination)!;
        var temporaryPath = Path.Combine(folder, $".temperature-logger-{Guid.NewGuid():N}.tmp");

        try
        {
            using (var writer = new StreamWriter(temporaryPath))
            {
                writer.WriteLine("timestamp,cpu_temp_c,gpu_temp_c");
                foreach (var entry in samples)
                {
                    var sample = entry.Sample;
                    writer.Write(sample.Timestamp.ToString("O", CultureInfo.InvariantCulture));
                    writer.Write(',');
                    writer.Write(FormatCelsius(sample.Cpu));
                    writer.Write(',');
                    writer.WriteLine(FormatCelsius(sample.Gpu));
                }
            }

            File.Move(temporaryPath, destination, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }

    private static string? FormatCelsius(TemperatureReading? reading) =>
        reading?.Celsius.ToString("R", CultureInfo.InvariantCulture);
}
