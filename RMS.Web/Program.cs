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
builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme;
    })
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/Login";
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

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapHub<NotificationHub>("/signalr/hubs");

app.Run();
