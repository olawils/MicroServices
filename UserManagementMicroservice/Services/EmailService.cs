using System;

namespace UserManagementService.Services
{
    public interface IEmailService
    {
        void SendVerificationEmail(string email, string userID);
        void SendWelcomeEmail(string email, string firstName);
    }
    
    public class EmailService : IEmailService
    {
        private readonly IRedisService _redis;

        public EmailService(IRedisService redis)
        {
            _redis = redis;
        }

        public void SendVerificationEmail(string email, string userId)
        {
            // Generate 6-digit verification code
            string code = GenerateVerificationCode();

            // Store code in Redis (expires in 10 minutes)
            _redis.Set($"email-code:{userId}", code, TimeSpan.FromMinutes(10));

          
            Console.WriteLine($"[EMAIL SERVICE] Verification code for {email}: {code}");
        }

        public void SendWelcomeEmail(string email, string firstName)
        {
            Console.WriteLine($"[EMAIL] Welcome email sent to {email}");
        }

        private string GenerateVerificationCode()
        {
            // Generate random 6-digit code
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }
    }
}