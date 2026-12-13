namespace TemperatureLogger;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        using var iconStream = typeof(Program).Assembly.GetManifestResourceStream("TemperatureLogger.AppIcon")
            ?? throw new InvalidOperationException("Application icon resource is missing.");
        using var icon = new Icon(iconStream);
        using var source = new LibreHardwareTemperatureSource();
        using var window = new TemperatureWindow(source.Read) { Icon = icon };
        Application.Run(window);
    }
}
