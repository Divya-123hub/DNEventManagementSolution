using DNEventBookingMVC.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Runtime.Intrinsics.Arm;
using System.Text;

namespace DNEventBookingMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly string authApiUrl = "https://localhost:7060/api/Auth/Login";


        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(UserMVC user)
        {
            if (!ModelState.IsValid)
                return View(user);

            var json = JsonConvert.SerializeObject(user);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            using (var client = new HttpClient())
            {
                // Inside Register POST action, after receiving the response
                var response = await client.PostAsync($"https://localhost:7060/api/Auth/Register", content);
                if (response.IsSuccessStatusCode)
                {
                    // Only deserialize if the response content is valid JSON
                    var data = await response.Content.ReadAsStringAsync();
                    if (data.TrimStart().StartsWith("{"))
                    {
                        var authResponse = JsonConvert.DeserializeObject<AuthResponse>(data);
                        // You can use authResponse if needed
                    }
                    return RedirectToAction("Login");
                }
            }

            ModelState.AddModelError(string.Empty, "Registration failed. Please try again.");
            return View(user);
        }
        

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var jsonData = JsonConvert.SerializeObject(model);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            using (var client = new HttpClient())
            {
                var response = await client.PostAsync(authApiUrl, content);
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var tokenData = JsonConvert.DeserializeObject<AuthResponse>(responseContent);

                    // Save JWT in session or cookie
                    HttpContext.Session.SetString("JWToken", tokenData.Token);
                    HttpContext.Session.SetString("Username", model.Email);

                    // Redirect to home or dashboard
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return View(model);
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }

}
 

