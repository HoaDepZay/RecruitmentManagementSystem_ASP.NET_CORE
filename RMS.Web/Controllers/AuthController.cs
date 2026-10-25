using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RMS.BLL.DTOs;
using RMS.BLL.Services;
using RMS.Core.Interfaces;

namespace RMS.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthService _authService;

        public AuthController(IUnitOfWork unitOfWork, IAuthService authService)
        {
            _unitOfWork = unitOfWork;
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var result = await _authService.LoginAsync(new LoginDto { Email = email, Password = password });
            if (!result.Success)
            {
                ViewBag.Error = result.Message;
                return View();
            }

            return await SignInUserAsync(email, result.RefreshToken);
        }

        [HttpPost]
        public async Task<IActionResult> VerifyLoginOtp(string email, string otpCode)
        {
            var userAgent = Request.Headers["User-Agent"].ToString();
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

            var result = await _authService.VerifyLoginOtpAsync(new VerifyOtpDto { Email = email, OtpCode = otpCode }, userAgent, ipAddress);
            if (!result.Success)
            {
                ViewBag.Error = result.Message;
                ViewBag.Email = email;
                ViewBag.Step = "VerifyOtp";
                return View("Login");
            }

            return await SignInUserAsync(email, result.RefreshToken);
        }

        private async Task<IActionResult> SignInUserAsync(string email, string refreshToken)
        {
            var user = _unitOfWork.Users.GetAll().FirstOrDefault(u => u.Email.ToLower() == email.Trim().ToLower() && !u.IsDeleted);
            string displayName = email.Split('@')[0];

            int? companyId = null;
            string companyRole = null;
            string companyName = null;

            if (user != null)
            {
                if (user.Role == "CANDIDATE" || user.Role == "Candidate")
                {
                    var candidate = _unitOfWork.Candidates.GetAll().FirstOrDefault(c => c.UserId == user.Id);
                    if (candidate != null && !string.IsNullOrEmpty(candidate.FullName))
                        displayName = candidate.FullName;
                }
                else if (user.Role == "EMPLOYER" || user.Role == "Employer")
                {
                    var member = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.UserId == user.Id);
                    if (member != null)
                    {
                        companyId = member.CompanyId;
                        companyRole = member.CompanyRole;
                        var comp = _unitOfWork.Companies.GetById(member.CompanyId);
                        if (comp != null)
                        {
                            companyName = comp.CompanyName;
                            displayName = comp.CompanyName;
                        }
                    }
                }
                else if (user.Role == "ADMIN" || user.Role == "Admin")
                {
                    displayName = "Administrator";
                }
            }

            var role = user?.Role ?? "CANDIDATE";
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, displayName),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role),
                new Claim(ClaimTypes.Role, role.ToLower()),
                new Claim(ClaimTypes.Role, char.ToUpper(role[0]) + role.Substring(1).ToLower())
            };

            if (companyId.HasValue)
            {
                claims.Add(new Claim("CompanyId", companyId.Value.ToString()));
            }
            if (!string.IsNullOrEmpty(companyRole))
            {
                claims.Add(new Claim("CompanyRole", companyRole));
            }
            if (!string.IsNullOrEmpty(companyName))
            {
                claims.Add(new Claim("CompanyName", companyName));
            }

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            if (!string.IsNullOrEmpty(refreshToken))
            {
                Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTime.UtcNow.AddDays(7)
                });
            }

            if (role.Equals("EMPLOYER", StringComparison.OrdinalIgnoreCase)) return Redirect("/Employer/Dashboard");
            if (role.Equals("ADMIN", StringComparison.OrdinalIgnoreCase)) return Redirect("/Admin/Dashboard");
            return Redirect("/Candidate/Dashboard");
        }

        [HttpGet]
        public IActionResult Register(string role = "Candidate")
        {
            ViewBag.Role = role;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string email, string password, string role, string fullName, string companyName, string taxCode)
        {
            var registerDto = new RegisterDto
            {
                Email = email,
                Password = password,
                Role = role,
                FullName = fullName,
                CompanyName = companyName,
                TaxCode = taxCode
            };

            var result = await _authService.RegisterAsync(registerDto);
            if (!result.Success)
            {
                ViewBag.Error = result.Message;
                ViewBag.Role = role;
                return View();
            }

            ViewBag.Success = result.Message;
            ViewBag.Email = email;
            ViewBag.Role = role;
            ViewBag.Step = "VerifyOtp";
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> VerifyRegisterOtp(string email, string otpCode)
        {
            var result = await _authService.VerifyRegisterOtpAsync(new VerifyOtpDto { Email = email, OtpCode = otpCode });
            if (!result.Success)
            {
                ViewBag.Error = result.Message;
                ViewBag.Email = email;
                ViewBag.Step = "VerifyOtp";
                return View("Register");
            }

            ViewBag.Success = result.Message;
            return View("Login");
        }
        
        [HttpGet]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            var result = await _authService.ForgotPasswordAsync(new ForgotPasswordDto { Email = email });
            ViewBag.Success = "Nếu email tồn tại trong hệ thống, mã OTP khôi phục đã được gửi. Vui lòng kiểm tra hộp thư của bạn.";
            ViewBag.Email = email;
            ViewBag.Step = "VerifyOtp";
            return View();
        }

        [HttpPost]
        public IActionResult ResetPassword(string email, string otpCode, string newPassword)
        {
            var result = _authService.ResetPassword(new ResetPasswordDto 
            { 
                Email = email, 
                OtpCode = otpCode, 
                NewPassword = newPassword 
            });

            if (result.Success)
            {
                ViewBag.Success = "Mật khẩu đã được cập nhật thành công. Vui lòng đăng nhập lại.";
                ViewBag.Step = "Success";
            }
            else
            {
                ViewBag.Error = result.Message;
                ViewBag.Email = email;
                ViewBag.Step = "VerifyOtp";
            }
            return View("ForgotPassword");
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Redirect("/");
        }
    }
}
