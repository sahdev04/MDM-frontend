namespace MDM.Models
{
    public class Company
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public int AssociatedDevices { get; set; }

        public List<Distributor>? Distributors { get; set; }
    }
}
