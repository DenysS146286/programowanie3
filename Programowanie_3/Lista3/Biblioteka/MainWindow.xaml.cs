using Biblioteka.Services;
using Biblioteka.ViewModels;
using Biblioteka.Views;
using System.Windows;

namespace Biblioteka
{
    public partial class MainWindow : Window
    {
        // 6.4 - repo dla okna kategorii, ustawiane w App.xaml.cs
        public IKategoriaRepository KategoriaRepo { get; set; } = null!;

        public MainWindow()
        {
            InitializeComponent();
        }

        // Konstruktor VM nie moze byc async - nie da sie w nim zrobic await
        // Dlatego dane wczytujemy dopiero po zaladowaniu okna, przez komende VM
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await ((MainVM)DataContext).OdswiezCommand.ExecuteAsync(null);
        }

        // 6.4 - otwieranie okna to sprawa widoku, wiec code-behind
        private async void KategorieButton_Click(object sender, RoutedEventArgs e)
        {
            KategorieVM vm = new KategorieVM(KategoriaRepo);
            await vm.WczytajCommand.ExecuteAsync(null);

            KategorieWindow okno = new KategorieWindow();
            okno.DataContext = vm;
            okno.Owner = this;
            okno.ShowDialog();

            // po zamknieciu okna kategorie mogly sie zmienic
            await ((MainVM)DataContext).OdswiezCommand.ExecuteAsync(null);
        }
    }
}
