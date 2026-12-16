using Biblioteka.Models;
using Biblioteka.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Biblioteka.ViewModels
{
    // 6.4 / 6.5 / 6.6 - osobny ViewModel okna kategorii
    public partial class KategorieVM : ObservableObject
    {
        private readonly IKategoriaRepository repo;

        public KategorieVM(IKategoriaRepository repo)
        {
            this.repo = repo;
        }

        [ObservableProperty] private ObservableCollection<Kategoria> kategorie = new();
        [ObservableProperty] private ObservableCollection<StatystykaKategorii> statystyki = new();
        [ObservableProperty] private Kategoria? wybrana;
        [ObservableProperty] private Kategoria? docelowa;
        [ObservableProperty] private string komunikat = "";

        [RelayCommand]
        private async Task Wczytaj()
        {
            try
            {
                Kategorie = new ObservableCollection<Kategoria>(await repo.GetAllAsync());
                Statystyki = new ObservableCollection<StatystykaKategorii>(await repo.GetStatystykiAsync());
            }
            catch (Exception ex)
            {
                Komunikat = ex.Message;
            }
        }

        [RelayCommand]
        private async Task Usun()
        {
            if (Wybrana == null) return;
            try
            {
                await repo.DeleteAsync(Wybrana.Id);
                await Wczytaj();
                Komunikat = "Usunieto";
            }
            catch (Exception ex)
            {
                Komunikat = ex.Message;
            }
        }

        [RelayCommand]
        private async Task PrzeniesIUsun()
        {
            if (Wybrana == null || Docelowa == null || Wybrana.Id == Docelowa.Id) return;
            try
            {
                await repo.PrzeniesIUsunAsync(Wybrana.Id, Docelowa.Id);
                await Wczytaj();
                Komunikat = "Przeniesiono i usunieto";
            }
            catch (Exception ex)
            {
                Komunikat = "Wycofano: " + ex.Message;
            }
        }
    }
}
