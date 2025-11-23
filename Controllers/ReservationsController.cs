using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelApp.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using System.Threading.Tasks;

namespace HotelApp.Controllers
{
    public class ReservationsController : Controller
    {
        private readonly HotelDbContext _context;

        public ReservationsController(HotelDbContext context)
        {
            _context = context;
        }

        // Liste des réservations
        public async Task<IActionResult> Index()
        {
            var reservations = _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.Chambre);
            return View(await reservations.ToListAsync());
        }

        // GET: Create
        public IActionResult Create()
        {
            // Client affiché par ID
            ViewBag.ClientId = new SelectList(
                _context.Clients
                    .Select(c => new { Id = c.Id, Display = c.Id }) // texte = Id
                    .ToList(),
                "Id", "Display"
            );

            // Chambre affichée par numéro + type
            ViewBag.ChambreId = new SelectList(
                _context.Chambres
                    .Where(c => c.Disponible)
                    .Select(c => new { Id = c.Id, Display = c.Numero + " (" + c.Type + ")" })
                    .ToList(),
                "Id", "Display"
            );

            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Reservation reservation)
        {
            if (ModelState.IsValid)
            {
                _context.Add(reservation);

                var chambre = await _context.Chambres.FindAsync(reservation.ChambreId);
                if (chambre != null)
                    chambre.Disponible = false;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Recharger les select si validation échoue
            ViewBag.ClientId = new SelectList(
                _context.Clients
                    .Select(c => new { Id = c.Id, Display = c.Id })
                    .ToList(),
                "Id", "Display",
                reservation.ClientId
            );

            ViewBag.ChambreId = new SelectList(
                _context.Chambres
                    .Where(c => c.Disponible)
                    .Select(c => new { Id = c.Id, Display = c.Numero + " (" + c.Type + ")" })
                    .ToList(),
                "Id", "Display",
                reservation.ChambreId
            );

            return View(reservation);
        }

        // GET: Details
        public async Task<IActionResult> Details(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.Chambre)
                .FirstOrDefaultAsync(r => r.Id == id);
            return reservation == null ? NotFound() : View(reservation);
        }

        // GET: Delete
        public async Task<IActionResult> Delete(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.Chambre)
                .FirstOrDefaultAsync(r => r.Id == id);
            return reservation == null ? NotFound() : View(reservation);
        }

        // POST: DeleteConfirmed
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                var chambre = await _context.Chambres.FindAsync(reservation.ChambreId);
                if (chambre != null)
                    chambre.Disponible = true;

                _context.Reservations.Remove(reservation);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null)
                return NotFound();

            ViewBag.ClientId = new SelectList(
                _context.Clients
                    .Select(c => new { Id = c.Id, Display = c.Id }) // texte = Id
                    .ToList(),
                "Id", "Display",
                reservation.ClientId
            );

            ViewBag.ChambreId = new SelectList(
                _context.Chambres
                    .Select(c => new { Id = c.Id, Display = c.Numero + " (" + c.Type + ")" })
                    .ToList(),
                "Id", "Display",
                reservation.ChambreId
            );

            return View(reservation);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Reservation reservation)
        {
            if (ModelState.IsValid)
            {
                _context.Update(reservation);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.ClientId = new SelectList(
                _context.Clients
                    .Select(c => new { Id = c.Id, Display = c.Id })
                    .ToList(),
                "Id", "Display",
                reservation.ClientId
            );

            ViewBag.ChambreId = new SelectList(
                _context.Chambres
                    .Select(c => new { Id = c.Id, Display = c.Numero + " (" + c.Type + ")" })
                    .ToList(),
                "Id", "Display",
                reservation.ChambreId
            );

            return View(reservation);
        }
    }
}
