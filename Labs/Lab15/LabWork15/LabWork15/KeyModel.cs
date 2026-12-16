namespace LabWork15
{
    public class KeyModel
    {
        public Guid KeyId { get; set; }
        public string Key { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public LicenseModel? LicenseModel { get; set; }
    }
}
