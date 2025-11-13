using System.Collections.Generic;

namespace projet_test_res.Models
{
    public class Site
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public List<Salle> Salles { get; set; } = new List<Salle>(); // Relation avec Salle
    }
}
