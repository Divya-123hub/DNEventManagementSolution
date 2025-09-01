
using DatabaseApiService.Models;
using DatabaseApiService.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DatabaseApiService.Controllers
{
  //  [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class HallController : Controller
    {
        private readonly IHallRepository _hallRepository;

        public HallController(IHallRepository hallRepository)
        {
            _hallRepository = hallRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllHalls()
        {
            var halls = await _hallRepository.GetAllAsync();
            return Ok(halls ?? new List<Halls>());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetHallById(int id)
        {
            var hall = await _hallRepository.GetByIdAsync(id);
            if (hall == null) return NotFound("Hall not found");
            return Ok(hall);
        }
        [HttpPost]
        public async Task<IActionResult> AddHall([FromBody] Halls hall)
        {
            if (hall == null) return BadRequest("Hall data is required");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var hallId = await _hallRepository.AddAsync(hall);
            var createdHall = await _hallRepository.GetByIdAsync(hallId);
            return CreatedAtAction(nameof(GetHallById), new { id = hallId }, createdHall);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateHall(int id, [FromBody] Halls hall)
        {
            if (hall == null) return BadRequest("Hall data is required");

            hall.HallId = id;
            var updated = await _hallRepository.UpdateAsync(id, hall);
            if (!updated) return NotFound("Hall not found");
            var updatedHall = await _hallRepository.GetByIdAsync(id);
            return Ok(updatedHall);
        }
        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeleteHall(int id)
        //{
        //    var exists = await _hallRepository.GetByIdAsync(id);
        //    if (exists == null) return NotFound("Hall not found");
        //    await _hallRepository.DeleteAsync(id);
        //    return NoContent(); // 204 for successful delete
        //}


    }
}
