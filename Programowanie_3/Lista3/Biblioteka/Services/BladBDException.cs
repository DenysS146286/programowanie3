using Microsoft.Data.SqlClient;

namespace Biblioteka.Services
{
    public class BladBDException : Exception
    {
        public BladBDException(SqlException ex) : base(Opis(ex), ex) { 
        
        }
        private static string Opis(SqlException ex)
        {
            switch (ex.Number) {
                case -2:
                case -1:
                case 2:
                case 53:
                    return "Nie mozna polaczyc sie z baza danych";
                case 547:
                    return "Naruszenie klucza obcego";
                case 2601:
                case 2627:
                    return "Taki rekord juz istnieje";
                case 18456:
                    return "Niepoprawny login lub haslo";
                default:
                    return "Blad bazy danych: " + ex.Message;
            }
        }
    }
}
