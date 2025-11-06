using Microsoft.AspNetCore.Mvc;
using MVCBooking.Models;

namespace MVCBooking.Controllers
{
    public class BookingController : Controller
    {
        private static List<HotelBooking> bookings = new List<HotelBooking>();

        public IActionResult Index()
        {
            return View(bookings);
        }

        public IActionResult Create()
        {
            HotelBooking newBooking = new HotelBooking();
            return View(newBooking);
        }

        public IActionResult CreateBooking(HotelBooking booking)
        {
            
            booking.Id = bookings.Count > 0 ? bookings.Max(b => b.Id) + 1 : 1;
            bookings.Add(booking);
            return RedirectToAction("Index");
        }
    }
}
