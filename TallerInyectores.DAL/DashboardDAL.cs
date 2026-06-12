using System.Data;
using System.Data.SqlClient;
using TallerInyectores.Entities;
namespace TallerInyectores.DAL
{
    public class DashboardDAL
    {
        private readonly ConexionDB _conexion;
        public DashboardDAL(ConexionDB conexion) => _conexion = conexion;

        public Dashboard ObtenerDashboard()
        {
            var dash = new Dashboard();
            using var con = _conexion.ObtenerConexion();
            con.Open();

            using (var cmd = new SqlCommand("sp_Dashboard", con) { CommandType = CommandType.StoredProcedure })
            {
                using var dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    dash.OrdenesTotalHoy   = Convert.ToInt32(dr["OrdenesTotalHoy"]);
                    dash.OrdenesPendientes = Convert.ToInt32(dr["OrdenesPendientes"]);
                    dash.OrdenesEnProceso  = Convert.ToInt32(dr["OrdenesEnProceso"]);
                    dash.OrdenesTerminadas = Convert.ToInt32(dr["OrdenesTerminadas"]);
                    dash.OrdenesPagadas    = Convert.ToInt32(dr["OrdenesPagadas"]);
                    dash.IngresosMes       = Convert.ToDecimal(dr["IngresosMes"]);
                    dash.TotalClientes     = Convert.ToInt32(dr["TotalClientes"]);
                }
            }

            using (var cmd = new SqlCommand("sp_UltimasOrdenes", con) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@Top", 5);
                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                    dash.UltimasOrdenes.Add(new Orden
                    {
                        IdOrden        = Convert.ToInt32(dr["IdOrden"]),
                        Estado         = dr["Estado"].ToString()!,
                        FechaIngreso   = Convert.ToDateTime(dr["FechaIngreso"]),
                        Total          = Convert.ToDecimal(dr["Total"]),
                        NombreCliente  = dr["NombreCliente"].ToString()!,
                        NombreMecanico = dr["NombreMecanico"].ToString()!
                    });
            }

            return dash;
        }
    }
}
