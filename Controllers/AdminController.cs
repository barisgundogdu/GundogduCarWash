using GundogduCarWash.Data;
using Microsoft.AspNetCore.Mvc;

namespace GundogduCarWash.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        private bool IsAdminLoggedIn()
        {
            return HttpContext.Session.GetString("IsAdmin") == "true";
        }

        public IActionResult Index(string? searchTerm, string? statusFilter, string? dateFilter)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            var appointments = _context.Appointments
                .OrderByDescending(x => x.CreatedDate)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var lowerSearch = searchTerm.ToLower();

                appointments = appointments.Where(x =>
                    x.FullName.ToLower().Contains(lowerSearch) ||
                    x.Phone.ToLower().Contains(lowerSearch) ||
                    x.VehicleType.ToLower().Contains(lowerSearch) ||
                    x.ServiceType.ToLower().Contains(lowerSearch));
            }

            if (!string.IsNullOrWhiteSpace(statusFilter))
            {
                appointments = appointments.Where(x => x.Status == statusFilter);
            }

            if (!string.IsNullOrWhiteSpace(dateFilter) && DateTime.TryParse(dateFilter, out var selectedDate))
            {
                appointments = appointments.Where(x => x.AppointmentDate.Date == selectedDate.Date);
            }

            ViewBag.SearchTerm = searchTerm;
            ViewBag.StatusFilter = statusFilter;
            ViewBag.DateFilter = dateFilter;
            ViewBag.AdminUsername = HttpContext.Session.GetString("AdminUsername");

            return View(appointments.ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, string status)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            var appointment = _context.Appointments.Find(id);

            if (appointment != null)
            {
                appointment.Status = status;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            var appointment = _context.Appointments.Find(id);

            if (appointment != null)
            {
                _context.Appointments.Remove(appointment);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}