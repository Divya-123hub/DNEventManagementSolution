using DatabaseApiService.Models;
using DatabaseApiService.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DatabaseApiService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : Controller
    {
        private readonly IPaymentRepository _repository;

        public PaymentController(IPaymentRepository repository)
        {
            _repository = repository;
        }
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] Payment payment)
        {
            if (payment == null)
                return BadRequest();

            var result = await _repository.AddAsync(payment);

            if (result <= 0)
                return StatusCode(500, "An error occurred while creating the payment");

            // return 201 Created with the new payment resource
            return CreatedAtAction(nameof(GetPayment), new { id = payment.PaymentId }, payment);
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
