using GundogduCarWash.Data;
using GundogduCarWash.Models;
using Microsoft.AspNetCore.Mvc;

namespace GundogduCarWash.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly AppDbContext _context;

        public AppointmentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Appointment appointment)
        {
            if (!ModelState.IsValid)
            {
                return View(appointment);
            }

            var sameSlotExists = _context.Appointments.Any(x =>
                x.AppointmentDate.Date == appointment.AppointmentDate.Date &&
                x.AppointmentTime == appointment.AppointmentTime &&
                x.Status != "İptal");

            if (sameSlotExists)
            {
                ModelState.AddModelError("", "Seçtiğiniz tarih ve saatte dolu bir randevu bulunmaktadır. Lütfen farklı bir saat seçin.");
                return View(appointment);
            }

            appointment.Status = "Bekliyor";
            appointment.CreatedDate = DateTime.Now;

            _context.Appointments.Add(appointment);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Randevunuz başarıyla oluşturuldu.";
            return RedirectToAction("Create");
        }
    }
}