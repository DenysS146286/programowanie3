using Biblioteka.Models;

namespace Biblioteka.Services
{
    public interface IKategoriaRepository
    {
        Task<IReadOnlyList<Kategoria>> GetAllAsync();
        Task DeleteAsync(int id);                                   // 6.4
        Task PrzeniesIUsunAsync(int zId, int doId);                 // 6.5
        Task<IReadOnlyList<StatystykaKategorii>> GetStatystykiAsync(); // 6.6
    }
}
