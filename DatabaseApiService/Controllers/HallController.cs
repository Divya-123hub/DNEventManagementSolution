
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
            var hallId = await _hallRepository.AddAsync(hall);
            var createdHall = await _hallRepository.GetByIdAsync(hallId);
            return CreatedAtAction(nameof(GetHallById), new { id = hallId }, createdHall);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateHall(int id, [FromBody] Halls hall)
        {
            var updated = await _hallRepository.UpdateAsync(id, hall);
            if (!updated) return NotFound("Hall not found");
            return NoContent(); // 204 for successful update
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
