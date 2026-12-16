using Biblioteka.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Biblioteka.Services
{
    public class SqlKsiazkaRepository : IKsiazkaRepository
    {
        private readonly string connectionString;

        // 5.7 - JOIN zeby wypelnic KategoriaNazwa
        private const string SelectSql =
            "SELECT k.Id, k.Tytul, k.Autor, k.RokWydania, k.KategoriaId, k.Przeczytana, c.Nazwa " +
            "FROM dbo.Ksiazki k " +
            "JOIN dbo.Kategorie c ON c.Id = k.KategoriaId";

        public SqlKsiazkaRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        // ===== 1. Odczyt wszystkich =====
        public async Task<IReadOnlyList<Ksiazka>> GetAllAsync()
        {
            List<Ksiazka> wynik = new List<Ksiazka>();
            try
            {
                using SqlConnection conn = new SqlConnection(connectionString);
                await conn.OpenAsync();
                using SqlCommand cmd = new SqlCommand(SelectSql + " ORDER BY k.Id", conn);
                using SqlDataReader reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    wynik.Add(Mapuj(reader));
                }
            }
            catch (SqlException ex)
            {
                throw new BladBDException(ex);
            }
            return wynik;
        }

        // ===== 2. Odczyt jednej =====
        public async Task<Ksiazka?> GetByIdAsync(int id)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(connectionString);
                await conn.OpenAsync();
                using SqlCommand cmd = new SqlCommand(SelectSql + " WHERE k.Id = @Id", conn);
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                using SqlDataReader reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return Mapuj(reader);
                }
                return null;
            }
            catch (SqlException ex)
            {
                throw new BladBDException(ex);
            }
        }

        // ===== 3. Dodawanie - 5.7 OUTPUT INSERTED.Id + ExecuteScalarAsync =====
        public async Task<int> AddAsync(Ksiazka k)
        {
            string sql =
                "INSERT INTO dbo.Ksiazki (Tytul, Autor, RokWydania, KategoriaId, Przeczytana) " +
                "OUTPUT INSERTED.Id " +
                "VALUES (@Tytul, @Autor, @RokWydania, @KategoriaId, @Przeczytana)";
            try
            {
                using SqlConnection conn = new SqlConnection(connectionString);
                await conn.OpenAsync();
                using SqlCommand cmd = new SqlCommand(sql, conn);
                DodajParametry(cmd, k);
                object? wynik = await cmd.ExecuteScalarAsync();
                return (int)wynik!;
            }
            catch (SqlException ex)
            {
                throw new BladBDException(ex);
            }
        }

        // ===== 4. Edycja =====
        public async Task UpdateAsync(Ksiazka k)
        {
            string sql =
                "UPDATE dbo.Ksiazki " +
                "SET Tytul = @Tytul, Autor = @Autor, RokWydania = @RokWydania, " +
                "KategoriaId = @KategoriaId, Przeczytana = @Przeczytana " +
                "WHERE Id = @Id";
            try
            {
                using SqlConnection conn = new SqlConnection(connectionString);
                await conn.OpenAsync();
                using SqlCommand cmd = new SqlCommand(sql, conn);
                DodajParametry(cmd, k);
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = k.Id;
                await cmd.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            {
                throw new BladBDException(ex);
            }
        }

        // ===== 5. Usuwanie =====
        public async Task DeleteAsync(int id)
        {
            string sql = "DELETE FROM dbo.Ksiazki WHERE Id = @Id";
            try
            {
                using SqlConnection conn = new SqlConnection(connectionString);
                await conn.OpenAsync();
                using SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                await cmd.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            {
                throw new BladBDException(ex);
            }
        }

        // 5.8 - tylko parametry, zadnego sklejania wartosci w tekst
        private static void DodajParametry(SqlCommand cmd, Ksiazka k)
        {
            cmd.Parameters.Add("@Tytul", SqlDbType.NVarChar, 200).Value = k.Tytul;
            cmd.Parameters.Add("@Autor", SqlDbType.NVarChar, 150).Value = k.Autor;

            // 5.9 - null zapisujemy jako DBNull.Value
            if (k.RokWydania == null)
                cmd.Parameters.Add("@RokWydania", SqlDbType.Int).Value = DBNull.Value;
            else
                cmd.Parameters.Add("@RokWydania", SqlDbType.Int).Value = k.RokWydania;

            cmd.Parameters.Add("@KategoriaId", SqlDbType.Int).Value = k.KategoriaId;
            cmd.Parameters.Add("@Przeczytana", SqlDbType.Bit).Value = k.Przeczytana;
        }

        // zamiana jednego wiersza z bazy na obiekt Ksiazka
        private static Ksiazka Mapuj(SqlDataReader r)
        {
            Ksiazka k = new Ksiazka();
            k.Id = r.GetInt32(0);
            k.Tytul = r.GetString(1);
            k.Autor = r.GetString(2);

            // 5.9 - przy odczycie sprawdzamy IsDBNull
            if (r.IsDBNull(3))
                k.RokWydania = null;
            else
                k.RokWydania = r.GetInt32(3);

            k.KategoriaId = r.GetInt32(4);
            k.Przeczytana = r.GetBoolean(5);
            k.KategoriaNazwa = r.GetString(6);
            return k;
        }
        // 6.1 - LIKE @fraza, znaki % dodajemy w C#, nie w tresci zapytania SQL
        public async Task<IReadOnlyList<Ksiazka>> SearchAsync(string fraza)
        {
            List<Ksiazka> wynik = new List<Ksiazka>();
            try
            {
                using SqlConnection conn = new SqlConnection(connectionString);
                await conn.OpenAsync();
                using SqlCommand cmd = new SqlCommand(SelectSql + " WHERE k.Tytul LIKE @fraza OR k.Autor LIKE @fraza", conn);
                cmd.Parameters.Add("@fraza", SqlDbType.NVarChar, 200).Value = "%" + fraza + "%";
                using SqlDataReader reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    wynik.Add(Mapuj(reader));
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