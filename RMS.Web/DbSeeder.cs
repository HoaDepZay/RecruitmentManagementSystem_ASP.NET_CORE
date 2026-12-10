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

                    EnsureCurationAndSubscriptionSchemaAndSeed(context);
                    EnsureSubCategorySchemaAndSeed(context);
                    EnsureRichTestDataSeed(context);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error seeding DB: " + ex.ToString());
                }
            }
        }

        private static void EnsureCurationAndSubscriptionSchemaAndSeed(AppDbContext context)
        {
            var ddl = @"
IF OBJECT_ID('dbo.PlacementSections', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PlacementSections (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Code NVARCHAR(50) NOT NULL UNIQUE,
        Name NVARCHAR(150) NOT NULL,
        TargetType NVARCHAR(20) NOT NULL,
        MaxSlots INT NOT NULL DEFAULT 12,
        IsActive BIT NOT NULL DEFAULT 1
    );
END;

IF OBJECT_ID('dbo.JobPlacements', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.JobPlacements (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        JobId INT NOT NULL,
        SectionId INT NOT NULL,
        Priority INT NOT NULL DEFAULT 100,
        BadgeText NVARCHAR(30) NULL,
        BadgeColor NVARCHAR(20) NULL,
        Source NVARCHAR(30) NOT NULL DEFAULT 'ADMIN_MANUAL',
        StartAt DATETIME NOT NULL DEFAULT GETDATE(),
        EndAt DATETIME NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedByUserId INT NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_JobPlacements_Jobs FOREIGN KEY (JobId) REFERENCES dbo.Jobs(Id),
        CONSTRAINT FK_JobPlacements_Sections FOREIGN KEY (SectionId) REFERENCES dbo.PlacementSections(Id)
    );
    CREATE INDEX IX_JobPlacements_Active ON dbo.JobPlacements(SectionId, IsActive, StartAt, EndAt, Priority DESC);
END;

IF OBJECT_ID('dbo.CompanyPlacements', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CompanyPlacements (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CompanyId INT NOT NULL,
        SectionId INT NOT NULL,
        Priority INT NOT NULL DEFAULT 100,
        BadgeText NVARCHAR(30) NULL,
        Source NVARCHAR(30) NOT NULL DEFAULT 'ADMIN_MANUAL',
        StartAt DATETIME NOT NULL DEFAULT GETDATE(),
        EndAt DATETIME NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedByUserId INT NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_CompanyPlacements_Companies FOREIGN KEY (CompanyId) REFERENCES dbo.Companies(Id),
        CONSTRAINT FK_CompanyPlacements_Sections FOREIGN KEY (SectionId) REFERENCES dbo.PlacementSections(Id)
    );
    CREATE INDEX IX_CompanyPlacements_Active ON dbo.CompanyPlacements(SectionId, IsActive, StartAt, EndAt, Priority DESC);
END;

IF OBJECT_ID('dbo.SubscriptionPlans', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SubscriptionPlans (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Code NVARCHAR(30) NOT NULL UNIQUE,
        Name NVARCHAR(100) NOT NULL,
        Description NVARCHAR(500) NULL,
        PriceMonthly DECIMAL(18,2) NOT NULL DEFAULT 0,
        DurationDays INT NOT NULL DEFAULT 30,
        MaxActiveJobs INT NOT NULL DEFAULT 5,
        BoostCreditsPerCycle INT NOT NULL DEFAULT 0,
        BoostDurationDays INT NOT NULL DEFAULT 7,
        FeaturedCompanySlot BIT NOT NULL DEFAULT 0,
        BadgeLabel NVARCHAR(30) NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        DisplayOrder INT NOT NULL DEFAULT 1
    );
END;

IF OBJECT_ID('dbo.CompanySubscriptions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CompanySubscriptions (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CompanyId INT NOT NULL,
        PlanId INT NOT NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'ACTIVE',
        StartDate DATETIME NOT NULL DEFAULT GETDATE(),
        EndDate DATETIME NOT NULL,
        RemainingBoosts INT NOT NULL DEFAULT 0,
        AutoRenew BIT NOT NULL DEFAULT 0,
        ApprovedByAdminId INT NULL,
        Note NVARCHAR(500) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_CompanySubscriptions_Companies FOREIGN KEY (CompanyId) REFERENCES dbo.Companies(Id),
        CONSTRAINT FK_CompanySubscriptions_Plans FOREIGN KEY (PlanId) REFERENCES dbo.SubscriptionPlans(Id)
    );
    CREATE INDEX IX_CompanySubscriptions_Company_Status ON dbo.CompanySubscriptions(CompanyId, Status, EndDate);
END;

IF OBJECT_ID('dbo.SubscriptionTransactions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SubscriptionTransactions (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CompanyId INT NOT NULL,
        PlanId INT NOT NULL,
        SubscriptionId INT NULL,
        Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
        PaymentMethod NVARCHAR(30) NOT NULL DEFAULT 'BANK_TRANSFER',
        TransactionCode NVARCHAR(100) NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'PENDING',
        ProofImageUrl NVARCHAR(500) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        PaidAt DATETIME NULL,
        CONSTRAINT FK_SubscriptionTransactions_Companies FOREIGN KEY (CompanyId) REFERENCES dbo.Companies(Id),
        CONSTRAINT FK_SubscriptionTransactions_Plans FOREIGN KEY (PlanId) REFERENCES dbo.SubscriptionPlans(Id)
    );
END;

IF OBJECT_ID('dbo.JobBoostLogs', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.JobBoostLogs (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CompanyId INT NOT NULL,
        JobId INT NOT NULL,
        SubscriptionId INT NOT NULL,
        PlacementId INT NOT NULL,
        UsedByUserId INT NOT NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        ExpiresAt DATETIME NOT NULL
    );
END;
";
            context.Database.ExecuteSqlCommand(ddl);

            if (!context.PlacementSections.Any())
            {
                context.PlacementSections.Add(new PlacementSection { Code = "HOME_BEST_JOBS", Name = "Trang chủ - Việc làm tốt nhất", TargetType = "JOB", MaxSlots = 18, IsActive = true });
                context.PlacementSections.Add(new PlacementSection { Code = "HOME_ATTRACTIVE_JOBS", Name = "Trang chủ - Việc làm hấp dẫn", TargetType = "JOB", MaxSlots = 12, IsActive = true });
                context.PlacementSections.Add(new PlacementSection { Code = "SEARCH_JOB_TOP", Name = "Danh sách Việc làm - Ghim Top đầu", TargetType = "JOB", MaxSlots = 0, IsActive = true });
                context.PlacementSections.Add(new PlacementSection { Code = "HOME_TOP_BRANDS", Name = "Trang chủ - Thương hiệu lớn", TargetType = "COMPANY", MaxSlots = 12, IsActive = true });
                context.PlacementSections.Add(new PlacementSection { Code = "COMPANY_FEATURED", Name = "Danh sách Công ty - NTD nổi bật", TargetType = "COMPANY", MaxSlots = 0, IsActive = true });
                context.SaveChanges();
            }

            if (!context.SubscriptionPlans.Any())
            {
                context.SubscriptionPlans.Add(new SubscriptionPlan
                {
                    Code = "FREE",
                    Name = "Gói Cơ bản (Free)",
                    Description = "Phù hợp doanh nghiệp mới đăng ký, đăng tin tiêu chuẩn.",
                    PriceMonthly = 0,
                    DurationDays = 30,
                    MaxActiveJobs = 5,
                    BoostCreditsPerCycle = 0,
                    BoostDurationDays = 3,
                    FeaturedCompanySlot = false,
                    BadgeLabel = null,
                    IsActive = true,
                    DisplayOrder = 1
                });
                context.SubscriptionPlans.Add(new SubscriptionPlan
                {
                    Code = "PRO",
                    Name = "Gói Chuyên nghiệp (Pro)",
                    Description = "Tăng tốc tuyển dụng với 5 lượt Đẩy Top/tháng và xuất hiện tại Thương hiệu lớn.",
                    PriceMonthly = 1490000,
                    DurationDays = 30,
                    MaxActiveJobs = 20,
                    BoostCreditsPerCycle = 5,
                    BoostDurationDays = 7,
                    FeaturedCompanySlot = true,
                    BadgeLabel = "PRO EMPLOYER",
                    IsActive = true,
                    DisplayOrder = 2
                });
                context.SubscriptionPlans.Add(new SubscriptionPlan
                {
                    Code = "ENTERPRISE",
                    Name = "Gói Doanh nghiệp (Enterprise)",
                    Description = "Tối đa 100 tin tuyển dụng, 20 lượt Đẩy Top ưu tiên 14 ngày & huy hiệu Đối tác VIP.",
                    PriceMonthly = 3990000,
                    DurationDays = 30,
                    MaxActiveJobs = 100,
                    BoostCreditsPerCycle = 20,
                    BoostDurationDays = 14,
                    FeaturedCompanySlot = true,
                    BadgeLabel = "TOP PARTNER",
                    IsActive = true,
                    DisplayOrder = 3
                });
                context.SaveChanges();
            }
        }

        private static void EnsureSubCategorySchemaAndSeed(AppDbContext context)
        {
            var ddl = @"
IF OBJECT_ID('dbo.SubCategories', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SubCategories (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CategoryId INT NOT NULL,
        Name NVARCHAR(120) NOT NULL,
        Description NVARCHAR(500) NULL,
        CONSTRAINT FK_SubCategories_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(Id)
    );
    CREATE INDEX IX_SubCategories_CategoryId ON dbo.SubCategories(CategoryId);
END;

IF OBJECT_ID('dbo.Job_SubCategories', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Job_SubCategories (
        JobId INT NOT NULL,
        SubCategoryId INT NOT NULL,
        CONSTRAINT PK_Job_SubCategories PRIMARY KEY (JobId, SubCategoryId),
        CONSTRAINT FK_JobSubCategories_Jobs FOREIGN KEY (JobId) REFERENCES dbo.Jobs(Id),
        CONSTRAINT FK_JobSubCategories_SubCategories FOREIGN KEY (SubCategoryId) REFERENCES dbo.SubCategories(Id)
    );
END;

IF COL_LENGTH('dbo.Candidate_JobAlerts', 'SubCategoryId') IS NULL
BEGIN
    ALTER TABLE dbo.Candidate_JobAlerts ADD SubCategoryId INT NULL;
    ALTER TABLE dbo.Candidate_JobAlerts ADD CONSTRAINT FK_CandidateJobAlerts_SubCategories FOREIGN KEY (SubCategoryId) REFERENCES dbo.SubCategories(Id);
END;

IF COL_LENGTH('dbo.Candidate_CareerExpectations', 'DesiredSubCategoryId') IS NULL
BEGIN
    ALTER TABLE dbo.Candidate_CareerExpectations ADD DesiredSubCategoryId INT NULL;
    ALTER TABLE dbo.Candidate_CareerExpectations ADD CONSTRAINT FK_CandidateCareerExpectations_SubCategories FOREIGN KEY (DesiredSubCategoryId) REFERENCES dbo.SubCategories(Id);
END;
";
            context.Database.ExecuteSqlCommand(ddl);

            // Seed 12 nhóm ngành & sub-categories bao quát thị trường tuyển dụng (nếu chưa có)
            var catalog = new System.Collections.Generic.Dictionary<string, (string Desc, string[] Subs)>
            {
                ["IT - Phần mềm"] = ("Lập trình, kiểm thử, quản trị hệ thống, dữ liệu", new[] {
                    "Backend Developer", "Frontend Developer", "Fullstack Developer", "Mobile App (iOS / Android / Flutter)",
                    "AI / Machine Learning / Data Science", "Data Engineer / BI", "DevOps / Cloud / SRE",
                    "QA / QC / Tester", "An toàn thông tin (Cybersecurity)", "Business Analyst (BA) / Product Owner", "Quản trị hệ thống / IT Helpdesk"
                }),
                ["Marketing - Truyền thông"] = ("Digital Marketing, SEO, Content, Brand", new[] {
                    "Digital Marketing (Ads)", "SEO / SEM", "Content Marketing / Copywriter", "Social Media / Community",
                    "Brand Marketing", "PR / Truyền thông", "Trade Marketing", "Tổ chức sự kiện (Event)"
                }),
                ["Kế toán - Tài chính"] = ("Kế toán thuế, kiểm toán, phân tích tài chính, ngân hàng", new[] {
                    "Kế toán tổng hợp", "Kế toán thuế", "Kế toán thanh toán / Công nợ",
                    "Kiểm toán (Audit)", "Phân tích tài chính (FP&A)", "Tín dụng / Quan hệ khách hàng Ngân hàng"
                }),
                ["Nhân sự - Tuyển dụng"] = ("Headhunt, HR General, C&B, Hành chính - Pháp lý", new[] {
                    "Tuyển dụng (TA / Headhunt)", "C&B (Lương thưởng & Phúc lợi)", "HRBP / HR Generalist",
                    "Đào tạo & Phát triển (L&D)", "Hành chính văn phòng / Trợ lý", "Pháp chế doanh nghiệp (Legal)"
                }),
                ["Kinh doanh - Bán hàng"] = ("Sales B2B, B2C, Phát triển thị trường", new[] {
                    "Sales B2B / Doanh nghiệp", "Sales B2C / Bán lẻ", "Telesales / Tư vấn viên",
                    "Phát triển thị trường (BD)", "Key Account Manager", "Kinh doanh Bất động sản"
                }),
                ["Thiết kế - Sáng tạo"] = ("Đồ họa, UI/UX, Video, Kiến trúc & Nội thất", new[] {
                    "Thiết kế đồ họa (Graphic Design)", "UI/UX Designer", "Video Editor / Motion Graphics",
                    "3D Artist / Game Art", "Kiến trúc / Thiết kế nội thất"
                }),
                ["Logistics - Chuỗi cung ứng"] = ("Xuất nhập khẩu, kho vận, mua hàng, vận tải", new[] {
                    "Xuất nhập khẩu (Import/Export)", "Mua hàng (Purchasing)", "Quản lý kho vận (Warehouse)",
                    "Điều phối vận tải", "Hoạch định chuỗi cung ứng (Supply Chain)"
                }),
                ["Kỹ thuật - Sản xuất"] = ("Cơ khí, điện tử, tự động hóa, vận hành nhà máy", new[] {
                    "Cơ khí - Chế tạo máy", "Điện - Điện tử - Tự động hóa", "Bảo trì công nghiệp",
                    "QA/QC Sản xuất", "Kỹ sư quy trình / Vận hành", "An toàn lao động (HSE)"
                }),
                ["Xây dựng - Bất động sản"] = ("Xây dựng dân dụng, dự toán, cơ điện lạnh MEP", new[] {
                    "Kỹ sư xây dựng dân dụng", "Giám sát thi công", "Kỹ sư QS / Dự toán",
                    "Cơ điện lạnh (MEP)", "Quản lý dự án xây dựng"
                }),
                ["Giáo dục - Đào tạo"] = ("Giảng dạy ngoại ngữ, chuyên ngành, học vụ, biên phiên dịch", new[] {
                    "Giáo viên / Giảng viên ngoại ngữ", "Giảng viên chuyên ngành / Mentor", "Tư vấn tuyển sinh / Giáo vụ", "Biên - Phiên dịch"
                }),
                ["Dịch vụ khách hàng - F&B / Du lịch"] = ("CSKH, nhà hàng, khách sạn, lữ hành", new[] {
                    "Chăm sóc khách hàng (CSKH)", "Lễ tân / Điều hành tour", "Quản lý F&B / Khách sạn", "Pha chế / Bếp / Phục vụ"
                }),
                ["Y tế - Dược phẩm"] = ("Thiết bị y tế, dược sĩ, bác sĩ, điều dưỡng", new[] {
                    "Trình dược viên / Thiết bị y tế", "Dược sĩ", "Bác sĩ / Điều dưỡng", "Kiểm nghiệm & Nghiên cứu dược"
                })
            };

            var existingCats = context.Categories.ToList();
            foreach (var kv in catalog)
            {
                var cat = existingCats.FirstOrDefault(c => string.Equals(c.Name, kv.Key, StringComparison.OrdinalIgnoreCase));
                if (cat == null)
                {
                    cat = new Category { Name = kv.Key, Description = kv.Value.Desc };
                    context.Categories.Add(cat);
                    context.SaveChanges();
                    existingCats.Add(cat);
                }

                var existingSubs = context.SubCategories.Where(s => s.CategoryId == cat.Id).ToList();
                foreach (var subName in kv.Value.Subs)
                {
                    if (!existingSubs.Any(s => string.Equals(s.Name, subName, StringComparison.OrdinalIgnoreCase)))
                    {
                        context.SubCategories.Add(new SubCategory
                        {
                            CategoryId = cat.Id,
                            Name = subName
                        });
                    }
                }
                context.SaveChanges();
            }
        }

        private static void EnsureRichTestDataSeed(AppDbContext context)
        {
            // Sentinel check: chỉ seed 1 lần duy nhất
            if (context.Users.Any(u => u.Email == "seed.cand01@nexustalent.local"))
            {
                return;
            }

            var today = DateTime.Today;
            var allCategories = context.Categories.ToList();
            var allSubCategories = context.SubCategories.ToList();
            var allLocations = context.Locations.ToList();
            var allLevels = context.Levels.ToList();
            var approvedCompanies = context.Companies.Where(c => !c.IsDeleted && c.Status == "APPROVED").ToList();
            if (!approvedCompanies.Any())
            {
                approvedCompanies = context.Companies.Where(c => !c.IsDeleted).ToList();
            }
            if (!approvedCompanies.Any() || !allCategories.Any() || !allSubCategories.Any() || !allLocations.Any())
            {
                return;
            }

            // 1. Gắn Sub-categories cho các Job hiện hữu chưa có SubCategory
            var existingJobs = context.Jobs.Where(j => !j.IsDeleted).ToList();
            var existingJobCats = context.JobCategories.ToList();
            var existingJobSubJobIds = context.JobSubCategories.Select(js => js.JobId).ToHashSet();
            foreach (var job in existingJobs)
            {
                if (existingJobSubJobIds.Contains(job.Id)) continue;
                var catIds = existingJobCats.Where(jc => jc.JobId == job.Id).Select(jc => jc.CategoryId).ToList();
                var matchingSubs = allSubCategories.Where(s => catIds.Contains(s.CategoryId)).Take(2).ToList();
                if (!matchingSubs.Any())
                {
                    matchingSubs = allSubCategories.Take(1).ToList();
                }
                foreach (var sub in matchingSubs)
                {
                    context.JobSubCategories.Add(new JobSubCategory { JobId = job.Id, SubCategoryId = sub.Id });
                }
            }
            context.SaveChanges();

            // 2. Seed 28 Ứng viên mới phân bổ đều trong 30 ngày gần nhất + CareerExpectation (kèm SubCategory) + Skills + CV
            string[] vnFirstNames = { "Nguyễn", "Trần", "Lê", "Phạm", "Hoàng", "Huỳnh", "Phan", "Vũ", "Đặng", "Bùi" };
            string[] vnMiddleNames = { "Minh", "Quốc", "Gia", "Thanh", "Ngọc", "Thảo", "Anh", "Đức", "Hoài", "Bảo" };
            string[] vnLastNames = { "Tuấn", "Linh", "Huy", "Trang", "Khang", "Nhi", "Nam", "Vy", "Dũng", "Phương", "Long", "Hà", "Đạt", "Mai" };
            string[] skillPool = { "C# / .NET", "Java Spring Boot", "ReactJS", "TypeScript", "SQL Server", "Python", "Docker", "Digital Marketing", "SEO", "Excel / PowerBI", "Kế toán thuế", "B2B Sales", "UI/UX Figma", "Logistics", "Tiếng Anh IELTS 7.0" };
            string[] jobTypes = { "FULL_TIME", "FULL_TIME", "FULL_TIME", "REMOTE", "PART_TIME" };

            var seededCandidates = new System.Collections.Generic.List<(Candidate Cand, CandidateCv Cv)>();
            var defaultPassHash = BCrypt.Net.BCrypt.HashPassword("Candidate@123");

            for (int i = 1; i <= 28; i++)
            {
                int dayOffset = (i * 30) / 28; // trải đều từ hôm nay đến 30 ngày trước
                var createdTime = today.AddDays(-dayOffset).AddHours(8 + (i % 12)).AddMinutes((i * 7) % 60);
                var email = $"seed.cand{i:00}@nexustalent.local";

                string fullName = $"{vnFirstNames[i % vnFirstNames.Length]} {vnMiddleNames[(i * 3) % vnMiddleNames.Length]} {vnLastNames[(i * 5) % vnLastNames.Length]}";
                var targetSub = allSubCategories[(i * 2) % allSubCategories.Count];
                var targetLoc = allLocations[i % allLocations.Count];
                decimal salMin = 10000000m + (i % 8) * 3000000m;

                var user = new User
                {
                    Email = email,
                    PasswordHash = defaultPassHash,
                    Role = "CANDIDATE",
                    Status = "ACTIVE",
                    IsEmailVerified = true,
                    IsDeleted = false,
                    CreatedAt = createdTime,
                    UpdatedAt = createdTime
                };

                var cand = new Candidate
                {
                    User = user,
                    FullName = fullName,
                    Phone = $"09{10000000 + i * 12345}",
                    Headline = $"Ứng viên chuyên môn {targetSub.Name}",
                    JobSearchStatus = true,
                    IsPublicProfile = (i % 2 == 0),
                    CreatedAt = createdTime,
                    UpdatedAt = createdTime
                };

                var cv = new CandidateCv
                {
                    Candidate = cand,
                    CvName = $"CV_{fullName.Replace(" ", "_")}_2026.pdf",
                    FileUrl = "/uploads/seed_cv.pdf",
                    IsDefault = true,
                    IsDeleted = false,
                    CreatedAt = createdTime
                };

                cand.CandidateCvs.Add(cv);
                for (int s = 0; s < 3; s++)
                {
                    cand.CandidateSkills.Add(new CandidateSkill
                    {
                        Candidate = cand,
                        SkillName = skillPool[(i + s * 4) % skillPool.Length]
                    });
                }

                context.Users.Add(user);
                context.Candidates.Add(cand);
                context.CandidateCareerExpectations.Add(new CandidateCareerExpectation
                {
                    Candidate = cand,
                    DesiredCategoryId = targetSub.CategoryId,
                    DesiredSubCategoryId = targetSub.Id,
                    DesiredLocationId = targetLoc.Id,
                    DesiredJobType = jobTypes[i % jobTypes.Length],
                    DesiredSalaryMin = salMin,
                    DesiredSalaryMax = salMin + 8000000m,
                    Summary = $"Mong muốn phát triển sự nghiệp chuyên sâu mảng {targetSub.Name}.",
                    UpdatedAt = createdTime
                });
                seededCandidates.Add((cand, cv));
            }
            context.SaveChanges();

            // 3. Seed 45 Tin tuyển dụng mới phủ đều 12 Category & Sub-categories, phân bổ đều 30 ngày gần nhất
            var seededJobs = new System.Collections.Generic.List<Job>();
            for (int j = 0; j < 45; j++)
            {
                int dayOffset = (j * 30) / 45; // trải đều mỗi ngày 1-2 tin trong 30 ngày
                var jobCreated = today.AddDays(-dayOffset).AddHours(9 + (j % 10)).AddMinutes((j * 11) % 60);
                var sub = allSubCategories[(j * 3) % allSubCategories.Count];
                var comp = approvedCompanies[j % approvedCompanies.Count];
                var level = allLevels.Any() ? allLevels[j % allLevels.Count] : null;
                var loc = allLocations[j % allLocations.Count];

                bool isAgreement = (j % 7 == 0);
                decimal minSal = 12000000m + (j % 9) * 3000000m;
                decimal maxSal = minSal + 10000000m;

                var job = new Job
                {
                    CompanyId = comp.Id,
                    LevelId = level?.Id,
                    Title = $"Tuyển {sub.Name} ({(level?.Name ?? "Middle")}) - #{j + 1}",
                    SalaryMin = isAgreement ? (decimal?)null : minSal,
                    SalaryMax = isAgreement ? (decimal?)null : maxSal,
                    IsSalaryAgreement = isAgreement,
                    JobDescription = $"• Tham gia triển khai công việc chuyên môn {sub.Name} tại {comp.CompanyName}.\n• Phối hợp cùng đội ngũ liên phòng ban để đạt KPI quý.\n• Báo cáo tiến độ và tối ưu quy trình làm việc.",
                    Benefits = "• Lương thưởng hấp dẫn, xét tăng lương định kỳ 2 lần/năm.\n• Đóng BHXH đầy đủ, khám sức khỏe định kỳ & du lịch công ty.\n• Môi trường trẻ trung, hỗ trợ đào tạo chuyên sâu.",
                    Quantity = 1 + (j % 4),
                    JobType = jobTypes[j % jobTypes.Length],
                    EducationLevel = "Đại học",
                    ExperienceRequired = $"{1 + (j % 4)} năm",
                    Status = "PUBLISHED",
                    Deadline = today.AddDays(15 + (j % 30)),
                    IsDeleted = false,
                    CreatedAt = jobCreated,
                    UpdatedAt = jobCreated
                };

                job.JobCategories.Add(new JobCategory { Job = job, CategoryId = sub.CategoryId });
                job.JobSubCategories.Add(new JobSubCategory { Job = job, SubCategoryId = sub.Id });
                var secondSub = allSubCategories.FirstOrDefault(s => s.CategoryId == sub.CategoryId && s.Id != sub.Id);
                if (secondSub != null && j % 2 == 0)
                {
                    job.JobSubCategories.Add(new JobSubCategory { Job = job, SubCategoryId = secondSub.Id });
                }
                job.JobLocations.Add(new JobLocation { Job = job, LocationId = loc.Id });

                context.Jobs.Add(job);
                seededJobs.Add(job);
            }
            context.SaveChanges();

            // 4. Seed 160 Đơn ứng tuyển + Phản hồi NTD (ApplicationHistories) phân bổ đều 30 ngày gần nhất
            var targetJobs = seededJobs.Concat(existingJobs.Where(j => j.Status == "PUBLISHED")).ToList();
            var usedPairs = new System.Collections.Generic.HashSet<string>(
                context.Applications.Select(a => a.JobId + "_" + a.CandidateId).ToList()
            );

            int createdApps = 0;
            int attempt = 0;
            while (createdApps < 160 && attempt < 600)
            {
                attempt++;
                var (cand, cv) = seededCandidates[attempt % seededCandidates.Count];
                var job = targetJobs[(attempt * 7 + createdApps) % targetJobs.Count];
                string pairKey = job.Id + "_" + cand.Id;
                if (usedPairs.Contains(pairKey)) continue;
                usedPairs.Add(pairKey);

                int dayOffset = (createdApps * 30) / 160; // ~5-6 đơn mỗi ngày suốt 30 ngày
                var appliedAt = today.AddDays(-dayOffset).AddHours(8 + (createdApps % 12)).AddMinutes((createdApps * 9) % 60);
                if (appliedAt < job.CreatedAt)
                {
                    appliedAt = job.CreatedAt.AddHours(2 + (createdApps % 10));
                    if (appliedAt > DateTime.Now) appliedAt = DateTime.Now.AddHours(-1);
                }

                // Tỷ lệ phễu: 20% PENDING, 25% VIEWED, 35% INTERVIEW, 20% REJECTED
                int bucket = createdApps % 20;
                string status = bucket < 4 ? "PENDING" : (bucket < 9 ? "VIEWED" : (bucket < 16 ? "INTERVIEW" : "REJECTED"));

                int responseHours = 2 + (createdApps * 3) % 40; // phản hồi sau 2 - 41 giờ
                var respondedAt = appliedAt.AddHours(responseHours);
                if (respondedAt > DateTime.Now) respondedAt = DateTime.Now;

                string empNote = status switch
                {
                    "VIEWED" => "Bộ phận Nhân sự đã tiếp nhận và xem xét CV của bạn.",
                    "INTERVIEW" => $"Thời gian: {today.AddDays(3 + (createdApps % 5)):dd/MM/yyyy} lúc 14:00\nHình thức: {(createdApps % 2 == 0 ? "Online (Google Meet)" : "Trực tiếp tại văn phòng")}\nĐịa điểm: Văn phòng công ty / Link họp sẽ gửi qua email\nGhi chú: Vui lòng mang theo laptop hoặc chuẩn bị giới thiệu dự án đã làm.",
                    "REJECTED" => "Cảm ơn bạn đã ứng tuyển. Hiện tại kinh nghiệm của bạn chưa thật sự phù hợp với yêu cầu vị trí này, chúng tôi xin lưu hồ sơ cho các đợt tuyển tới.",
                    _ => null
                };

                var app = new Application
                {
                    JobId = job.Id,
                    CandidateId = cand.Id,
                    CvId = cv.Id,
                    CoverLetter = $"Kính gửi Quý công ty, tôi rất quan tâm đến vị trí {job.Title} và tin rằng kinh nghiệm của mình phù hợp với yêu cầu công việc.",
                    Status = status,
                    EmployerNote = empNote,
                    IsDeleted = false,
                    AppliedAt = appliedAt,
                    UpdatedAt = status == "PENDING" ? appliedAt : respondedAt
                };

                if (status != "PENDING")
                {
                    var viewedAt = appliedAt.AddHours(Math.Max(1, responseHours / 2));
                    if (viewedAt > respondedAt) viewedAt = respondedAt;

                    app.ApplicationHistories.Add(new ApplicationHistory
                    {
                        Application = app,
                        OldStatus = "PENDING",
                        NewStatus = "VIEWED",
                        Note = "Nhà tuyển dụng đã mở xem CV",
                        CreatedAt = viewedAt
                    });

                    if (status == "INTERVIEW" || status == "REJECTED")
                    {
                        app.ApplicationHistories.Add(new ApplicationHistory
                        {
                            Application = app,
                            OldStatus = "VIEWED",
                            NewStatus = status,
                            Note = empNote,
                            CreatedAt = respondedAt
                        });
                    }
                }

                context.Applications.Add(app);
                createdApps++;
            }
            context.SaveChanges();
        }
    }
}
