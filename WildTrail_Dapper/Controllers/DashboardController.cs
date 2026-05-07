using Microsoft.AspNetCore.Mvc;
using WildTrail_Dapper.Models.ViewModels;
using WildTrail_Dapper.Repositories.Interfaces;

namespace WildTrail_Dapper.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IDashboardRepository _dashboard;

        public DashboardController(IDashboardRepository dashboard)
        {
            _dashboard = dashboard;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new DashboardViewModel
            {
                TotalReservations = await _dashboard.GetTotalReservationsAsync(),
                TotalRevenue = await _dashboard.GetTotalRevenueAsync(),
                TotalCustomers = await _dashboard.GetTotalCustomersAsync(),
                TotalCampSites = await _dashboard.GetActiveCampSitesAsync(),
                ReservationsByStatus = (await _dashboard.GetReservationsByStatusAsync()).ToList(),
                MonthlyRevenue = (await _dashboard.GetMonthlyRevenueAsync()).ToList(),
                TopCampSites = (await _dashboard.GetTopCampSitesAsync(5)).ToList(),
            };

            return View(vm);
        }
    }
}