namespace LabWork13.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Login {  get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
    }
}
