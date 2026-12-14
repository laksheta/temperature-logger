using System.Drawing.Drawing2D;

namespace TemperatureLogger;

internal sealed class TemperatureHistoryChart : Control
{
    private static readonly Color CpuColor = Color.FromArgb(175, 66, 29);
    private static readonly Color GpuColor = Color.FromArgb(0, 114, 130);

    private readonly TemperatureRecording recording;
    private readonly ToolTip pointDetails = new();
    private int hoveredIndex = -1;

    public TemperatureHistoryChart(TemperatureRecording recording)
    {
        this.recording = recording;
        AccessibleName = "Recorded CPU and GPU temperature history";
        BackColor = SystemColors.Window;
        ForeColor = SystemColors.WindowText;
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    private Rectangle PlotBounds => Rectangle.FromLTRB(
        ScalePixels(56), ScalePixels(42), Width - ScalePixels(24), Height - ScalePixels(52));

    private int ScalePixels(int pixels) => (int)Math.Round(pixels * DeviceDpi / 96d);

    public void ClearPointDetails()
    {
        hoveredIndex = -1;
        pointDetails.Hide(this);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var plot = PlotBounds;
        if (plot.Width <= 0 || plot.Height <= 0)
        {
            return;
        }

        var graphics = e.Graphics;
        using var cpuPen = new Pen(CpuColor, ScalePixels(2));
        using var gpuPen = new Pen(GpuColor, ScalePixels(2)) { DashStyle = DashStyle.Dash };
        TextRenderer.DrawText(graphics, "Temperature (°C)", Font, new Point(ScalePixels(12), ScalePixels(12)), ForeColor);
        DrawLegendItem(graphics, Width - ScalePixels(146), "CPU", cpuPen);
        DrawLegendItem(graphics, Width - ScalePixels(80), "GPU", gpuPen);

        double lowest = double.PositiveInfinity;
        double highest = double.NegativeInfinity;
        var samples = recording.Samples;
        foreach (var entry in samples)
        {
            Include(entry.Sample.Cpu);
            Include(entry.Sample.Gpu);
        }

        if (double.IsPositiveInfinity(lowest))
        {
            var message = samples.Count > 0 ? "No temperatures are available in this session."
                : recording.IsRecording ? "Waiting for the first sample…" : "Select Start recording to plot temperatures.";
            TextRenderer.DrawText(graphics, message, Font, plot, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            return;
        }

        var minimum = Math.Floor((lowest - 3) / 5) * 5;
        var maximum = Math.Ceiling((highest + 3) / 5) * 5;
        var duration = Math.Max(1, samples[^1].Elapsed.TotalSeconds);
        DrawAxes(graphics, plot, minimum, maximum, duration);

        var state = graphics.Save();
        graphics.SetClip(Rectangle.Inflate(plot, ScalePixels(2), ScalePixels(2)));
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        DrawSeries(graphics, plot, minimum, maximum, duration, cpuPen, sample => sample.Cpu);
        DrawSeries(graphics, plot, minimum, maximum, duration, gpuPen, sample => sample.Gpu);
        graphics.Restore(state);

        void Include(TemperatureReading? reading)
        {
            if (reading is { } value)
            {
                lowest = Math.Min(lowest, value.Celsius);
                highest = Math.Max(highest, value.Celsius);
            }
        }
    }

    private void DrawLegendItem(Graphics graphics, int left, string title, Pen pen)
    {
        var lineY = ScalePixels(20);
        graphics.DrawLine(pen, left, lineY, left + ScalePixels(19), lineY);
        TextRenderer.DrawText(graphics, title, Font, new Point(left + ScalePixels(23), ScalePixels(12)), ForeColor);
    }

    private void DrawAxes(Graphics graphics, Rectangle plot, double minimum, double maximum, double duration)
    {
        const int divisions = 4;
        using var grid = new Pen(SystemColors.ControlLight);
        for (var tick = 0; tick <= divisions; tick++)
        {
            var fraction = tick / (double)divisions;
            var y = plot.Bottom - (int)Math.Round(fraction * plot.Height);
            var x = plot.Left + (int)Math.Round(fraction * plot.Width);
            graphics.DrawLine(grid, plot.Left, y, plot.Right, y);
            graphics.DrawLine(grid, x, plot.Top, x, plot.Bottom);

            var temperature = minimum + fraction * (maximum - minimum);
            var temperatureLabel = new Rectangle(0, y - ScalePixels(10), plot.Left - ScalePixels(8), ScalePixels(20));
            TextRenderer.DrawText(graphics, $"{temperature:0.#}", Font, temperatureLabel, ForeColor,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            var timeLabel = new Rectangle(x - ScalePixels(32), plot.Bottom + ScalePixels(5), ScalePixels(64), ScalePixels(18));
            TextRenderer.DrawText(graphics, FormatElapsed(fraction * duration), Font, timeLabel, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding);
        }

        TextRenderer.DrawText(graphics, "Elapsed time", Font,
            new Rectangle(plot.Left, plot.Bottom + ScalePixels(26), plot.Width, ScalePixels(18)), ForeColor,
            TextFormatFlags.HorizontalCenter);
    }

    private static string FormatElapsed(double seconds)
    {
        if (seconds < 60)
        {
            return $"{seconds:0.#} s";
        }

        var time = TimeSpan.FromSeconds(seconds);
        return time.TotalHours < 1 ? $"{time.Minutes}:{time.Seconds:00}" : $"{(long)time.TotalHours}:{time.Minutes:00}:{time.Seconds:00}";
    }

    private void DrawSeries(Graphics graphics, Rectangle plot, double minimum, double maximum, double duration,
        Pen pen, Func<TemperatureSample, TemperatureReading?> selectReading)
    {
        using var path = new GraphicsPath();
        using var marker = new SolidBrush(pen.Color);
        var radius = ScalePixels(2);
        PointF? previous = null;
        foreach (var entry in recording.Samples)
        {
            if (selectReading(entry.Sample) is not { } reading)
            {
                previous = null;
                continue;
            }

            var point = new PointF(
                plot.Left + (float)(entry.Elapsed.TotalSeconds / duration * plot.Width),
                plot.Bottom - (float)((reading.Celsius - minimum) / (maximum - minimum) * plot.Height));
            if (previous is { } lastPoint)
            {
                path.AddLine(lastPoint, point);
            }
            else
            {
                path.StartFigure();
                graphics.FillEllipse(marker, point.X - radius, point.Y - radius, radius * 2, radius * 2);
            }

            previous = point;
        }

        if (path.PointCount > 0)
        {
            graphics.DrawPath(pen, path);
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var samples = recording.Samples;
        var plot = PlotBounds;
        if (samples.Count == 0 || !plot.Contains(e.Location))
        {
            ClearPointDetails();
            return;
        }

        var duration = Math.Max(1, samples[^1].Elapsed.TotalSeconds);
        var target = TimeSpan.FromSeconds((e.X - plot.Left) / (double)plot.Width * duration);
        var index = FindNearestSample(samples, target);
        if (index == hoveredIndex)
        {
            return;
        }

        hoveredIndex = index;
        var entry = samples[index];
        var sample = entry.Sample;
        var text = $"{sample.Timestamp.ToLocalTime():yyyy-MM-dd HH:mm:ss}\nCPU: {Describe(sample.Cpu)}\nGPU: {Describe(sample.Gpu)}";
        pointDetails.Show(text, this, e.X + ScalePixels(14), e.Y + ScalePixels(18), 6000);
    }

    private static int FindNearestSample(IReadOnlyList<RecordedTemperature> samples, TimeSpan target)
    {
        var left = 0;
        var right = samples.Count - 1;
        while (left < right)
        {
            var middle = left + (right - left) / 2;
            if (samples[middle].Elapsed < target)
            {
                left = middle + 1;
            }
            else
            {
                right = middle;
            }
        }

        return left > 0 && target - samples[left - 1].Elapsed <= samples[left].Elapsed - target ? left - 1 : left;
    }

    private static string Describe(TemperatureReading? reading) =>
        reading is { } value ? $"{value.Celsius:F1} °C" : "Unavailable";

    protected override void OnMouseLeave(EventArgs e)
    {
        ClearPointDetails();
        base.OnMouseLeave(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            pointDetails.Dispose();
        }

        base.Dispose(disposing);
    }
}
