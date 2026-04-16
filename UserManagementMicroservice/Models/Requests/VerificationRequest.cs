
namespace UserManagementService.Models.Requests
{
    public class VerificationRequest
    {
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string Code { get; set; } = string.Empty;
    }
}