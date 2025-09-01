using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PaymentWebApiService.Models;
using System.Text;
using System.Text.Json;

namespace PaymentWebApiService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : Controller
    {
        private readonly string apiBase = "https://localhost:7245/api/Payment"; // API URL

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            //string url = $"{apiBase}/api/Payment";
            List<PaymentDto> paymentList = null;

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
                    paymentList = System.Text.Json.JsonSerializer.Deserialize<List<PaymentDto>>(data, options);
                    return Ok(paymentList);
                }
                return StatusCode((int)response.StatusCode);
            }
        }
        [HttpPost]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> Create([FromBody] PaymentDto payment)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            string url = $"https://localhost:7245/api/Payment/create";
            var data = JsonConvert.SerializeObject(payment);
            var content = new StringContent(data, Encoding.UTF8, "application/json");

            using (var client = new HttpClient())
            {
                string token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
                if (!string.IsNullOrEmpty(token))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }
                var response = await client.PostAsync(url, content);
                if (response.IsSuccessStatusCode)
                {
                    return Created();
                }
                return StatusCode((int)response.StatusCode);
            }
        }
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetById(int id)
        {
            string url = $"{apiBase}/api/Payment/{id}";
            PaymentDto payment = null;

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
                    payment = System.Text.Json.JsonSerializer.Deserialize<PaymentDto>(data, options);
                    if (payment == null)
                    {
                        return NotFound();
                    }
                    return Ok(payment);
                }
                return StatusCode((int)response.StatusCode);
            }
        
    }

    }
}
