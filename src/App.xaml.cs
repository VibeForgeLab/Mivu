using System.Windows;
using System.IO;

namespace RecallBell;

public partial class App : System.Windows.Application
{
    private System.Threading.EventWaitHandle? activate;
    private System.Threading.RegisteredWaitHandle? handler;
    protected override void OnExit(ExitEventArgs e)
    {
        handler?.Unregister(null);
        activate?.Dispose();
        base.OnExit(e);
    }
    protected override void OnStartup(StartupEventArgs e)
    {
        if(e.Args.Contains("--preview"))
            DataStore.TestFolder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Mivu-Preview");
        if(DataStore.TestFolder==null){
            string instance=DataStore.LocalCopy?"Mivu.Local18":"Mivu";
            activate=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset,
                @"Local\VibeForgeLab."+instance+".Activate",out bool primary);
            if(!primary){
                if(!e.Args.Contains("--startup"))activate.Set();
                Shutdown();
                return;
            }
            handler=System.Threading.ThreadPool.RegisterWaitForSingleObject(activate,(_,_)=>{
                Dispatcher.InvokeAsync(()=>{
                    if(MainWindow is MainWindow w){w.Show();w.WindowState=WindowState.Normal;w.Activate();}
                });
            },null,System.Threading.Timeout.Infinite,false);
        }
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
