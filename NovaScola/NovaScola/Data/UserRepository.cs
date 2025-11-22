using NovaScola.Entity;

namespace NovaScola.Data
{
	public class UserRepository : IUserRepository
	{
		NovaScolaDbContext ctx;

		public UserRepository(NovaScolaDbContext ctx)
		{
			this.ctx = ctx;
		}

		public User? getUserById(int id)
		{
			return this.ctx.Users.FirstOrDefault(x => x.id == id);
		}

		public void Register(User user)
		{
			this.ctx.Users.Add(user);
			ctx.SaveChanges();
		}

		public User? FindByEmail(string email)
		{
			return this.ctx.Users.FirstOrDefault(x => x.email == email);
		}
		public User? FindByEmailAndPassword(string email, string password)
		{
			return this.ctx.Users.FirstOrDefault(u => u.email == email && u.password == password);
		}

	}
}
