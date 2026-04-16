using UserManagementService.Models;
using UserManagementService.Models.Requests;
using UserManagementService.Services;
using System;
using System.Text.Json;

namespace UserUserManagementService.Services
{
    public interface IProfileServices
    {
        User UpdateProfile(UpdateProfileRequest profileRequest);
    }

    public class ProfileServices :  IProfileServices
    {
        private readonly IRedisService _redis;

        public ProfileServices(
            IRedisService redisService
        )
        {
            _redis = redisService;
        }
        
        public User UpdateProfile(UpdateProfileRequest profileRequest)
        {
            
            if (string.IsNullOrWhiteSpace(profileRequest.FirstName) || string.IsNullOrWhiteSpace(profileRequest.LastName) || string.IsNullOrWhiteSpace(profileRequest.Email) || string.IsNullOrWhiteSpace(profileRequest.ProfilePicture))
            {
                throw new ArgumentException("Field cannot be empty");
            }
            var userId = _redis.Get($"email:{userEmail.ToLower()}") ?? throw new InvalidOperationException("User not found");
            var user = GetUser(userId);
            var userId = _redis.Get($"email:{user.Email.ToLower()}");
           
        }
    }
}