using TallerInyectores.DAL;
using TallerInyectores.Entities;
namespace TallerInyectores.BLL
{
    public class DashboardBLL
    {
        private readonly DashboardDAL _dal;
        public DashboardBLL(DashboardDAL dal) => _dal = dal;
        public Dashboard ObtenerDashboard() => _dal.ObtenerDashboard();
    }
}
