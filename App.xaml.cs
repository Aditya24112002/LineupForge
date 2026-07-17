using System.Windows;
using LineupForge.Helpers;

namespace LineupForge;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        AppPaths.EnsureDirectories();
        base.OnStartup(e);
    }
}