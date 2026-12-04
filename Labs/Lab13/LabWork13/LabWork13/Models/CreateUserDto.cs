namespace LabWork13.Models
{
    public class CreateUserDto
    {
        public string Name { get; set; } = null!;
        public string Login { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
