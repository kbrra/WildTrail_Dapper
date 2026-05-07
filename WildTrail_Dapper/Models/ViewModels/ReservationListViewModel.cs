using WildTrail_Dapper.Models.Entities;

namespace WildTrail_Dapper.Models.ViewModels
{
    public class ReservationListViewModel
    {
        // Veriler
        public IEnumerable<Reservation> Reservations { get; set; } = new List<Reservation>();

        // Filtreleme
        public string? CustomerName { get; set; }
        public string? Status { get; set; }
        public string? CampSiteName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // Paging
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 12;
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

        public List<string> StatusList { get; set; } = new()
        {
            "Onaylandı", "Beklemede", "İptal", "Tamamlandı"
        };
    }
}