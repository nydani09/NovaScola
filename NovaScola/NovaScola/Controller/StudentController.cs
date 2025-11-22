using Microsoft.AspNetCore.Mvc;
using NovaScola.Data;
using NovaScola.DTOs;
using NovaScola.Entity;

namespace NovaScola.Controller
{
	[ApiController]
	[Route("[controller]")]
	public class StudentController : ControllerBase
	{
		IStudentRepository repo;

        public StudentController(IStudentRepository repo)
        {
			this.repo = repo;
        }

		[HttpGet("getStudentsByClass")]
		public IEnumerable<StudentByClassDTO> getStudentByClass([FromQuery] int classId)
		{
			return this.repo.getAllStudentByClass(classId);
		}

		[HttpGet]
		public Student? getSudentById(int id)
		{
			return this.repo.getStudentById(id);
		}

		[HttpPost]
		public void createStudent([FromBody] Student student)
		{
			this.repo.Create(student);
		}

		[HttpPut]
		public void updateStudent([FromBody] Student student)
		{
			this.repo.Update(student);
		}

		[HttpDelete]
		public void deleteStudent(int id)
		{
			this.repo.Delete(id);
		}

			
    }
}
