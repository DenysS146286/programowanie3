using Biblioteka.Models;
using Biblioteka.Services;

namespace Biblioteka.Tests
{
    // 4.7 / 6.7 - repozytorium testowe, ktore zawsze rzuca wyjatek.
    // Symuluje awarie warstwy danych tylko w testach - kod produkcyjny
    // nie ma zadnego "trybu testowego".
    public class InMemoryKsiazkiRepoTest : IKsiazkaRepository
    {
        public Task<IReadOnlyList<Ksiazka>> GetAllAsync()
        {
            throw new InvalidOperationException("Symulacja bledu warstwy danych");
        }

        public Task<IReadOnlyList<Ksiazka>> SearchAsync(string fraza)
        {
            throw new InvalidOperationException("Symulacja bledu warstwy danych");
        }

        public Task<Ksiazka?> GetByIdAsync(int id)
        {
            throw new InvalidOperationException("Symulacja bledu warstwy danych");
        }

        public Task<int> AddAsync(Ksiazka k)
        {
            throw new InvalidOperationException("Symulacja bledu warstwy danych");
        }

        public Task UpdateAsync(Ksiazka k)
        {
            throw new InvalidOperationException("Symulacja bledu warstwy danych");
        }

        public Task DeleteAsync(int id)
        {
            throw new InvalidOperationException("Symulacja bledu warstwy danych");
        }
    }
}