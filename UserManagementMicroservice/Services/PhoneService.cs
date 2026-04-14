using System;

namespace UserManagementService.Services
{
    public interface IPhoneService
    {
        void SendVerificationSms(string phone, string userId);
    }

    public class PhoneService : IPhoneService
    {
        private readonly IRedisService _redis;

        public PhoneService(IRedisService redis)
        {
            _redis = redis;
        }

        public void SendVerificationSms(string phone, string userId)
        {
            string code = GenerateVerificationCode();
            _redis.Set($"phone-code:{userId}", code, TimeSpan.FromMinutes(10));
            Console.WriteLine($"[PHONE] Verification code for {phone}: {code}");
        }

        private string GenerateVerificationCode()
        {
            Random random = new Random();
            return random.Next(1000, 999999).ToString();
        }
    }
}