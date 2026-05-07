using Microsoft.AspNetCore.Mvc.Rendering;
using WildTrail_Dapper.Models.Entities;

namespace WildTrail_Dapper.Models.ViewModels
{
    public class ReservationCreateViewModel
    {
        public Reservation Reservation { get; set; } = new();

        public List<SelectListItem> Customers { get; set; } = new();
        public List<SelectListItem> CampSites { get; set; } = new();
        public List<SelectListItem> Guides { get; set; } = new();

        public List<string> StatusList { get; set; } = new()
        {
            "Onaylandı", "Beklemede", "İptal", "Tamamlandı"
        };
    }
}