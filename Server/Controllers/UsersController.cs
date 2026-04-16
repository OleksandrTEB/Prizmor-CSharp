using Microsoft.AspNetCore.Mvc;
using Server.Repositories;
using Server.Models;

namespace Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UserRepository _repository;

        public UsersController(UserRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                List<User> users = await _repository.GetAllUsers();

                return Ok(new {users = users });
            } catch (Exception ex)
            {
                return StatusCode(500, $"Błąd bazy danych: {ex.Message}");
            }
        }
    }
}
