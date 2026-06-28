#nullable disable
using PM2Examen0042.Data;

namespace PM2Examen0042;

public partial class App : Application
{
    public static SitioDatabase Database { get; private set; }

    public App()
    {
        InitializeComponent();

        string dbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "sitios.db3"
        );

        Database = new SitioDatabase(dbPath);
    }

    protected override Window CreateWindow(IActivationState activationState)
    {
        return new Window(new AppShell());
    }
}