namespace LabWork15
{
    public class LicenseModel
    {
        public Guid LicenseId { get; set; }
        public Guid KeyId { get; set; }
        public string Product { get; set; } = "LabWork15";
        public string HardwareId { get; set; } = null!;
        public string Edition { get; set; } = "Professional";
        public DateTime IssuedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public KeyModel? KeyModel { get; set; }
    }
}
