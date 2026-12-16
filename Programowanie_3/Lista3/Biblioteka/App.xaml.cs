using Biblioteka.Services;
using Biblioteka.ViewModels;
using Microsoft.Extensions.Configuration;
using System.Windows;

namespace Biblioteka
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 5.5 - connection string z pliku appsettings.json, nie na sztywno
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();
            string cs = config.GetConnectionString("Biblioteka")!;

            // 5.11 - zamiast InMemory... tworzymy Sql...
            IKategoriaRepository kategoriaRepo = new SqlKategoriaRepository(cs);
            IKsiazkaRepository ksiazkaRepo = new SqlKsiazkaRepository(cs);
            IDialogService dialog = new MessageBoxDailogService();

            MainWindow okno = new MainWindow();
            okno.KategoriaRepo = kategoriaRepo; // 6.4 - repo dla okna kategorii
            okno.DataContext = new MainVM(ksiazkaRepo, kategoriaRepo, dialog);
            okno.Show();
        }
    }
}
