using DNEventBookingMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using System.Text.Json;

namespace DNEventBookingMVC.Controllers
{
    public class BookingController : Controller
    {
        private readonly string apiBase = "https://localhost:7069/api/Booking";


        [HttpGet]
        
        public async Task<IActionResult> Index()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("JWToken")))
            {
                return RedirectToAction("Login", "Account");
            }
            List<BookingMVC> bookings = new();

            using (var client = new HttpClient())
            {
                string token = HttpContext.Session.GetString("JWToken");
                if (!string.IsNullOrEmpty(token))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }
                var response = await client.GetAsync(apiBase);
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    bookings = JsonConvert.DeserializeObject<List<BookingMVC>>(data);
                    return View(bookings);
                }

                return RedirectToAction("Error", "Home");
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Booking/Create
        [HttpPost]
        public async Task<IActionResult> Create(BookingMVC booking)
        {
            if (!ModelState.IsValid)
                return View(booking);

            var json = JsonConvert.SerializeObject(booking);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            using (var client = new HttpClient())
            {
                var response = await client.PostAsync(apiBase, content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }

                return RedirectToAction("Error", "Home");
            }
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            BookingMVC booking = null;

            using (var client = new HttpClient())
            {
                var response = await client.GetAsync($"https://localhost:7069/api/Booking/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    booking = JsonConvert.DeserializeObject<BookingMVC>(data);
                    return View(booking);
                }

                return NotFound();
            }
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, BookingMVC booking)
        {
            if (!ModelState.IsValid)
                return View(booking);

            var json = JsonConvert.SerializeObject(booking);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            using (var client = new HttpClient())
            {
                var response = await client.PutAsync($"https://localhost:7069/api/Booking/{id}", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }

                return RedirectToAction("Error", "Home");
            }
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            BookingMVC booking = null;

            using (var client = new HttpClient())
            {
                var response = await client.GetAsync($"https://localhost:7069/api/Booking/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    booking = JsonConvert.DeserializeObject<BookingMVC>(data);
                    return View(booking);
                }

                return NotFound();
            }
        }


    
    }
}
