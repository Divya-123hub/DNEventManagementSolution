using DatabaseApiService.Models;
using DatabaseApiService.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DatabaseApiService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : Controller
    {
        private readonly PaymentRepository _repository;

        public PaymentController(PaymentRepository repository)
        {
            _repository = repository;
        }
        [HttpPost]
        public async Task<IActionResult> AddPayment([FromBody] Payment payment)
        {
            if (payment == null)
                return BadRequest();

            var result = await _repository.AddAsync(payment);

            if (result > 0)
                return Ok("Payment added successfully");
            else
                return StatusCode(500, "An error occurred while adding the payment");
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Payment>>> GetAllPayments()
        {
            var payments = await _repository.GetAllAsync();
            return Ok(payments);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Payment>> GetPayment(int id)
        {
            var payment = await _repository.GetByIdAsync(id);
            if (payment == null)
                return NotFound();
            return Ok(payment);
        }
    }
}
