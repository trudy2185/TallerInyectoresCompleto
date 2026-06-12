using System.Data.SqlClient;
namespace TallerInyectores.DAL
{
    public class ConexionDB
    {
        private readonly string _connectionString;
        public ConexionDB(string connectionString) => _connectionString = connectionString;
        public SqlConnection ObtenerConexion() => new SqlConnection(_connectionString);
    }
}
