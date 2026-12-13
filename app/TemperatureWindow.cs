using System.Diagnostics;
using System.Globalization;

namespace TemperatureLogger;

internal sealed class TemperatureWindow : Form
{
    private const int DefaultIntervalSeconds = 2;
    private const int MaximumIntervalSeconds = 3600;

    private readonly Func<TemperatureSample> readTemperatures;
    private readonly System.Windows.Forms.Timer refreshTimer = new();
    private readonly ToolTip details = new();
    private readonly Font readingFont;
    private readonly Font statusFont;
    private readonly Label cpuValue = new() { Name = "cpuValue" };
    private readonly Label gpuValue = new() { Name = "gpuValue" };
    private readonly Label cpuDevice = new();
    private readonly Label gpuDevice = new();
    private readonly Label lastSample = new()
    {
        Name = "lastSample",
        Text = "Last sampled: Waiting for first sample",
        AutoSize = true,
        Margin = new Padding(0, 7, 8, 0)
    };
    private readonly Button refreshNow = new() { Name = "refreshNow", Text = "&Refresh now", AutoSize = true };
    private readonly TextBox intervalInput = new()
    {
        Name = "intervalInput",
        AccessibleName = "Sampling interval in seconds",
        Width = 64,
        MaxLength = 8,
        Text = DefaultIntervalSeconds.ToString(CultureInfo.CurrentCulture)
    };
    private readonly Label intervalError = new()
    {
        Name = "intervalError",
        AutoSize = true,
        Visible = false,
        ForeColor = SystemColors.WindowText,
        Margin = new Padding(0, 6, 0, 0)
    };
    private bool isSampling;
    private int intervalMilliseconds = DefaultIntervalSeconds * 1000;
    private long sampleStartedAt;

    public TemperatureWindow(Func<TemperatureSample> readTemperatures)
    {
        this.readTemperatures = readTemperatures;
        readingFont = new Font(Font.FontFamily, 22, FontStyle.Bold);
        statusFont = new Font(Font.FontFamily, 16, FontStyle.Bold);

        Text = "Temperature Logger";
        AutoScaleMode = AutoScaleMode.Dpi;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(540, 258);
        MinimumSize = SizeFromClientSize(new Size(500, 258));

        var layout = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 4,
            Dock = DockStyle.Fill,
            Padding = new Padding(18)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        layout.Controls.Add(CreateReadingCard("CPU package", cpuValue, cpuDevice), 0, 0);
        layout.Controls.Add(CreateReadingCard("NVIDIA GPU", gpuValue, gpuDevice), 1, 0);
        var sampleControls = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            Margin = new Padding(0, 12, 0, 4)
        };
        sampleControls.Controls.AddRange([lastSample, refreshNow]);
        layout.Controls.Add(sampleControls, 0, 1);
        layout.SetColumnSpan(sampleControls, 2);
        var intervalControls = CreateIntervalControls();
        layout.Controls.Add(intervalControls, 0, 2);
        layout.SetColumnSpan(intervalControls, 2);
        layout.Controls.Add(intervalError, 0, 3);
        layout.SetColumnSpan(intervalError, 2);
        Controls.Add(layout);

        refreshTimer.Tick += RefreshTemperatures;
        refreshNow.Click += RefreshTemperatures;
        Shown += RefreshTemperatures;
    }

    private GroupBox CreateReadingCard(string heading, Label value, Label device)
    {
        var card = new GroupBox
        {
            Text = heading,
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            Margin = new Padding(0, 0, 8, 0)
        };
        var readings = new TableLayoutPanel { ColumnCount = 1, RowCount = 2, Dock = DockStyle.Fill };
        readings.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        readings.RowStyles.Add(new RowStyle(SizeType.Absolute, (2 * device.Font.Height) + device.Margin.Vertical));

        value.Text = "Waiting…";
        value.AccessibleName = $"{heading} temperature";
        value.Font = statusFont;
        value.Dock = DockStyle.Fill;
        value.TextAlign = ContentAlignment.MiddleLeft;

        device.AutoEllipsis = true;
        device.Dock = DockStyle.Fill;
        readings.Controls.Add(value, 0, 0);
        readings.Controls.Add(device, 0, 1);
        card.Controls.Add(readings);
        return card;
    }

    private FlowLayoutPanel CreateIntervalControls()
    {
        var intervalControls = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            Margin = Padding.Empty
        };
        var caption = new Label
        {
            Text = "Sampling interval (seconds)",
            AutoSize = true,
            Margin = new Padding(0, 7, 8, 0)
        };
        var apply = new Button { Name = "applyInterval", Text = "&Apply", AutoSize = true };
        apply.Click += ApplyInterval;
        AcceptButton = apply;
        intervalControls.Controls.AddRange([caption, intervalInput, apply]);
        return intervalControls;
    }

    private void ApplyInterval(object? sender, EventArgs args)
    {
        if (!int.TryParse(intervalInput.Text.Trim(), NumberStyles.None, CultureInfo.CurrentCulture, out var seconds)
            || seconds is < 1 or > MaximumIntervalSeconds)
        {
            intervalError.Text = $"Enter a whole number from 1 to {MaximumIntervalSeconds}.";
            intervalError.Visible = true;
            return;
        }

        intervalMilliseconds = seconds * 1000;
        intervalError.Visible = false;

        if (refreshTimer.Enabled)
        {
            ScheduleNextSample();
        }
    }

    private async void RefreshTemperatures(object? sender, EventArgs args)
    {
        if (isSampling)
        {
            return;
        }

        isSampling = true;
        refreshNow.Enabled = false;
        refreshTimer.Stop();
        sampleStartedAt = Stopwatch.GetTimestamp();

        TemperatureSample sample;
        try
        {
            sample = await Task.Run(readTemperatures);
        }
        catch (Exception error)
        {
            Debug.WriteLine(error);
            sample = new TemperatureSample(DateTimeOffset.Now, null, null);
        }

        if (IsDisposed || Disposing)
        {
            return;
        }

        DisplayReading(cpuValue, cpuDevice, sample.Cpu);
        DisplayReading(gpuValue, gpuDevice, sample.Gpu);
        lastSample.Text = $"Last sampled: {sample.Timestamp.ToLocalTime():HH:mm:ss}";
        details.SetToolTip(lastSample, sample.Timestamp.ToString("O", CultureInfo.InvariantCulture));
        isSampling = false;
        refreshNow.Enabled = true;
        ScheduleNextSample();
    }

    private void ScheduleNextSample()
    {
        var elapsed = Stopwatch.GetElapsedTime(sampleStartedAt).TotalMilliseconds;
        refreshTimer.Interval = Math.Max(1, (int)Math.Ceiling(intervalMilliseconds - elapsed));
        refreshTimer.Start();
    }

    private void DisplayReading(Label value, Label device, TemperatureReading? reading)
    {
        value.Font = reading.HasValue ? readingFont : statusFont;
        value.Text = reading is { } temperature ? $"{temperature.Celsius:F1} °C" : "Unavailable";
        device.Text = reading?.DeviceName ?? string.Empty;
        details.SetToolTip(value, reading?.SensorName ?? string.Empty);
        details.SetToolTip(device, reading?.DeviceName ?? string.Empty);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            refreshTimer.Dispose();
            details.Dispose();
        }

        base.Dispose(disposing);

        if (disposing)
        {
            readingFont.Dispose();
            statusFont.Dispose();
        }
    }
}
