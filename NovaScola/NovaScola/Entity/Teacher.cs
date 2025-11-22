using System.ComponentModel.DataAnnotations;

namespace NovaScola.Entity
{
	public class Teacher
	{
		[Key]
		public int id { get; set; }
		public string Name { get; set; }
		public string Email { get; set; }
		public string phoneNumber { get; set; }
		public string Adress { get; set; }
		public string Subject {  get; set; }
    }
}
