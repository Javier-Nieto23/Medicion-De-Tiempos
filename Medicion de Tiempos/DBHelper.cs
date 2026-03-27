using System.Data.SqlClient;

namespace Medicion_de_Tiempos
{
    public static class DBHelper
    {
        // Shared connection string for the application
        public static readonly string ConnectionString =
        //"servidor de prueba local

        "Server=BOD-LT-i5-04;Database=MedidorTiempos;User Id=sa;Password=T3ch4dm1n;";
        //conexion a servidor actual
       //"Server=172.20.20.26;Database=MedidorTiempos;User Id=MedTiempos;Password=T3ch4dm1n;";
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
