using System.Windows;
using System.IO;

namespace RecallBell;

public partial class App : System.Windows.Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        if(e.Args.Contains("--preview"))
            DataStore.TestFolder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Mivu-Preview");
        base.OnStartup(e);
        DispatcherUnhandledException += (_, args) =>
        {
            try
            {
                Directory.CreateDirectory(DataStore.Folder);
                File.WriteAllText(Path.Combine(DataStore.Folder, "error.log"), args.Exception.ToString());
            }
            catch { }
            System.Windows.MessageBox.Show($"Mivu: {args.Exception.Message}", "Mivu", MessageBoxButton.OK, MessageBoxImage.Error);
            args.Handled = true;
        };
    }
}
