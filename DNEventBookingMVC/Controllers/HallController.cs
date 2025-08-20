using DNEventBookingMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace DNEventBookingMVC.Controllers
{
    public class HallController : Controller
    {
        private readonly string apiBase = "https://localhost:7190/api/Hall";

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("JWToken")))
            {
                return RedirectToAction("Login", "Account");
            }
            List<HallsMVC> halls = new();

            using (var client = new HttpClient())
            {
                string token = HttpContext.Session.GetString("JWToken");
                if (!string.IsNullOrEmpty(token))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);
                }
                var response = await client.GetAsync(apiBase);
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    halls = JsonConvert.DeserializeObject<List<HallsMVC>>(data);
                    return View(halls);
                }

                return RedirectToAction("Error", "Home");
            }
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(HallsMVC hall)
        {
            if (!ModelState.IsValid)
                return View(hall);

            var json = JsonConvert.SerializeObject(hall);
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
            HallsMVC hall = null;

            using (var client = new HttpClient())
            {
                var token = HttpContext.Session.GetString("JWToken");
                if (!string.IsNullOrEmpty(token))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);
                }
                var response = await client.GetAsync($"{apiBase}/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    hall = JsonConvert.DeserializeObject<HallsMVC>(data);
                    return View(hall);
                }

                return NotFound();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, HallsMVC hall)
        {
            if (!ModelState.IsValid)
                return View(hall);

            var json = JsonConvert.SerializeObject(hall);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            using (var client = new HttpClient())
            {
                var token = HttpContext.Session.GetString("JWToken");
                if (!string.IsNullOrEmpty(token))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);
                }
                var response = await client.PutAsync($"{apiBase}/{id}", content);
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
            HallsMVC hall = null;

            using (var client = new HttpClient())
            {
                var response = await client.GetAsync($"{apiBase}/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    hall = JsonConvert.DeserializeObject<HallsMVC>(data);
                    return View(hall);
                }

                return NotFound();
            }
        }

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    var token = HttpContext.Session.GetString("JWToken");
        //    if (string.IsNullOrEmpty(token)) return RedirectToAction("Login", "Account");

        //    using var client = new HttpClient();
        //    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        //    var response = await client.DeleteAsync($"https://localhost:7190/api/Hall{id}");
        //    if (!response.IsSuccessStatusCode)
        //    {
        //        TempData["ErrorMessage"] = $"Delete failed: {response.StatusCode}";
        //        return RedirectToAction("Index");
        //    }

        //    TempData["SuccessMessage"] = "Hall deleted successfully.";
        //    return RedirectToAction("Index");
        //}

    }
}

    

