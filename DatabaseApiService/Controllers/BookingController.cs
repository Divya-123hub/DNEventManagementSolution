using DatabaseApiService.Models;
using DatabaseApiService.Repositories;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DatabaseApiService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController: Controller
    {
        private readonly IBookingRepository _repository;

        public BookingController(IBookingRepository repository)
        {
            _repository = repository;
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddBooking([FromBody] Booking booking)
        {
            if (booking == null)
                return BadRequest();

            var result = await _repository.AddAsync(booking);

            if (result > 0)
                return Ok("Booking added successfully");
            else
                return StatusCode(500, "An error occurred while adding the booking");
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBookings()
        {
            var bookings = await _repository.GetAllAsync();
            return Ok(bookings);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var booking = await _repository.GetByIdAsync(id);
            if (booking == null)
                return NotFound();
            return Ok(booking);
        }
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] Booking booking)
        {
            if (booking == null) return BadRequest();
            var created = await _repository.AddAsync(booking);
            return CreatedAtAction(nameof(GetById), new { id = booking.BookingId }, booking);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Booking booking)
        {
            if (booking == null || booking.BookingId != id)
                return BadRequest();

            var success = await _repository.UpdateAsync(id, booking);
            if (!success)
                return NotFound();

            return NoContent();
        }




    }
}
