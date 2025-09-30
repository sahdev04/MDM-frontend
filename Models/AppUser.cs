namespace MDM.Models
{
    public class AppUser
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string RegistrationNumber { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? AlternatePhoneNumber { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public string? FirstImeiNumber { get; set; }
        public string? SecondImeiNumber { get; set; }
    }
}
