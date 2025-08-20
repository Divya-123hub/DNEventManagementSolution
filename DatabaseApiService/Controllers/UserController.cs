using DatabaseApiService.Models;
using DatabaseApiService.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DatabaseApiService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : Controller
    {
        private readonly IUserRepository _userRepository;
        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        [HttpPost]
        public async Task<IActionResult> AddUser([FromBody] User user)
        {
            if (user == null)
                return BadRequest();
            
            var result = await _userRepository.AddAsync(user);

            if (result > 0)
                return Created();
            else
                return StatusCode(500, "An error occurred while adding the user");
        }
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userRepository.GetAllAsync();
            return Ok(users);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] User updatedUser)
        {
            var result = await _userRepository.UpdateAsync(id, updatedUser);
            if (!result)
                return NotFound("User not found to update");

            return Ok("User updated successfully");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            await _userRepository.DeleteAsync(id);
            return Ok("User deleted successfully");
        }
    }   
}
