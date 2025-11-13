using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace projet_test_res.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du responsable est requis.")]
        public string? ResponsableReservation { get; set; }

        [Required(ErrorMessage = "Le site est requis.")]
        public string? Site { get; set; }

        [Required(ErrorMessage = "La salle est requise.")]
        public string? Salle { get; set; }

        [Required(ErrorMessage = "La date de début est requise.")]
        public DateTime DateDebut { get; set; }

        [Required(ErrorMessage = "La date de fin est requise.")]
        public DateTime DateFin { get; set; }

        [Required(ErrorMessage = "Le type de réunion est requis.")]
        public string? TypeDeReunion { get; set; }

        [Required(ErrorMessage = "La description est requise.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "L'équipement est requis.")]
        public string? Equipement { get; set; }

        public List<ReservationEquipement>? ReservationEquipements { get; set; } // Liste des équipements

        // Ajoutez la propriété UserId
        public string? UserId { get; set; } // Clé étrangère pour l'utilisateur
        public User? User { get; set; } // Navigation vers l'utilisateur
    }
}
