using UserManagementService.Models;
using UserManagementService.Models.Requests;
using UserManagementService.Services;
using System;
using System.Text.Json;

namespace UserManagementService.Services
{
    public interface IUserService
    {
        User Register(RegistrationRequest request);
        User GetUser(string userId);
        User UpdateProfile(string userId, UpdateProfileRequest request);
        bool VerifyEmail(string userId, string code);
        bool VerifyPhone(string userId, string code);
    }
    
    public class UserService : IUserService
    {
        private readonly IRedisService _redis;
        private readonly IEmailService _emailService;
        private readonly IPhoneService _phoneService;

        public UserService(
            IRedisService redisService,
            IEmailService emailService,
            IPhoneService phoneService)
        {
            _redis = redisService;
            _emailService = emailService;
            _phoneService = phoneService;
        }

        public User Register(RegistrationRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                throw new ArgumentException("Email and Password required");
            }
            if (UserExists(request.Email) || UserExists(request.Phone))
            {
                throw new InvalidOperationException("User already exist");
            }

            var user = new User
            {
                Id = Guid.NewGuid().ToString(),
                Email = request.Email.ToLower(),
                Phone = request.Phone,
                FirstName = request.FirstName,
                LastName = request.LastName,
                PasswordHash = HashPassword(request.Password),
                EmailVerified = false,
                PhoneVerified = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            string userData = JsonSerializer.Serialize(user);
            _redis.Set($"user:{user.Id}", userData);
            _redis.Set($"email:{request.Email.ToLower()}", user.Id);

            _emailService.SendVerificationEmail(user.Email, user.Id);

            if (!string.IsNullOrWhiteSpace(request.Phone))
            {
                _phoneService.SendVerificationSms(request.Phone, user.Id);
            }

            return user;
        }

        public User GetUser(string userId)
        {
            var userJson = _redis.Get($"user:{userId}");
            if (userJson == null)
            {
                return null;
            }
            return JsonSerializer.Deserialize<User>(userJson);
        }
   
        public User UpdateProfile(string userId, UpdateProfileRequest request)
        {
            var user = GetUser(userId);
            if (user == null)
            {
                throw new InvalidOperationException("User not found");
            }

            user.FirstName = request.FirstName ?? user.FirstName;
            user.LastName = request.LastName ?? user.LastName;
            user.ProfileUrl = request.ProfilePicture ?? user.ProfileUrl;
            user.UpdatedAt = DateTime.UtcNow;

            string userJson = JsonSerializer.Serialize(user);
            _redis.Set($"user:{user.Id}", userJson);

            return user;
        }

        public bool VerifyEmail(string userId, string code)
        {
            var storedCode = _redis.Get($"email-code:{userId}");
            
            if (storedCode == null || storedCode != code)
            {
                return false;
            }

            var user = GetUser(userId);
            if (user == null)
            {
                return false;
            }

            user.EmailVerified = true;
            user.UpdatedAt = DateTime.UtcNow;

            string userJson = JsonSerializer.Serialize(user);
            _redis.Set($"user:{user.Id}", userJson);

            _redis.Delete($"email-code:{userId}");

            return true;
        }

        public bool VerifyPhone(string userId, string code)
        {
            var storedCode = _redis.Get($"phone-code:{userId}");
            
            if (storedCode == null || storedCode != code)
            {
                return false;
            }

            var user = GetUser(userId);
            if (user == null)
            {
                return false;
            }

            user.PhoneVerified = true;
            user.UpdatedAt = DateTime.UtcNow;

            string userJson = JsonSerializer.Serialize(user);
            _redis.Set($"user:{user.Id}", userJson);

            _redis.Delete($"phone-code:{userId}");

            return true;
        }

        private bool UserExists(string value)
        {
            var userId = _redis.Get($"email:{value.ToLower()}");
            return userId != null;
        }

        private string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var hash = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hash);
            }
        }
    }
}