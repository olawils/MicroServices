
namespace UserManagementService.Models.Requests
{
    public class VerificationRequest
    {
        public string UserId { get; set; }
        public string Code { get; set; }
    }
}