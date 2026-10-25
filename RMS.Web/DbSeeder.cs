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
                    // 1. Seed Master Data: Categories
                    if (!context.Categories.Any())
                    {
                        context.Categories.Add(new Category { Name = "IT - Phần mềm", Description = "Lập trình, kiểm thử, quản trị hệ thống, dữ liệu" });
                        context.Categories.Add(new Category { Name = "Marketing - Truyền thông", Description = "Digital Marketing, SEO, Content, Brand" });
                        context.Categories.Add(new Category { Name = "Kế toán - Tài chính", Description = "Kế toán thuế, kiểm toán, phân tích tài chính" });
                        context.Categories.Add(new Category { Name = "Nhân sự - Tuyển dụng", Description = "Headhunt, HR General, C&B" });
                        context.Categories.Add(new Category { Name = "Kinh doanh - Bán hàng", Description = "Sales B2B, B2C, Phát triển thị trường" });
                        context.SaveChanges();
                    }

                    // 2. Seed Master Data: Locations
                    if (!context.Locations.Any())
                    {
                        context.Locations.Add(new Location { Name = "TP. Hồ Chí Minh", Code = "HCM" });
                        context.Locations.Add(new Location { Name = "Hà Nội", Code = "HN" });
                        context.Locations.Add(new Location { Name = "Đà Nẵng", Code = "DN" });
                        context.Locations.Add(new Location { Name = "Toàn quốc (Remote)", Code = "REMOTE" });
                        context.SaveChanges();
                    }

                    // 3. Seed Master Data: Levels
                    if (!context.Levels.Any())
                    {
                        context.Levels.Add(new Level { Name = "Intern", Description = "Thực tập sinh" });
                        context.Levels.Add(new Level { Name = "Fresher", Description = "Mới tốt nghiệp" });
                        context.Levels.Add(new Level { Name = "Junior", Description = "1 - 2 năm kinh nghiệm" });
                        context.Levels.Add(new Level { Name = "Middle", Description = "2 - 4 năm kinh nghiệm" });
                        context.Levels.Add(new Level { Name = "Senior", Description = "4+ năm kinh nghiệm" });
                        context.Levels.Add(new Level { Name = "Lead / Manager", Description = "Quản lý / Trưởng nhóm" });
                        context.SaveChanges();
                    }

                    // 4. Seed Users and Domains
                    if (!context.Users.Any())
                    {
                        var defaultPasswordHash = BCrypt.Net.BCrypt.HashPassword("123456");

                        var userAdmin = new User
                        {
                            Email = "admin@test.com",
                            PasswordHash = defaultPasswordHash,
                            Role = "ADMIN",
                            IsEmailVerified = true,
                            Status = "ACTIVE",
                            IsDeleted = false,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        };
                        context.Users.Add(userAdmin);

                        var userEmp = new User
                        {
                            Email = "employer@techvn.com",
                            PasswordHash = defaultPasswordHash,
                            Role = "EMPLOYER",
                            IsEmailVerified = true,
                            Status = "ACTIVE",
                            IsDeleted = false,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        };
                        context.Users.Add(userEmp);

                        var userCand = new User
                        {
                            Email = "candidate@test.com",
                            PasswordHash = defaultPasswordHash,
                            Role = "CANDIDATE",
                            IsEmailVerified = true,
                            Status = "ACTIVE",
                            IsDeleted = false,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        };
                        context.Users.Add(userCand);
                        context.SaveChanges();

                        // Seed Company
                        var company = new Company
                        {
                            CompanyName = "TechVN Corporation",
                            TaxCode = "0102030405",
                            Address = "Số 123 Đường Lê Lợi, Quận 1, TP. Hồ Chí Minh",
                            Website = "https://techvn.example.com",
                            LogoUrl = "https://images.unsplash.com/photo-1618005182384-a83a8bd57fbe?w=200",
                            BusinessLicenseUrl = "/uploads/licenses/techvn_license.pdf",
                            Status = "APPROVED",
                            IsDeleted = false,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        };
                        context.Companies.Add(company);
                        context.SaveChanges();

                        // Link Employer to Company
                        context.CompanyMembers.Add(new CompanyMember
                        {
                            CompanyId = company.Id,
                            UserId = userEmp.Id,
                            CompanyRole = "ADMIN",
                            JoinedAt = DateTime.Now
                        });

                        // Seed Candidate Profile
                        var candidate = new Candidate
                        {
                            UserId = userCand.Id,
                            FullName = "Nguyễn Văn Test",
                            Phone = "0901234567",
                            JobSearchStatus = true,
                            IsDeleted = false,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        };
                        context.Candidates.Add(candidate);
                        context.SaveChanges();

                        // Candidate CV
                        context.CandidateCvs.Add(new CandidateCv
                        {
                            CandidateId = candidate.Id,
                            CvName = "CV_NguyenVanTest_Backend.pdf",
                            FileUrl = "/uploads/cvs/sample.pdf",
                            IsDefault = true,
                            IsDeleted = false,
                            CreatedAt = DateTime.Now
                        });

                        // Candidate Skills
                        context.CandidateSkills.Add(new CandidateSkill { CandidateId = candidate.Id, SkillName = "C#" });
                        context.CandidateSkills.Add(new CandidateSkill { CandidateId = candidate.Id, SkillName = "ASP.NET Core" });
                        context.CandidateSkills.Add(new CandidateSkill { CandidateId = candidate.Id, SkillName = "SQL Server" });

                        // Candidate Experiences
                        context.CandidateExperiences.Add(new CandidateExperience
                        {
                            CandidateId = candidate.Id,
                            CompanyName = "FPT Software",
                            Position = "Junior .NET Developer",
                            StartDate = DateTime.Now.AddYears(-2),
                            EndDate = DateTime.Now.AddMonths(-6),
                            Description = "Xây dựng các module microservice xử lý dữ liệu lớn bằng ASP.NET Core và SQL Server."
                        });

                        context.SaveChanges();

                        // Seed Jobs
                        var levelMid = context.Levels.FirstOrDefault(l => l.Name == "Middle");
                        var catIt = context.Categories.FirstOrDefault(c => c.Name.Contains("IT"));
                        var locHcm = context.Locations.FirstOrDefault(l => l.Code == "HCM");

                        var jobTitles = new[]
                        {
                            "Senior Backend .NET Developer",
                            "Fullstack C# / ReactJS Engineer",
                            "DevOps & Cloud Engineer (Azure/AWS)",
                            "Frontend Developer (Vue.js / Tailwind)",
                            "Product Manager (B2B SaaS)",
                            "QA / QC Automation Engineer"
                        };

                        for (int i = 0; i < jobTitles.Length; i++)
                        {
                            var job = new Job
                            {
                                CompanyId = company.Id,
                                LevelId = levelMid?.Id,
                                Title = jobTitles[i],
                                SalaryMin = 15000000 + (i * 3000000),
                                SalaryMax = 30000000 + (i * 5000000),
                                IsSalaryAgreement = false,
                                JobDescription = "Tham gia phát triển các sản phẩm công nghệ trọng điểm của công ty. Thiết kế kiến trúc giải pháp và tối ưu hóa hiệu năng hệ thống.",
                                Benefits = "Lương thưởng tháng 13, chế độ bảo hiểm sức khỏe cao cấp, du lịch hàng năm, môi trường làm việc năng động và cơ hội thăng tiến rõ ràng.",
                                Quantity = 2,
                                JobType = "FULL_TIME",
                                Deadline = DateTime.Now.AddDays(30 + i * 5),
                                Status = "PUBLISHED",
                                IsDeleted = false,
                                CreatedAt = DateTime.Now,
                                UpdatedAt = DateTime.Now
                            };
                            context.Jobs.Add(job);
                            context.SaveChanges();

                            if (catIt != null)
                            {
                                context.JobCategories.Add(new JobCategory { JobId = job.Id, CategoryId = catIt.Id });
                            }
                            if (locHcm != null)
                            {
                                context.JobLocations.Add(new JobLocation { JobId = job.Id, LocationId = locHcm.Id });
                            }
                        }
                        context.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error seeding DB: " + ex.ToString());
                }
            }
        }
    }
}
