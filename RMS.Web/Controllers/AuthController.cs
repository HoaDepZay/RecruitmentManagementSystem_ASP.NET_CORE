using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using RMS.Core.Interfaces;
using RMS.Core.Entities;

namespace RMS.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = _unitOfWork.Users.GetAll().FirstOrDefault(u => u.Email == email && u.PasswordHash == password);
            
            if (user == null)
            {
                ViewBag.Error = "Email hoặc mật khẩu không đúng!";
                return View();
            }

            if (user.IsActive == false)
            {
                ViewBag.Error = "Tài khoản của bạn đang chờ Admin phê duyệt. Vui lòng quay lại sau!";
                return View();
            }

            string name = "User";
            if (user.Role == "Candidate")
            {
                var profile = _unitOfWork.CandidateProfiles.GetAll().FirstOrDefault(p => p.UserId == user.UserId);
                if (profile != null) name = profile.FullName;
            }
            else if (user.Role == "Employer")
            {
                var company = _unitOfWork.Companies.GetAll().FirstOrDefault(c => c.UserId == user.UserId);
                if (company != null) name = company.Name;
            }
            else if (user.Role == "Admin")
            {
                name = "Administrator";
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, name),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            if (user.Role == "Employer") return Redirect("/Employer/Dashboard");
            if (user.Role == "Admin") return Redirect("/Admin/Dashboard");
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
            // Check if email exists
            if (_unitOfWork.Users.GetAll().Any(u => u.Email == email))
            {
                ViewBag.Error = "Email này đã được sử dụng!";
                ViewBag.Role = role;
                return View();
            }

            var user = new User
            {
                UserId = Guid.NewGuid().ToString(),
                Email = email,
                PasswordHash = password, // Need hashing in real app
                Role = role,
                IsActive = (role == "Candidate"), // Employer is inactive by default
                CreatedAt = DateTime.Now
            };
            _unitOfWork.Users.Add(user);

            string displayName = email.Split('@')[0];

            if (role == "Candidate")
            {
                var profile = new CandidateProfile
                {
                    ProfileId = Guid.NewGuid().ToString(),
                    UserId = user.UserId,
                    FullName = fullName ?? displayName
                };
                _unitOfWork.CandidateProfiles.Add(profile);
                displayName = profile.FullName;
            }
            else if (role == "Employer")
            {
                var company = new Company
                {
                    CompanyId = Guid.NewGuid().ToString(),
                    UserId = user.UserId,
                    Name = companyName ?? "Company Name",
                    TaxCode = taxCode,
                    ApprovalStatus = "Pending" // Admin must approve
                };
                _unitOfWork.Companies.Add(company);
                displayName = company.Name;
            }

            _unitOfWork.Complete();

            if (role == "Employer")
            {
                // Cannot login because IsActive is false
                ViewBag.Success = "Đăng ký thành công! Vui lòng chờ Admin hệ thống duyệt tài khoản của bạn để có thể đăng nhập.";
                return View("Login");
            }
            else
            {
                // Auto Login after register for Candidate
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, displayName),
                    new Claim(ClaimTypes.Email, email),
                    new Claim(ClaimTypes.Role, role)
                };
                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));
                return Redirect("/Candidate/Dashboard");
            }
        }
        
        [HttpGet]
        public IActionResult ForgotPassword() => View();

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Redirect("/");
        }
    }
}
