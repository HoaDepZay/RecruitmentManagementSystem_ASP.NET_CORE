using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using RMS.BLL.DTOs;
using RMS.BLL.Services;
using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace RMS.Web.Controllers.Api.V1
{
    [Route("api/v1/auth")]
    [ApiController]
    public class AuthApiController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthApiController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto request)
        {
            var result = await _authService.RegisterAsync(request);
            if (!result.Success) return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message, requireOtp = result.RequireOtp, user = result.UserInfo });
        }

        [HttpPost("verify-register-otp")]
        public async Task<IActionResult> VerifyRegisterOtp([FromBody] VerifyOtpDto request)
        {
            var result = await _authService.VerifyRegisterOtpAsync(request);
            if (!result.Success) return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message, user = result.UserInfo });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto request)
        {
            var result = await _authService.LoginAsync(request);
            if (!result.Success) return Unauthorized(new { message = result.Message });
            
            SetRefreshTokenCookie(result.RefreshToken);
            return Ok(new 
            { 
                message = result.Message, 
                accessToken = result.AccessToken, 
                refreshToken = result.RefreshToken, 
                user = result.UserInfo 
            });
        }

        [HttpPost("verify-login-otp")]
        public async Task<IActionResult> VerifyLoginOtp([FromBody] VerifyOtpDto request)
        {
            var userAgent = Request.Headers["User-Agent"].ToString();
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

            var result = await _authService.VerifyLoginOtpAsync(request, userAgent, ipAddress);
            if (!result.Success) return BadRequest(new { message = result.Message });

            SetRefreshTokenCookie(result.RefreshToken);

            return Ok(new { accessToken = result.AccessToken, user = result.UserInfo });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            if (string.IsNullOrEmpty(refreshToken)) return Unauthorized(new { message = "Refresh token missing." });

            var userAgent = Request.Headers["User-Agent"].ToString();
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

            var result = await _authService.RefreshTokenAsync(refreshToken, userAgent, ipAddress);
            if (!result.Success) return Unauthorized(new { message = result.Message });

            SetRefreshTokenCookie(result.RefreshToken);

            return Ok(new { accessToken = result.AccessToken, user = result.UserInfo });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            var result = _authService.Logout(refreshToken);

            Response.Cookies.Append("refreshToken", "", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddDays(-1)
            });

            return Ok(new { message = result.Message });
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto request)
        {
            var result = await _authService.ForgotPasswordAsync(request);
            return Ok(new { message = result.Message });
        }

        [HttpPost("reset-password")]
        public IActionResult ResetPassword([FromBody] ResetPasswordDto request)
        {
            var result = _authService.ResetPassword(request);
            if (!result.Success) return BadRequest(new { message = result.Message });
            return Ok(new { message = result.Message });
        }

        [Microsoft.AspNetCore.Authorization.Authorize]
        [HttpPost("request-change-password-otp")]
        public async Task<IActionResult> RequestChangePasswordOtp()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized(new { message = "Unauthorized" });

            var result = await _authService.RequestChangePasswordOtpAsync(userId);
            if (!result.Success) return Unauthorized(new { message = result.Message });
            return Ok(new { message = result.Message });
        }

        [Microsoft.AspNetCore.Authorization.Authorize]
        [HttpPost("change-password")]
        public IActionResult ChangePassword([FromBody] ChangePasswordDto request)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized(new { message = "Unauthorized" });

            var result = _authService.ChangePassword(userId, request);
            if (!result.Success) return BadRequest(new { message = result.Message });
            return Ok(new { message = result.Message });
        }

        private void SetRefreshTokenCookie(string refreshToken)
        {
            Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddDays(7)
            });
        }
    }
}
