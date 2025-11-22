using NovaScola.Controller;
using NovaScola.DTOs;
using NovaScola.Entity;

namespace NovaScola.Data
{
	public class StudentRepository : IStudentRepository
	{
		NovaScolaDbContext ctx;

		public StudentRepository(NovaScolaDbContext ctx)
		{
			this.ctx = ctx;
		}

		public void Create(Student student)
		{
			this.ctx.Students.Add(student);
			ctx.SaveChanges();
		}

		public IEnumerable<StudentByClassDTO> getAllStudentByClass(int classId)
		{
			var student= this.ctx.Students.Where(x=>x.attendClass==classId).ToList();

			var studentDTOs = student.Select(x => new StudentByClassDTO
			{
				Name = x.Name,
				Address = x.Address,
				PhoneNumber = x.phoneNumber,
				AttendClass = x.attendClass,
				Email = x.Email
			}).ToList();

			return studentDTOs;
		}

		public Student? getStudentById(int id)
		{
			return this.ctx.Students.FirstOrDefault(x => x.id == id);
		}

		public void Update(Student student)
		{
			Student toUpdate = this.getStudentById(student.id);

			toUpdate.Name = student.Name;
			toUpdate.Email = student.Email;
			toUpdate.phoneNumber = student.phoneNumber;
			toUpdate.Address = student.Address;
			toUpdate.Gender = student.Gender;
			toUpdate.attendClass = student.attendClass;

			ctx.SaveChanges();
		}

		public void Delete(int id)
		{
			Student toDelete = this.getStudentById(id);
			this.ctx.Students.Remove(toDelete);

			ctx.SaveChanges();
		}
	}
}
