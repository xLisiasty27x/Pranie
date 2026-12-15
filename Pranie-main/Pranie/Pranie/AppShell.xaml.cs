namespace Pranie;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(CoToZnaczyPage), typeof(CoToZnaczyPage));
    }
}