using BookingWebApiService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using System.Text.Json;

namespace BookingWebApiService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : Controller
    {

        private readonly string apiBase = "https://localhost:7245/api/Booking";

        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetAll()
        {
            //string url = $"{apiBase}/api/Booking";
            List<BookingDto> bookings = null;

            using (var client = new HttpClient())
            {
                // Forward the JWT token from the incoming request
                string token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
                if (!string.IsNullOrEmpty(token))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }
                var response = await client.GetAsync(apiBase);
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    bookings = System.Text.Json.JsonSerializer.Deserialize<List<BookingDto>>(data, options);
                    return Ok(bookings);
                }
                return StatusCode((int)response.StatusCode);
            }
        }
        [HttpPost]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> Create([FromBody] BookingDto booking)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            string url = $"https://localhost:7245/api/Booking/add";
            var data = JsonConvert.SerializeObject(booking);
            var content = new StringContent(data, Encoding.UTF8, "application/json");

            using (var client = new HttpClient())
            {
                string token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
                if (!string.IsNullOrEmpty(token))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                } 

                var response = await client.PostAsync(apiBase, content);
                if (response.IsSuccessStatusCode)
                {
                    return Created();
                }
                return StatusCode((int)response.StatusCode);
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> Update(int id, [FromBody] BookingDto booking)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            string url = $"https://localhost:7245/api/Booking/{id}"; 
            var jsonData = JsonConvert.SerializeObject(booking);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            using (var client = new HttpClient())
            {
                string token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
                if (!string.IsNullOrEmpty(token))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var response = await client.PutAsync(url, content);
                if (response.IsSuccessStatusCode)
                {
                    return NoContent();
                }
                return StatusCode((int)response.StatusCode);
            }
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetById(int id)
        {
            string url = $"https://localhost:7245/api/Booking/{id}"; 
            BookingDto booking = null;

            using (var client = new HttpClient())
            {
                string token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
                if (!string.IsNullOrEmpty(token))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    booking = System.Text.Json.JsonSerializer.Deserialize<BookingDto>(data, options);
                    if (booking == null)
                    {
                        return NotFound();
                    }
                    return Ok(booking);
                }
                return StatusCode((int)response.StatusCode);
            }
        }

      
    }
}
