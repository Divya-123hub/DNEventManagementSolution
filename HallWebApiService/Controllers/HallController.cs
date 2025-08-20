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
        private readonly string apiBase = "https://localhost:7190/api/Hall"; // Database API URL

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            List<Halls> hallList = new List<Halls>();

            using (var client = new HttpClient())
            {
                // Add token if exists
                if (Request.Headers.ContainsKey("Authorization"))
                {
                    string token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
                    if (!string.IsNullOrEmpty(token))
                        client.DefaultRequestHeaders.Authorization =
                            new AuthenticationHeaderValue("Bearer", token);
                }

                var response = await client.GetAsync(apiBase);
                if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
                    return Ok(hallList); // empty list

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    hallList = JsonConvert.DeserializeObject<List<Halls>>(data) ?? new List<Halls>();
                    return Ok(hallList);
                }

                var error = await response.Content.ReadAsStringAsync();
                return StatusCode((int)response.StatusCode, new { status = response.StatusCode, error });
            }
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            using (var client = new HttpClient())
            {
                if (Request.Headers.ContainsKey("Authorization"))
                {
                    string token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
                    if (!string.IsNullOrEmpty(token))
                        client.DefaultRequestHeaders.Authorization =
                            new AuthenticationHeaderValue("Bearer", token);
                }

                var response = await client.GetAsync($"{apiBase}/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    var hall = JsonConvert.DeserializeObject<Halls>(data);
                    if (hall == null) return NotFound();
                    return Ok(hall);
                }

                return StatusCode((int)response.StatusCode);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] Halls hall)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var json = JsonConvert.SerializeObject(hall);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            using (var client = new HttpClient())
            {
                if (Request.Headers.ContainsKey("Authorization"))
                {
                    string token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
                    if (!string.IsNullOrEmpty(token))
                        client.DefaultRequestHeaders.Authorization =
                            new AuthenticationHeaderValue("Bearer", token);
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

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] Halls hall)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var json = JsonConvert.SerializeObject(hall);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            using (var client = new HttpClient())
            {
                if (Request.Headers.ContainsKey("Authorization"))
                {
                    string token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
                    if (!string.IsNullOrEmpty(token))
                        client.DefaultRequestHeaders.Authorization =
                            new AuthenticationHeaderValue("Bearer", token);
                }

                var response = await client.PutAsync($"{apiBase}/{id}", content);
                if (response.IsSuccessStatusCode) return NoContent();

                var errorMsg = await response.Content.ReadAsStringAsync();
                return StatusCode((int)response.StatusCode, new { status = response.StatusCode, error = errorMsg });
            }
        }

        //[HttpDelete("{id}")]
        //[Authorize(Roles = "Admin")]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    using (var client = new HttpClient())
        //    {
        //        if (Request.Headers.ContainsKey("Authorization"))
        //        {
        //            string token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        //            if (!string.IsNullOrEmpty(token))
        //                client.DefaultRequestHeaders.Authorization =
        //                    new AuthenticationHeaderValue("Bearer", token);
        //        }

        //        var response = await client.DeleteAsync($"{apiBase}/{id}");
        //        if (response.IsSuccessStatusCode) return NoContent();

        //        var errorMsg = await response.Content.ReadAsStringAsync();
        //        return StatusCode((int)response.StatusCode, new { status = response.StatusCode, error = errorMsg });
        //    }
        //}
    }
}
