using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using projet_test_res.Data;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using projet_test_res.Models;

namespace projet_test_res.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CalendarController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CalendarController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Méthode pour récupérer les réservations
        [HttpGet("reservations")]
        public IActionResult GetReservations()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var events = _context.Reservations
                .Select(r => new
                {
                    title = r.ResponsableReservation,
                    start = r.DateDebut,
                    end = r.DateFin,
                    salle = r.Salle,
                    description = r.Description,
                    site = r.Site,
                    equipement = r.Equipement,
                    responsable = r.ResponsableReservation,
                    isOwner = r.UserId == userId
                })
                .ToList();

            return Ok(events);
        }

        // Méthode pour modifier une réservation (PUT)
        [HttpPut("reservations/{id}")]
        public async Task<IActionResult> UpdateReservation(int id, [FromBody] Reservation updatedReservation)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var reservation = _context.Reservations.FirstOrDefault(r => r.Id == id);

            if (reservation == null)
            {
                return NotFound("Reservation not found"); // Correction ici
            }

            // Vérifier que l'utilisateur connecté est le propriétaire de la réservation
            if (reservation.UserId != userId)
            {
                return Forbid("You are not allowed to modify this reservation"); // Correction ici
            }

            // Mettre à jour les propriétés de la réservation
            reservation.DateDebut = updatedReservation.DateDebut;
            reservation.DateFin = updatedReservation.DateFin;
            reservation.Salle = updatedReservation.Salle;
            reservation.Description = updatedReservation.Description;
            reservation.Site = updatedReservation.Site;
            reservation.Equipement = updatedReservation.Equipement;
            reservation.ResponsableReservation = updatedReservation.ResponsableReservation;

            _context.Reservations.Update(reservation);
            await _context.SaveChangesAsync();

            return Ok("Reservation updated successfully");
        }

        // Méthode pour supprimer une réservation (DELETE)
        [HttpDelete("reservations/{id}")]
        public async Task<IActionResult> DeleteReservation(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var reservation = _context.Reservations.FirstOrDefault(r => r.Id == id);

            if (reservation == null)
            {
                return NotFound("Reservation not found"); // Correction ici
            }

            // Vérifier que l'utilisateur connecté est le propriétaire de la réservation
            if (reservation.UserId != userId)
            {
                return Forbid("You are not allowed to delete this reservation"); // Correction ici
            }

            _context.Reservations.Remove(reservation);
            await _context.SaveChangesAsync();

            return Ok("Reservation deleted successfully");
        }
    }
}
