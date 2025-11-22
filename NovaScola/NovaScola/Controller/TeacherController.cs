using Microsoft.AspNetCore.Mvc;
using NovaScola.Data;
using NovaScola.Entity;

namespace NovaScola.Controller
{
	[ApiController]
	[Route("[controller]")]
	public class TeacherController : ControllerBase
	{
		ITeacherRepository repo;

        public TeacherController(ITeacherRepository repo)
        {
			this.repo = repo;
        }

		[HttpGet("getAllTeachers")]
		public IEnumerable<Teacher> getAllTeachers()
		{
			return this.repo.getAllTeachers();
		}

		[HttpGet]
		public Teacher? getTeacherById(int id)
		{
			return this.repo.getTeacherById(id);
		}

		[HttpPost]
		public void createTeacher([FromBody] Teacher teacher)
		{
			this.repo.Create(teacher);
		}

		[HttpPut]
		public void updateTeacher([FromBody] Teacher teacher)
		{
			this.repo.Update(teacher);
		}
    }
}
