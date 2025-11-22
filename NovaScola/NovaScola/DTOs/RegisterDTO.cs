using NovaScola.Entity;

namespace NovaScola.DTOs
{
	public class RegisterDTO
	{
		public string name { get; set; }
		public string email { get; set; }
		public string password { get; set; }
		public identity Identity { get; set; }
	}
}
