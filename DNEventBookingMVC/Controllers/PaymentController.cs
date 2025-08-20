using DNEventBookingMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using System.Text.Json;

namespace DNEventBookingMVC.Controllers
{
    public class PaymentController : Controller
    {
        private readonly string apiBase = "https://localhost:7037/api/Payment";

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("JWToken")))
            {
                return RedirectToAction("Login", "Account");
            }
            List<PaymentMVC> payments = new();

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
                    payments = JsonConvert.DeserializeObject<List<PaymentMVC>>(data);
                    return View(payments);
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
        public async Task<IActionResult> Create(PaymentMVC payments)
        {
            if (!ModelState.IsValid)
                return View(payments);

            var json = JsonConvert.SerializeObject(payments);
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
        public async Task<IActionResult> Details(int id)
        {
            PaymentMVC payments = null;

            using (var client = new HttpClient())
            {
                var response = await client.GetAsync($"{apiBase}/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    payments = JsonConvert.DeserializeObject<PaymentMVC>(data);
                    return View(payments);
                }

                return NotFound();
            }
        }
    }
}
