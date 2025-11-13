using projet_test_res.Models;
namespace projet_test_res
{
    public class Salle
    {
        public int Id { get; set; }
        public string? Nom { get; set; }
        public int Capacite { get; set; }
        public int SiteId { get; set; }
        public Site? Site { get; set; } // Relation avec Site
        public List<Reservation>? Reservations { get; set; } = new List<Reservation>();
    }
}
