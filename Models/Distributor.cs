namespace MDM.Models
{
    public class Distributor
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public List<string> AssociatedDevices { get; set; } = new();

        public List<User>? Users { get; set; }

        public int CompanyId { get; set; }

    }
}
