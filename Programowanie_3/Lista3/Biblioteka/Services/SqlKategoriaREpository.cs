using Biblioteka.Models;
using Microsoft.Data.SqlClient;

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
            string sql = "SELECT Id, Nazwa FROM dbo.Kategorie ORDER BY Nazwa";
            List<Kategoria> wynik = new List<Kategoria>();

            try
            {
                using SqlConnection conn = new SqlConnection(connectionString);
                await conn.OpenAsync();

                using SqlCommand cmd = new SqlCommand(sql, conn);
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
    }
}