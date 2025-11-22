using Microsoft.AspNetCore.Mvc;
using NovaScola.Data;
using NovaScola.DTOs;
using NovaScola.Entity;
using System.Security.Principal;

namespace NovaScola.Controller
{
	[ApiController]
	[Route("[controller]")]
	public class UserController : ControllerBase
	{
		IUserRepository repo;

		public UserController(IUserRepository repo)
		{
			this.repo = repo;
		}

		[HttpGet("{id}")]
		public User? getUserById(int id)
		{
			return this.repo.getUserById(id);
		}

		[HttpPost("register")]
		public IActionResult Register([FromBody] RegisterDTO registerData)
		{
			if (this.repo.FindByEmail(registerData.email) is not null)
			{
				return BadRequest("Ez az email cím már regisztrálva van");
			}

			/*if (!Enum.TryParse(registerData.Identity, true, out identity identity))
			{
				return BadRequest("Érvénytelen felhasználó típus.");
			}*/

			var user = new User
			{
				name = registerData.name,
				email = registerData.email,
				password = registerData.password,
				Identity = registerData.Identity
			};

			this.repo.Register(user);
			return Ok(user);
		}

		[HttpPost("login")]
		public ActionResult<User?> LogIn([FromBody] LoginDTO loginData)
		{
			var user = this.repo.FindByEmailAndPassword(loginData.Email, loginData.Password);
			if (user == null)
				return Unauthorized();
			else
			{
				return Ok(user);
			}
			
		}
	}
}
