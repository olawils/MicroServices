using Microsoft.AspNetCore.Mvc;
using UserManagementService.Models;
using UserManagementService.Models.Requests;
using UserManagementService.Models.Responses;
using UserManagementService.Services;
using System;

 namespace UserManagementService.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        // POST /api/auth/register
        // Register new user
        [HttpPost("register")]
        public ActionResult<ApiResponse<User>> Register([FromBody] RegistrationRequest request)
        {
            try
            {
                var user = _userService.Register(request);

                return Ok(ApiResponse<User>.SuccessResponse(
                    user,
                    "User registered successfully. Check email/SMS for verification codes."
                ));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponse<User>.ErrorResponse(
                    $"{ex.Message}"
                ));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<User>.ErrorResponse(
                     $"{ex.Message}"
                ));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<User>.ErrorResponse(
                  ex.Message

                ));
            }
        }

        // POST /api/auth/login
        [HttpPost("login")]
       public ActionResult<ApiResponse<User>> Login([FromBody] LoginRequest request)
        {
            try
            {
                var user = _userService.Login(request);
                return Ok(ApiResponse<User>.SuccessResponse(
                   user,
                   "User Logged in successfully"
               ));
            }
            catch (ArgumentException ex)
            {

                return BadRequest(ApiResponse<User>.ErrorResponse(
                    $"{ex.Message}"
                ));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<User>.ErrorResponse(
                     $"{ex.Message}"
                ));
            }
             catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<User>.ErrorResponse(
                  ex.Message

                ));
            }
        }

        // POST /api/auth/verify-email
        // Verify email with code
        [HttpPost("verify-email")]
        public ActionResult<ApiResponse<object>> VerifyEmail([FromBody] VerificationRequest request)
        {
            try
            {
                bool success = _userService.VerifyEmail(request.Email, request.Code);

                if (!success)
                {
                    Console.WriteLine($"[EMAIL] Verification code for {request.Email}: {request.Code}");
                    return BadRequest(ApiResponse<object>.ErrorResponse(
                       "Invalid or expired code"
                      
                    ));
                }

                return Ok(ApiResponse<object>.SuccessResponse(
                    null,
                    "Email verified successfully"
                ));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse(
                     ex.Message
                  
                ));
            }
        }

        // POST /api/auth/verify-phone
        // Verify phone with code
        [HttpPost("verify-phone")]
        public ActionResult<ApiResponse<object>> VerifyPhone([FromBody] VerificationRequest request)
        {
            try
            {
                bool success = _userService.VerifyPhone(request.Phone, request.Code);

                if (!success)
                {
                    return BadRequest(ApiResponse<object>.ErrorResponse(
                        "Phone verification failed"

                    ));
                }

                return Ok(ApiResponse<object>.SuccessResponse(
                    null,
                    "Phone verified successfully"
                ));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse(
                    ex.Message

                ));
            }
        }

        // POST /api/auth/rsend-email
        // Verify phone with code
        [HttpPost("resend-email")]
         public ActionResult<ApiResponse<object>> ResendVeridficationEmail([FromBody] ResendVerificationRequest request)
        {
            try
            {
                bool success = _userService.ResendVerificationEmail(request.Email);

                if (!success)
                {
                    return BadRequest(ApiResponse<object>.ErrorResponse(
                        "Unable to send request"

                    ));
                }

                return Ok(ApiResponse<object>.SuccessResponse(
                    null,
                    "Code send sucessfully"
                ));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse(
                    ex.Message

                ));
            }
        }
    } 
}