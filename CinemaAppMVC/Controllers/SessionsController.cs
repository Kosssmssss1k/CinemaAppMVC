using CinemaAppMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CinemaAppMVC.Controllers
{
    [Authorize]
    public class SessionsController : Controller
    {
        private readonly CinemaContext _context;

        public SessionsController(CinemaContext context)
        {
            _context = context;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(
            string sortOrder,
            string currentFilter,
            string searchString,
            int? pageNumber)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["DateSortParm"] = String.IsNullOrEmpty(sortOrder) ? "date_desc" : "";
            ViewData["PriceSortParm"] = sortOrder == "Price" ? "price_desc" : "Price";
            ViewData["MovieSortParm"] = sortOrder == "Movie" ? "movie_desc" : "Movie";

            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            ViewData["CurrentFilter"] = searchString;

            var sessions = _context.Sessions.Include(s => s.Movie).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                sessions = sessions.Where(s => s.Movie.Title.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "date_desc":
                    sessions = sessions.OrderByDescending(s => s.StartTime);
                    break;
                case "Price":
                    sessions = sessions.OrderBy(s => s.TicketPrice);
                    break;
                case "price_desc":
                    sessions = sessions.OrderByDescending(s => s.TicketPrice);
                    break;
                case "Movie":
                    sessions = sessions.OrderBy(s => s.Movie.Title);
                    break;
                case "movie_desc":
                    sessions = sessions.OrderByDescending(s => s.Movie.Title);
                    break;
                default:
                    sessions = sessions.OrderBy(s => s.StartTime);
                    break;
            }

            int pageSize = 3;
            return View(await PaginatedList<Session>.CreateAsync(sessions.AsNoTracking(), pageNumber ?? 1, pageSize));
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["MovieId"] = new SelectList(_context.Movies, "Id", "Title");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,StartTime,TicketPrice,RoomNumber,MovieId")] Session session)
        {
            ModelState.Remove("Movie");

            if (ModelState.IsValid)
            {
                _context.Add(session);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["MovieId"] = new SelectList(_context.Movies, "Id", "Title", session.MovieId);
            return View(session);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var session = await _context.Sessions.FindAsync(id);
            if (session == null) return NotFound();

            ViewData["MovieId"] = new SelectList(_context.Movies, "Id", "Title", session.MovieId);
            return View(session);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StartTime,TicketPrice,RoomNumber,MovieId")] Session session)
        {
            if (id != session.Id) return NotFound();

            _context.Update(session);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var session = await _context.Sessions
                .Include(s => s.Movie)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (session == null) return NotFound();

            return View(session);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var session = await _context.Sessions.FindAsync(id);
            if (session != null)
            {
                _context.Sessions.Remove(session);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}