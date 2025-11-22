using System.ComponentModel.DataAnnotations;

namespace NovaScola.Entity
{
    public enum gender
    {
        [Display(Name = "Férfi")]
        male=1,

		[Display(Name = "Nő")]
		female = 2
	}
	public class Student
	{
        [Key]
        public int id { get; set; }
        public string Name { get; set; }
        public int attendClass { get; set; }
        public gender Gender { get; set; }
        public string Email { get; set; }
        public string phoneNumber { get; set; }
        public string Address { get; set; }


    }
}
