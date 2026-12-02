using Biblioteka.Models;
using Microsoft.Data.SqlClient;
using Biblioteka.Services;
using Biblioteka.ViewModels;
using System.Windows;
using Microsoft.Extensions.Configuration;

namespace Biblioteka
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            // 5.5 - conection string z pliku appsetings.json nie na sztywno w kodzie
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            string cs = config.GetConnectionString("Biblioteka")!;

            // ksiazkaRepo.SymulacjaBlad = true; // 4.7 - tryb testowy: symulacja bledu w repozytorium
            //repozytoria tworzymy tu, VM dostaje je przez konstruktor
            IKategoriaRepository kategoriaRepo = new InMemoryKategoriaRepository();
            IKsiazkaRepository ksiazkaRepo = new SqlKsiazkaRepository(cs);
            IDialogService dialog = new MessageBoxDailogService();

            MainWindow okno = new MainWindow();
            okno.DataContext = new MainVM(ksiazkaRepo, kategoriaRepo,dialog);
            okno.Show();
        }
    }

}
