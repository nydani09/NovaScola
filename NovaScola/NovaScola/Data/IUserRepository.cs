using NovaScola.Entity;

namespace NovaScola.Data
{
	public interface IUserRepository
	{
		User? getUserById(int id);
		void Register(User user);
		User? FindByEmail(string email);
		User? FindByEmailAndPassword(string email, string password);
	}
}