using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using projet_test_res.Data;
using projet_test_res.Models;
using System.Security.Claims;

public class ReservationsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReservationsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Reservations

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        // Si l'utilisateur est Admin, il peut voir toutes les réservations
        if (User.IsInRole("Admin"))
        {
            var allReservations = await _context.Reservations.ToListAsync();
            return View(allReservations);
        }
        else
        {
            // Sinon, l'utilisateur voit seulement ses réservations
            var userReservations = await _context.Reservations
                                                 .Where(r => r.UserId == userId)
                                                 .ToListAsync();
            return View(userReservations);
        }
    }



    // GET: Reservations/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null || _context.Reservations == null)
        {
            return NotFound();
        }

        var reservation = await _context.Reservations
            .FirstOrDefaultAsync(m => m.Id == id);

        if (reservation == null || (!User.IsInRole("Admin") && reservation.UserId != User.FindFirstValue(ClaimTypes.NameIdentifier)))
        {
            return NotFound();
        }

        return View(reservation);
    }

    // GET: Reservations/Create
    public IActionResult Create(DateTime? selectedDateDebut, DateTime? selectedDateFin)
    {
        var reservation = new Reservation
        {
            DateDebut = selectedDateDebut ?? DateTime.Now,
            DateFin = selectedDateFin ?? DateTime.Now
        };

        return View(reservation);
    }

    // POST: Reservations/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,ResponsableReservation,Site,Salle,DateDebut,DateFin,TypeDeReunion,Description,Equipement")] Reservation reservation)
    {
        // Vérifiez si la date de fin est inférieure à la date de début
        if (reservation.DateFin < reservation.DateDebut)
        {
            ModelState.AddModelError("DateFin", "La date de fin ne peut pas être inférieure à la date de début.");
            return View(reservation);
        }

        if (ModelState.IsValid)
        {
            // Obtenez l'ID de l'utilisateur connecté
            reservation.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Si l'utilisateur n'est pas Admin, vérifiez les conflits de réservation
            if (!User.IsInRole("Admin"))
            {
                bool hasConflict = await HasReservationConflict(reservation.Site, reservation.Salle, reservation.DateDebut, reservation.DateFin);
                if (hasConflict)
                {
                    // Ajouter un message d'erreur pour indiquer le conflit de réservation
                    ModelState.AddModelError("", "Une réservation existe déjà pour cette salle et ce site dans la période donnée.");
                    return View(reservation);
                }
            }

            // Ajoutez la réservation si toutes les validations sont passées
            _context.Add(reservation);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(reservation);
    }

    // Méthode pour vérifier les conflits de réservation
    private async Task<bool> HasReservationConflict(string site, string salle, DateTime dateDebut, DateTime dateFin)
    {
        return await _context.Reservations
            .AnyAsync(r => r.Site == site && r.Salle == salle &&
                           r.DateDebut.Date == dateDebut.Date && // Même jour
                           r.DateDebut < dateFin && r.DateFin > dateDebut); // Chevauchement de temps
    }


    // GET: Reservations/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null || _context.Reservations == null)
        {
            return NotFound();
        }

        var reservation = await _context.Reservations.FindAsync(id);
        if (reservation == null)
        {
            return NotFound();
        }
        return View(reservation);
    }

  
    // POST: Reservations/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,ResponsableReservation,Site,Salle,DateDebut,DateFin,TypeDeReunion,Description,Equipement")] Reservation reservation)
    {
        if (reservation.DateFin < reservation.DateDebut)
        {
            ModelState.AddModelError("DateFin", "La date de fin ne peut pas être inférieure à la date de début.");
            return View(reservation);
        }
        if (id != reservation.Id)
        {
            return NotFound();
        }

        // Récupérer la réservation existante de la base de données
        var existingReservation = await _context.Reservations.FindAsync(id);
        if (existingReservation == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                // Si l'utilisateur n'est pas Admin, vérifiez les conflits de réservation
                if (!User.IsInRole("Admin"))
                {
                    bool hasConflict = await HasReservationConflictForEdit(reservation.Site, reservation.Salle, reservation.DateDebut, reservation.DateFin, reservation.Id);
                    if (hasConflict)
                    {
                        // Ajouter un message d'erreur pour indiquer le conflit de réservation
                        ModelState.AddModelError("", "Une réservation existe déjà pour cette salle et ce site dans la période donnée.");
                        return View(reservation);
                    }
                }

                // Conserver le UserId de l'ancienne réservation
                reservation.UserId = existingReservation.UserId;

                // Mettre à jour l'état de l'entité
                _context.Entry(existingReservation).CurrentValues.SetValues(reservation);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ReservationExists(reservation.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(reservation);
    }

    // Méthode pour vérifier les conflits de réservation lors de l'édition (en excluant la réservation actuelle)
    private async Task<bool> HasReservationConflictForEdit(string site, string salle, DateTime dateDebut, DateTime dateFin, int reservationId)
    {
        return await _context.Reservations
            .AnyAsync(r => r.Site == site && r.Salle == salle &&
                           r.DateDebut.Date == dateDebut.Date && // Même jour
                           r.DateDebut < dateFin && r.DateFin > dateDebut && // Chevauchement de temps
                           r.Id != reservationId); // Exclure la réservation en cours de modification
    }

    // GET: Reservations/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null || _context.Reservations == null)
        {
            return NotFound();
        }

        var reservation = await _context.Reservations
            .FirstOrDefaultAsync(m => m.Id == id);

        if (reservation == null || (!User.IsInRole("Admin") && reservation.UserId != User.FindFirstValue(ClaimTypes.NameIdentifier)))
        {
            return NotFound();
        }

        return View(reservation);
    }

    // POST: Reservations/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (_context.Reservations == null)
        {
            return Problem("Entity set 'ApplicationDbContext.Reservations' is null.");
        }

        var reservation = await _context.Reservations.FindAsync(id);

        if (reservation == null || (!User.IsInRole("Admin") && reservation.UserId != User.FindFirstValue(ClaimTypes.NameIdentifier)))
        {
            return NotFound();
        }

        _context.Reservations.Remove(reservation);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ReservationExists(int id)
    {
        return (_context.Reservations?.Any(e => e.Id == id)).GetValueOrDefault();
    }
}
