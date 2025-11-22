namespace NovaScola.Entity
{
    public enum identity
    {
        student,
        parent,
        teacher,
        admin
    }
	public class User
	{
        public int id { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public identity Identity { get; set; }
    }
}
