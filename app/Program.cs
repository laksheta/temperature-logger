namespace TemperatureLogger;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        using var source = new LibreHardwareTemperatureSource();
        using var window = new TemperatureWindow(source.Read);
        Application.Run(window);
    }
}
