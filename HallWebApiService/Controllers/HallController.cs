using HallWebApiService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace HallWebApiService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HallController : ControllerBase
    {
        private readonly string apiBase = "https://localhost:7245/api/Hall"; // Database API URL

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                List<Halls> hallList = new List<Halls>();

                var handler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = (msg, cert, chain, errors) => true
                };

                using (var client = new HttpClient(handler)) // short timeout for test
                {
                    //if (Request.Headers.ContainsKey("Authorization"))
                    //{
                    //    string token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
                    //    if (!string.IsNullOrEmpty(token))
                    //        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    //}

                    var response = await client.GetAsync(apiBase);
                    response.EnsureSuccessStatusCode(); // will throw if status not 2xx

                    var data = await response.Content.ReadAsStringAsync();
                    hallList = JsonConvert.DeserializeObject<List<Halls>>(data) ?? new List<Halls>();
                    return Ok(hallList);
                }
            }
            catch (Exception ex)
            {
                // Log exception
                return StatusCode(500, new { message = "API call failed", error = ex.Message });
            }
        }


        // GET: api/Hall/5
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            Halls hall = null;

            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (msg, cert, chain, errors) => true
            };

            using (var client = new HttpClient(handler) { Timeout = TimeSpan.FromMinutes(2) })
            {
                if (Request.Headers.ContainsKey("Authorization"))
                {
                    string token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
                    if (!string.IsNullOrEmpty(token))
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }

                var response = await client.GetAsync($"{apiBase}/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    hall = JsonConvert.DeserializeObject<Halls>(data);
                    if (hall == null) return NotFound();
                    return Ok(hall);
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return StatusCode((int)response.StatusCode, new { status = response.StatusCode, error });
                }
            }
        }

        // POST: api/Hall
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] Halls hall)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var json = JsonConvert.SerializeObject(hall);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (msg, cert, chain, errors) => true
            };

            using (var client = new HttpClient(handler) { Timeout = TimeSpan.FromMinutes(2) })
            {
                if (Request.Headers.ContainsKey("Authorization"))
                {
                    string token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
                    if (!string.IsNullOrEmpty(token))
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }

                var response = await client.PostAsync(apiBase, content);
                if (response.IsSuccessStatusCode)
                {
                    var responseData = await response.Content.ReadAsStringAsync();
                    var createdHall = JsonConvert.DeserializeObject<Halls>(responseData);
                    return CreatedAtAction(nameof(GetById), new { id = createdHall?.HallId }, createdHall);
                }

                var errorMsg = await response.Content.ReadAsStringAsync();
                return StatusCode((int)response.StatusCode, new { status = response.StatusCode, error = errorMsg });
            }
        }

        // PUT: api/Hall/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] Halls hall)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var json = JsonConvert.SerializeObject(hall);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (msg, cert, chain, errors) => true
            };

            using (var client = new HttpClient(handler) { Timeout = TimeSpan.FromMinutes(2) })
            {
                if (Request.Headers.ContainsKey("Authorization"))
                {
                    string token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
                    if (!string.IsNullOrEmpty(token))
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }

                var response = await client.PutAsync($"{apiBase}/{id}", content);
                if (response.IsSuccessStatusCode) return NoContent();

                var errorMsg = await response.Content.ReadAsStringAsync();
                return StatusCode((int)response.StatusCode, new { status = response.StatusCode, error = errorMsg });
            }
        }
    }
}