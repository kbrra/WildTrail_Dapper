using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WildTrail_Dapper.Models.Entities;
using WildTrail_Dapper.Models.ViewModels;
using WildTrail_Dapper.Repositories.Interfaces;

namespace WildTrail_Dapper.Controllers
{
    public class ReservationController : Controller
    {
        private readonly IReservationRepository _repo;
        private readonly ICustomerRepository _customerRepo;
        private readonly ICampSiteRepository _campSiteRepo;
        private readonly IGuideRepository _guideRepo;

        public ReservationController(
            IReservationRepository repo,
            ICustomerRepository customerRepo,
            ICampSiteRepository campSiteRepo,
            IGuideRepository guideRepo)
        {
            _repo = repo;
            _customerRepo = customerRepo;
            _campSiteRepo = campSiteRepo;
            _guideRepo = guideRepo;
        }

        public async Task<IActionResult> Index(
            string? customerName, string? status, string? campSiteName,
            DateTime? startDate, DateTime? endDate, int page = 1)
        {
            var vm = new ReservationListViewModel
            {
                CustomerName = customerName,
                Status = status,
                CampSiteName = campSiteName,
                StartDate = startDate,
                EndDate = endDate,
                CurrentPage = page,
                PageSize = 12
            };

            vm.TotalCount = await _repo.GetFilteredCountAsync(
                customerName, status, campSiteName, startDate, endDate);
            vm.Reservations = await _repo.GetPagedAsync(
                page, 12, customerName, status, campSiteName, startDate, endDate);

            return View(vm);
        }

        private async Task<ReservationCreateViewModel> BuildCreateVm(Reservation? r = null)
        {
            var customers = (await _customerRepo.GetAllAsync()).ToList();
            var campSites = (await _campSiteRepo.GetAllAsync()).ToList();
            var guides = (await _guideRepo.GetAllAsync()).ToList();

            return new ReservationCreateViewModel
            {
                Reservation = r ?? new Reservation(),
                Customers = customers.Select(c =>
                    new SelectListItem(c.FullName, c.Id.ToString())).ToList(),
                CampSites = campSites.Select(c =>
                    new SelectListItem(c.Name, c.Id.ToString())).ToList(),
                Guides = guides.Select(g =>
                    new SelectListItem(g.FullName, g.Id.ToString())).ToList(),
            };
        }

        public async Task<IActionResult> Create()
            => View(await BuildCreateVm());

        [HttpPost]
        public async Task<IActionResult> Create(Reservation model)
        {
            await _repo.AddAsync(model);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return View(await BuildCreateVm(item));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Reservation model)
        {
            await _repo.UpdateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _repo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}