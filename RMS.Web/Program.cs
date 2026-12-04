using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RMS.Web.Hubs;
using RMS.BLL.Services;
using RMS.Core.Interfaces;
using RMS.DAL.UnitOfWork;
using RMS.DAL;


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
    });

var googleClientId = builder.Configuration["Authentication:Google:ClientId"];
var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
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
builder.Services.AddScoped<IStorageService, MinioStorageService>();

// Fake DI for BLL/DAL (just to make it compile/run without crashing)
builder.Services.AddScoped<IApplicationService, ApplicationService>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<ICompanyMemberService, CompanyMemberService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICandidateService, CandidateService>();
builder.Services.AddScoped<IJobAlertService, JobAlertService>();
builder.Services.AddScoped<ICompanyReviewService, CompanyReviewService>();
builder.Services.AddScoped<IFollowCompanyService, FollowCompanyService>();
builder.Services.AddScoped<ICareerExpectationService, CareerExpectationService>();
builder.Services.AddScoped<JobExpireScheduler>();
builder.Services.AddHostedService<RMS.Web.Services.JobExpireHostedService>();
builder.Services.AddHostedService<RMS.Web.Services.JobAlertHostedService>();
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
