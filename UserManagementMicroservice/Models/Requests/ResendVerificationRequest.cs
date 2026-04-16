

namespace UserManagementService.Models.Requests
{
    public class ResendVerificationRequest
    {
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }
}