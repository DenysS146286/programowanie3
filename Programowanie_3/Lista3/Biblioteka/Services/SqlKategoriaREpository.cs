using Biblioteka.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Biblioteka.Services
{
    public class SqlKategoriaRepository : IKategoriaRepository
    {
        private readonly string connectionString;

        public SqlKategoriaRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public async Task<IReadOnlyList<Kategoria>> GetAllAsync()
        {
            List<Kategoria> wynik = new List<Kategoria>();
            try
            {
                using SqlConnection conn = new SqlConnection(connectionString);
                await conn.OpenAsync();
                using SqlCommand cmd = new SqlCommand("SELECT Id, Nazwa FROM dbo.Kategorie ORDER BY Nazwa", conn);
                using SqlDataReader reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    Kategoria k = new Kategoria();
                    k.Id = reader.GetInt32(0);
                    k.Nazwa = reader.GetString(1);
                    wynik.Add(k);
                }
            }
            catch (SqlException ex)
            {
                throw new BladBDException(ex);
            }
            return wynik;
        }

        // 6.4 - 547 = w kategorii sa ksiazki (klucz obcy)
        public async Task DeleteAsync(int id)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(connectionString);
                await conn.OpenAsync();
                using SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Kategorie WHERE Id = @Id", conn);
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                await cmd.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    throw new Exception("Nie mozna usunac - w tej kategorii sa ksiazki");
                throw new BladBDException(ex);
            }
        }

        // 6.5 - obie operacje w jednej transakcji
        public async Task PrzeniesIUsunAsync(int zId, int doId)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            await conn.OpenAsync();
            using SqlTransaction tx = conn.BeginTransaction();
            try
            {
                SqlCommand cmd1 = new SqlCommand("UPDATE dbo.Ksiazki SET KategoriaId = @Do WHERE KategoriaId = @Z", conn, tx);
                cmd1.Parameters.Add("@Do", SqlDbType.Int).Value = doId;
                cmd1.Parameters.Add("@Z", SqlDbType.Int).Value = zId;
                await cmd1.ExecuteNonQueryAsync();

                SqlCommand cmd2 = new SqlCommand("DELETE FROM dbo.Kategorie WHERE Id = @Z", conn, tx);
                cmd2.Parameters.Add("@Z", SqlDbType.Int).Value = zId;
                await cmd2.ExecuteNonQueryAsync();

                tx.Commit();
            }
            catch
            {
                tx.Rollback(); // blad -> cofamy wszystko
                throw;
            }
        }

        // 6.6 - procedura skladowana
        public async Task<IReadOnlyList<StatystykaKategorii>> GetStatystykiAsync()
        {
            List<StatystykaKategorii> wynik = new List<StatystykaKategorii>();
            using SqlConnection conn = new SqlConnection(connectionString);
            await conn.OpenAsync();
            using SqlCommand cmd = new SqlCommand("dbo.StatystykiKategorii", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            using SqlDataReader r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                StatystykaKategorii s = new StatystykaKategorii();
                s.Nazwa = r.GetString(0);
                s.Wszystkie = r.GetInt32(1);
                s.Przeczytane = r.GetInt32(2);
                wynik.Add(s);
            }
            return wynik;
        }
    }
}
