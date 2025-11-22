using NovaScola.Entity;

namespace NovaScola.Data
{
	public class TeacherRepository : ITeacherRepository
	{
		NovaScolaDbContext ctx;

		public TeacherRepository(NovaScolaDbContext ctx)
		{
			this.ctx = ctx;
		}

		public void Create(Teacher teacher)
		{
			this.ctx.Teachers.Add(teacher);
			ctx.SaveChanges();
		}

		public IEnumerable<Teacher> getAllTeachers()
		{
			return this.ctx.Teachers;
		}

		public Teacher? getTeacherById(int id)
		{
			return this.ctx.Teachers.FirstOrDefault(x => x.id == id);
		}

		public void Update(Teacher teacher)
		{
			Teacher toUpdate = this.getTeacherById(teacher.id);

			toUpdate.Name = teacher.Name;
			toUpdate.Adress = teacher.Adress;
			toUpdate.phoneNumber = teacher.phoneNumber;
			toUpdate.Email = teacher.Email;

			ctx.SaveChanges();
		}

		public void Delete(int id)
		{
			Teacher toDelete = this.getTeacherById(id);
			this.ctx.Remove(toDelete);
			ctx.SaveChanges();

		}
	}
}
