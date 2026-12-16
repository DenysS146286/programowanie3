using Biblioteka.Services;
using Biblioteka.ViewModels;

namespace Biblioteka.Tests
{
    // 6.7 - zamiast okienek MessageBox - atrapa, ktora zawsze potwierdza
    public class FakeDialogService : IDialogService
    {
        public bool Potwierdz(string tekst) { return true; }
        public void Informacja(string tekst) { }
    }

    // 6.7 - testy MainVM na repozytoriach w pamieci, bez bazy danych.
    // To jest wymierna korzysc z podzialu na warstwy: VM zna tylko interfejsy.
    public class MainVMTests
    {
        private MainVM StworzVM(InMemoryKsiazkaRepository ksiazkaRepo)
        {
            return new MainVM(ksiazkaRepo, new InMemoryKategoriaRepository(), new FakeDialogService());
        }

        [Fact]
        public async Task Odswiez_WczytujeWszystkieKsiazki()
        {
            MainVM vm = StworzVM(new InMemoryKsiazkaRepository());

            await vm.OdswiezCommand.ExecuteAsync(null);

            Assert.Equal(11, vm.Ksiazki.Count);
            Assert.Equal("Wczytano 11 ksiazek", vm.Komunikat);
        }

        [Fact]
        public async Task Wyszukiwanie_PoAutorze_ZwracaJednaKsiazke()
        {
            MainVM vm = StworzVM(new InMemoryKsiazkaRepository());
            vm.Fraza = "lem";

            await vm.OdswiezCommand.ExecuteAsync(null);

            Assert.Single(vm.Ksiazki);
            Assert.Equal("Solaris", vm.Ksiazki[0].Tytul);
        }

        [Fact]
        public async Task Filtr_KategoriaIT_ZwracaTrzyKsiazki()
        {
            MainVM vm = StworzVM(new InMemoryKsiazkaRepository());
            vm.FiltrKategoriiId = 3; // IT

            await vm.OdswiezCommand.ExecuteAsync(null);

            Assert.Equal(3, vm.Ksiazki.Count);
        }

        [Fact]
        public async Task Dodaj_DodajeIZaznaczaNowaKsiazke()
        {
            MainVM vm = StworzVM(new InMemoryKsiazkaRepository());
            await vm.OdswiezCommand.ExecuteAsync(null);

            await vm.DodajCommand.ExecuteAsync(null);

            Assert.Equal(12, vm.Ksiazki.Count);
            Assert.NotNull(vm.WybranaKsiazka);
            Assert.Equal(12, vm.WybranaKsiazka!.Id);
        }

        [Fact]
        public async Task BladRepozytorium_NieWywalaAplikacji_TylkoKomunikat()
        {
            MainVM vm = new MainVM(new InMemoryKsiazkiRepoTest(), new InMemoryKategoriaRepository(), new FakeDialogService());

            await vm.OdswiezCommand.ExecuteAsync(null);

            Assert.StartsWith("Blad", vm.Komunikat);
        }
    }
}