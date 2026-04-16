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
        User Login(LoginRequest request); 
        User GetUser(string userId);
        User UpdateProfile(string userId, UpdateProfileRequest request);
        bool ResendVerificationEmail(string email);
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


            if (!string.IsNullOrWhiteSpace(request.Phone))
            {
                _redis.Set($"phone:{request.Phone}", user.Id);
            }
            
            _emailService.SendVerificationEmail(user.Email, user.Id);


            if (!string.IsNullOrWhiteSpace(request.Phone))
            {
                _phoneService.SendVerificationSms(request.Phone, user.Id);
            }

            return user;
        }
        
        public User Login(LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                throw new ArgumentException("Email and Password required");
            }

            var userId = _redis.Get($"email:{request.Email.ToLower()}");
            if (userId == null)
            {
            throw new InvalidOperationException("User not found");
            }
            var user = GetUser(userId);
            if (user == null)
            {
            throw new InvalidOperationException("User not found");
            }

            // Compare passwords
            if (user.PasswordHash != HashPassword(request.Password))
            {
                throw new InvalidOperationException("Invalid password");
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

        public bool VerifyEmail(string userEmail, string code)
        {

            if (string.IsNullOrWhiteSpace(userEmail))
            {
                throw new ArgumentException("Email required");
            }
            var userId = _redis.Get($"email:{userEmail.ToLower()}") ?? throw new InvalidOperationException("User not found");
            var storedCode = _redis.Get($"email-code:{userId}");

            Console.WriteLine($"[DEBUG] Stored Code: '{storedCode}'");
             Console.WriteLine($"[DEBUG] Submitted Code: '{code}'");
            Console.WriteLine($"[DEBUG] Match: {storedCode == code}");
            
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

        public bool VerifyPhone(string phone, string code)
        {

            if (string.IsNullOrWhiteSpace(phone))
            {
                throw new ArgumentException("Phone required");
            }
            var userId = _redis.Get($"phone:{phone}") ?? throw new InvalidOperationException("User not found");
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

        public bool ResendVerificationEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Email required");
            }
            var userId = _redis.Get($"email:{email.ToLower()}") ?? throw new InvalidOperationException("User not found");
            var user = GetUser(userId);
            if(user.EmailVerified == true)
            {
                return false;
            }
            string code = GenerateVerificationCode();

            // Store code in Redis (expires in 10 minutes)
            _redis.Set($"code:{userId}", code, TimeSpan.FromMinutes(10));
             Console.WriteLine($"[EMAIL] Resend Verification code for {email}: {code}");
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

        private string GenerateVerificationCode()
        {
            // Generate random 6-digit code
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }
    }
}