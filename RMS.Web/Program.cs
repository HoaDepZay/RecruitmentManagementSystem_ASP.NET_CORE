using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RMS.Web.Hubs;
using RMS.BLL.Services;
using RMS.Core.Interfaces;
using RMS.DAL.UnitOfWork;
using RMS.DAL;


// Load .env file if present (for MinIO Evidence credentials etc.)
var envCandidates = new[]
{
    System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), ".env"),
    System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "..", ".env")
};
foreach (var envPath in envCandidates)
{
    if (System.IO.File.Exists(envPath))
    {
        foreach (var rawLine in System.IO.File.ReadAllLines(envPath))
        {
            var line = rawLine.Trim();
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#")) continue;
            var idx = line.IndexOf('=');
            if (idx > 0)
            {
                var key = line.Substring(0, idx).Trim();
                var val = line.Substring(idx + 1).Trim();
                if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(key)))
                {
                    Environment.SetEnvironmentVariable(key, val);
                }
            }
        }
        break;
    }
}

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var authBuilder = builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme;
    })
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/AccessDenied";
        options.Events.OnValidatePrincipal = RMS.Web.Security.EmployerMembershipCookieValidator.ValidateAsync;
        options.Events.OnRedirectToAccessDenied = context =>
        {
            bool isAdmin = context.HttpContext.User.IsInRole("ADMIN") || context.HttpContext.User.IsInRole("Admin");
            bool isAjax = string.Equals(context.Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase)
                          || context.Request.Headers["Accept"].ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase)
                          || context.Request.Path.StartsWithSegments("/api");

            if (isAjax)
            {
                context.Response.StatusCode = Microsoft.AspNetCore.Http.StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json; charset=utf-8";
                var msg = isAdmin
                    ? "Bạn đang đăng nhập với tài khoản Quản trị viên (Admin). Admin không thể thực hiện thao tác của Nhà tuyển dụng hoặc Ứng viên."
                    : "Bạn không có quyền thực hiện thao tác này.";
                var payload = System.Text.Json.JsonSerializer.Serialize(new { success = false, message = msg });
                return context.Response.WriteAsync(payload);
            }

            context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };
    })
    .AddCookie("ExternalCookie", options =>
    {
        options.ExpireTimeSpan = TimeSpan.FromMinutes(5);
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"] ?? "super_secret_key_12345678901234567890")),
            ClockSkew = TimeSpan.Zero
        };
        options.Events.OnTokenValidated = context =>
        {
            var principal = context.Principal;
            if (principal?.IsInRole("EMPLOYER") != true)
                return Task.CompletedTask;

            var userIdValue = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var unitOfWork = context.HttpContext.RequestServices.GetService<IUnitOfWork>();
            if (!int.TryParse(userIdValue, out var userId) || unitOfWork == null)
            {
                context.Fail("Employer membership is no longer active.");
                return Task.CompletedTask;
            }

            var user = unitOfWork.Users.GetById(userId);
            var membership = unitOfWork.CompanyMembers.GetAll().FirstOrDefault(member => member.UserId == userId);
            var company = membership == null ? null : unitOfWork.Companies.GetById(membership.CompanyId);
            var tokenCompanyId = principal.FindFirst("CompanyId")?.Value;
            if (user == null || user.IsDeleted || !string.Equals(user.Status, "ACTIVE", StringComparison.OrdinalIgnoreCase) ||
                membership == null || company == null || company.IsDeleted ||
                !string.Equals(company.Status, "APPROVED", StringComparison.OrdinalIgnoreCase) ||
                (tokenCompanyId != null && tokenCompanyId != membership.CompanyId.ToString()))
                context.Fail("Employer membership is no longer active.");

            return Task.CompletedTask;
        };
    });

var googleSettings = builder.Configuration.GetSection("Authentication:Google");
var googleClientId = googleSettings["ClientId"];
var googleClientSecret = googleSettings["ClientSecret"];
if (!string.IsNullOrWhiteSpace(googleClientId) && !string.IsNullOrWhiteSpace(googleClientSecret))
{
    authBuilder.AddGoogle(options =>
    {
        options.SignInScheme = "ExternalCookie";
        options.ClientId = googleClientId;
        options.ClientSecret = googleClientSecret;
        options.CallbackPath = "/signin-google";
        options.Scope.Add("profile");
        options.Scope.Add("email");
        options.ClaimActions.MapJsonKey("picture", "picture");
        options.CorrelationCookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Lax;
        options.CorrelationCookie.SecurePolicy = Microsoft.AspNetCore.Http.CookieSecurePolicy.SameAsRequest;
        options.Events.OnRemoteFailure = context =>
        {
            Console.WriteLine($"[Google OAuth OnRemoteFailure] {context.Failure}");
            context.HandleResponse();
            var detail = context.Failure?.Message ?? "Không xác định";
            var errorMsg = Uri.EscapeDataString($"Đăng nhập Google thất bại: {detail}");
            context.Response.Redirect($"/Auth/Login?remoteError={errorMsg}");
            return Task.CompletedTask;
        };
    });
}
builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();

builder.Services.Configure<RMS.BLL.DTOs.MinioSettings>(builder.Configuration.GetSection("Minio"));
builder.Services.Configure<EvidenceMinioSettings>(builder.Configuration.GetSection("EvidenceMinio"));
builder.Services.AddScoped<IStorageService, MinioStorageService>();
builder.Services.AddScoped<IEvidenceStorageService, EvidenceMinioStorageService>();
builder.Services.AddScoped<ITrustSafetyService, TrustSafetyService>();

// Fake DI for BLL/DAL (just to make it compile/run without crashing)
builder.Services.AddScoped<IApplicationService, ApplicationService>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<ICompanyMemberService, CompanyMemberService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICandidateService, CandidateService>();
builder.Services.AddScoped<IJobAlertService, JobAlertService>();
builder.Services.AddScoped<IAdminAnalyticsService, AdminAnalyticsService>();
builder.Services.AddScoped<ICurationService, CurationService>();
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IPermissionService, PermissionService>();
builder.Services.AddScoped<IStaffService, StaffService>();
builder.Services.AddHttpClient<ITaxCodeLookupService, VietQrTaxCodeService>();
builder.Services.AddScoped<ICompanyReviewService, CompanyReviewService>();
builder.Services.AddScoped<IFollowCompanyService, FollowCompanyService>();
builder.Services.AddScoped<ICareerExpectationService, CareerExpectationService>();
builder.Services.AddScoped<JobExpireScheduler>();
builder.Services.AddHostedService<RMS.Web.Services.JobExpireHostedService>();
builder.Services.AddHostedService<RMS.Web.Services.JobAlertHostedService>();
builder.Services.AddHostedService<RMS.Web.Services.SubscriptionMaintenanceHostedService>();
builder.Services.AddScoped<IRealtimeNotifier, SignalRRealtimeNotifier>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<AppDbContext>(provider => new AppDbContext(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Seed Database
RMS.Web.DbSeeder.Seed(app.Services);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseStatusCodePagesWithReExecute("/Home/StatusCodeError", "?statusCode={0}");

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapAreaControllerRoute(
    name: "employer-candidate-applications",
    areaName: "Employer",
    pattern: "Employer/Candidates",
    defaults: new { controller = "Application", action = "Index" });

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapHub<NotificationHub>("/signalr/hubs");

app.Run();
