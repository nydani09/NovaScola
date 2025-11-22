using NovaScola.Entity;

namespace NovaScola.Data
{
	public interface ITeacherRepository
	{
		void Create(Teacher teacher);
		void Delete(int id);
		IEnumerable<Teacher> getAllTeachers();
		Teacher? getTeacherById(int id);
		void Update(Teacher teacher);
	}
}