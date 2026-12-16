namespace Task3.Models
{
    public class User
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public int Age { get; set; }
        public string? Name { get; set; }
        public string Login { get; set; } = null!;
        public byte[] PublicKey { get; set; } = null!;
        public Role Role { get; set; } = null!;
    }
}
