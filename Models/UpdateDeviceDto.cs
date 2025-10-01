namespace MDM.Apis.DTOs.DeviceDtos
{
    public class UpdateDeviceDto
    {
        public string Name { get; set; } = string.Empty;
        public string EnrollmentType { get; set; } = "New Device Enrollment";
    }
}
