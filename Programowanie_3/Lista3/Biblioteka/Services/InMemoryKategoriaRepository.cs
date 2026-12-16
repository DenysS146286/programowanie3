using Biblioteka.Models;

namespace Biblioteka.Services
{
    public class InMemoryKategoriaRepository : IKategoriaRepository
    {
        private readonly List<Kategoria> kategorie = DaneStartowe.Kategorie();

        public Task<IReadOnlyList<Kategoria>> GetAllAsync()
        {
            List<Kategoria> wynik = new List<Kategoria>();
            foreach (Kategoria k in kategorie)
            {
                wynik.Add(new Kategoria { Id = k.Id, Nazwa = k.Nazwa });
            }
            return Task.FromResult<IReadOnlyList<Kategoria>>(wynik);
        }

        // Usuwanie, transakcja i procedura sa tylko w SQL - w pamieci nie obslugujemy
        public Task DeleteAsync(int id)
        {
            throw new NotSupportedException("Tylko w SQL");
        }

        public Task PrzeniesIUsunAsync(int zId, int doId)
        {
            throw new NotSupportedException("Tylko w SQL");
        }

        public Task<IReadOnlyList<StatystykaKategorii>> GetStatystykiAsync()
        {
            throw new NotSupportedException("Tylko w SQL");
        }
    }
}
