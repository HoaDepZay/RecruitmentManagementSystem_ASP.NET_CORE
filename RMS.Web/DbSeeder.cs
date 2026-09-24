using System;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using RMS.DAL;
using RMS.Core.Entities;

namespace RMS.Web
{
    public static class DbSeeder
    {
        public static void Seed(IServiceProvider serviceProvider)
        {
            using (var scope = serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                try
                {
                    context.Database.CreateIfNotExists();

                    if (!context.Users.Any())
                    {
                        var userAdmin = new User { UserId = Guid.NewGuid().ToString(), Email = "admin@test.com", PasswordHash = "hash", Role = "Admin", IsActive = true, CreatedAt = DateTime.Now };
                        context.Users.Add(userAdmin);
                        var userEmp = new User { UserId = Guid.NewGuid().ToString(), Email = "employer@techvn.com", PasswordHash = "hash", Role = "Employer", IsActive = true, CreatedAt = DateTime.Now };
                        var userCand = new User { UserId = Guid.NewGuid().ToString(), Email = "candidate@test.com", PasswordHash = "hash", Role = "Candidate", IsActive = true, CreatedAt = DateTime.Now };
                        context.Users.Add(userEmp);
                        context.Users.Add(userCand);
                        
                        var industry = new Industry { IndustryId = Guid.NewGuid().ToString(), Name = "IT - Phần mềm" };
                        context.Industries.Add(industry);
                        
                        var province = new Province { ProvinceId = Guid.NewGuid().ToString(), Name = "Hồ Chí Minh" };
                        context.Provinces.Add(province);

                        var company = new Company { 
                            CompanyId = Guid.NewGuid().ToString(), 
                            UserId = userEmp.UserId, 
                            Name = "TechVN Corporation", 
                            ApprovalStatus = "Approved",
                            Description = "TechVN là công ty công nghệ hàng đầu, chuyên cung cấp các giải pháp phần mềm tối ưu.",
                            CompanySize = "100 - 500 nhân viên",
                            IndustryId = industry.IndustryId,
                            Address = "Quận 1, TP. Hồ Chí Minh",
                            Website = "https://techvn.example.com"
                        };
                        context.Companies.Add(company);

                        var candidate = new CandidateProfile {
                            ProfileId = Guid.NewGuid().ToString(),
                            UserId = userCand.UserId,
                            FullName = "Nguyễn Văn Test",
                            Address = "Quận 7, TP. Hồ Chí Minh",
                            Phone = "0901234567",
                            ContactEmail = "contact@test.com",
                            GithubUrl = "https://github.com/nguyentest",
                            LinkedInUrl = "https://linkedin.com/in/nguyentest",
                            Summary = "Lập trình viên đam mê mã nguồn mở với 3 năm kinh nghiệm.",
                            IndustryId = industry.IndustryId,
                            Skills = "C#, .NET Core, SQL Server, ReactJS",
                            TechStacks = "Backend",
                            Experience = "2 năm Backend Developer tại FSoft",
                            Education = "Đại học Bách Khoa TP.HCM",
                            Languages = "Tiếng Anh (IELTS 6.5)",
                            Projects = "Hệ thống quản lý bán hàng (ASP.NET Core)",
                            JobSearchStatus = "Đang tìm việc"
                        };
                        context.CandidateProfiles.Add(candidate);

                        context.SaveChanges();

                        for (int i = 1; i <= 6; i++)
                        {
                            context.Jobs.Add(new Job
                            {
                                JobId = Guid.NewGuid().ToString(),
                                CompanyId = company.CompanyId,
                                IndustryId = industry.IndustryId,
                                ProvinceId = province.ProvinceId,
                                Title = "Senior Backend Developer " + i,
                                SalaryMin = 1000,
                                SalaryMax = 2000 + (i * 100),
                                WorkType = "Full-time",
                                Status = "Open",
                                Deadline = DateTime.Now.AddDays(30)
                            });
                        }
                        context.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error seeding DB: " + ex.Message);
                }
            }
        }
    }
}

