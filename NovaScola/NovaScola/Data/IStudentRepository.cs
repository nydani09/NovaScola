using NovaScola.DTOs;
using NovaScola.Entity;

namespace NovaScola.Data
{
	public interface IStudentRepository
	{
		void Create(Student student);
		void Delete(int id);
		public IEnumerable<StudentByClassDTO> getAllStudentByClass(int classId);
		Student? getStudentById(int id);
		void Update(Student student);
	}
}