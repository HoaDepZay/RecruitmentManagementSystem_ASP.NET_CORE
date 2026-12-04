-- ============================================================================
-- SEED DATA: TOP VIETNAMESE & INTERNATIONAL COMPANIES + JOBS + MASTER DATA
-- Idempotent script (safe to re-run without creating duplicate entries)
-- Password for all seeded employer accounts: 123456
-- ============================================================================
SET NOCOUNT ON;

DECLARE @DefaultPwdHash VARCHAR(255) = '$2a$11$V8kL9vY0xJ3J7bE5uZ1kPO5j8gQ1mK7r9X3zP5vN2wL4mK6yJ8zO2';
-- Reuse existing BCrypt hash from candidate@test.com if available so login '123456' works identically
SELECT TOP 1 @DefaultPwdHash = PasswordHash FROM Users WHERE Email = 'candidate@test.com';

-- 1. MASTER DATA: CATEGORIES (Đảm bảo đủ 8 ngành nghề nổi bật)
IF NOT EXISTS (SELECT 1 FROM Categories WHERE Name = N'Thiết kế - Sáng tạo')
    INSERT INTO Categories (Name, Description) VALUES (N'Thiết kế - Sáng tạo', N'UI/UX Design, Graphic Design, Product Design, Motion');
IF NOT EXISTS (SELECT 1 FROM Categories WHERE Name = N'Logistics - Chuỗi cung ứng')
    INSERT INTO Categories (Name, Description) VALUES (N'Logistics - Chuỗi cung ứng', N'Xuất nhập khẩu, Quản lý kho, Điều phối vận tải');
IF NOT EXISTS (SELECT 1 FROM Categories WHERE Name = N'Kỹ thuật - Sản xuất')
    INSERT INTO Categories (Name, Description) VALUES (N'Kỹ thuật - Sản xuất', N'Kỹ sư nhúng, Tự động hóa, Cơ khí, QA Manufacturing');

-- 2. MASTER DATA: LOCATIONS
IF NOT EXISTS (SELECT 1 FROM Locations WHERE Code = 'BD')
    INSERT INTO Locations (Name, Code) VALUES (N'Bình Dương', 'BD');
IF NOT EXISTS (SELECT 1 FROM Locations WHERE Code = 'HP')
    INSERT INTO Locations (Name, Code) VALUES (N'Hải Phòng', 'HP');
IF NOT EXISTS (SELECT 1 FROM Locations WHERE Code = 'CT')
    INSERT INTO Locations (Name, Code) VALUES (N'Cần Thơ', 'CT');

-- Cache Master IDs
DECLARE @CatIT INT = (SELECT TOP 1 Id FROM Categories WHERE Name LIKE N'IT%');
DECLARE @CatMkt INT = (SELECT TOP 1 Id FROM Categories WHERE Name LIKE N'Marketing%');
DECLARE @CatFin INT = (SELECT TOP 1 Id FROM Categories WHERE Name LIKE N'Kế toán%');
DECLARE @CatHR INT = (SELECT TOP 1 Id FROM Categories WHERE Name LIKE N'Nhân sự%');
DECLARE @CatSales INT = (SELECT TOP 1 Id FROM Categories WHERE Name LIKE N'Kinh doanh%');
DECLARE @CatDesign INT = (SELECT TOP 1 Id FROM Categories WHERE Name LIKE N'Thiết kế%');
DECLARE @CatLog INT = (SELECT TOP 1 Id FROM Categories WHERE Name LIKE N'Logistics%');
DECLARE @CatEng INT = (SELECT TOP 1 Id FROM Categories WHERE Name LIKE N'Kỹ thuật%');

DECLARE @LocHCM INT = (SELECT TOP 1 Id FROM Locations WHERE Code = 'HCM');
DECLARE @LocHN INT = (SELECT TOP 1 Id FROM Locations WHERE Code = 'HN');
DECLARE @LocDN INT = (SELECT TOP 1 Id FROM Locations WHERE Code = 'DN');
DECLARE @LocRemote INT = (SELECT TOP 1 Id FROM Locations WHERE Code = 'REMOTE');
DECLARE @LocBD INT = (SELECT TOP 1 Id FROM Locations WHERE Code = 'BD');

DECLARE @LvlFresher INT = (SELECT TOP 1 Id FROM Levels WHERE Name = N'Fresher');
DECLARE @LvlJunior INT = (SELECT TOP 1 Id FROM Levels WHERE Name = N'Junior');
DECLARE @LvlMiddle INT = (SELECT TOP 1 Id FROM Levels WHERE Name = N'Middle');
DECLARE @LvlSenior INT = (SELECT TOP 1 Id FROM Levels WHERE Name = N'Senior');
DECLARE @LvlLead INT = (SELECT TOP 1 Id FROM Levels WHERE Name LIKE N'Lead%');

-- ============================================================================
-- 3. HELPER TABLE VARIABLE TO SEED 14 MAJOR COMPANIES (VN & INTERNATIONAL)
-- ============================================================================
DECLARE @SeedCompanies TABLE (
    Slug NVARCHAR(100),
    Email VARCHAR(255),
    CompanyName NVARCHAR(255),
    TaxCode VARCHAR(50),
    Address NVARCHAR(500),
    Website VARCHAR(255),
    Phone NVARCHAR(50),
    ContactName NVARCHAR(255),
    CompanySize NVARCHAR(100),
    Industry NVARCHAR(200),
    WorkArea NVARCHAR(255),
    LogoUrl VARCHAR(500),
    Description NVARCHAR(MAX)
);

INSERT INTO @SeedCompanies VALUES
('fpt-software', 'hr@fptsoftware.vn', N'FPT Software', '0102100740', N'Tòa nhà FPT, Phố Duy Tân, Cầu Giấy, Hà Nội', 'https://fptsoftware.com', '02473007300', N'Ban Tuyển Dụng FPT Software', N'10.000+ nhân viên', N'Công nghệ / IT', N'Hà Nội, TP. Hồ Chí Minh, Đà Nẵng', '/images/logos/fpt-software.svg', N'Công ty phần mềm hàng đầu Đông Nam Á thuộc Tập đoàn FPT, chuyên cung cấp dịch vụ chuyển đổi số, AI, Cloud và Automotive cho các tập đoàn Fortune 500 toàn cầu.'),
('vng-corp', 'talent@vng.com.vn', N'VNG Corporation', '0303490096', N'Z06 Đường số 13, Tân Thuận Đông, Quận 7, TP. Hồ Chí Minh', 'https://vng.com.vn', '02839623888', N'VNG Talent Acquisition', N'3.000 - 5.000 nhân viên', N'Công nghệ / IT', N'TP. Hồ Chí Minh, Hà Nội', '/images/logos/vng-corp.svg', N'Kỳ lân công nghệ đầu tiên của Việt Nam với hệ sinh thái Zalo, ZaloPay, VNG Cloud và Game Studios phục vụ hàng trăm triệu người dùng.'),
('viettel-group', 'tuyendung@viettel.com.vn', N'Tập đoàn Công nghiệp - Viễn thông Quân đội (Viettel)', '0100109106', N'Lô D26 Khu đô thị mới Cầu Giấy, Yên Hòa, Cầu Giấy, Hà Nội', 'https://tuyendung.viettel.vn', '18008098', N'Trung tâm Thu hút Nhân tài Viettel', N'10.000+ nhân viên', N'Viễn thông - Sản xuất', N'Hà Nội, TP. Hồ Chí Minh', '/images/logos/viettel-group.svg', N'Tập đoàn công nghệ và viễn thông lớn nhất Việt Nam, tiên phong nghiên cứu 5G, An ninh mạng, AI, Hàng không vũ trụ và Hạ tầng số quốc gia.'),
('momo', 'careers@momo.vn', N'MoMo (M_Service)', '0305289153', N'Tòa nhà Phú Mỹ Hưng, 8 Hoàng Văn Thái, Quận 7, TP. Hồ Chí Minh', 'https://momo.vn/tuyendung', '1900545441', N'MoMo People Team', N'2.000 - 3.000 nhân viên', N'Tài chính - Ngân hàng', N'TP. Hồ Chí Minh, Hà Nội', '/images/logos/momo.svg', N'Siêu ứng dụng tài chính số hàng đầu Việt Nam phục vụ hơn 31 triệu người dùng, ứng dụng mạnh mẽ AI và Microservices xử lý hàng triệu giao dịch mỗi ngày.'),
('vingroup', 'recruitment@vingroup.net', N'Tập đoàn Vingroup', '0101245486', N'Số 7 Đường Bằng Lăng 1, Vinhomes Riverside, Long Biên, Hà Nội', 'https://vingroup.net', '02439749999', N'Ban Nhân sự Tập đoàn Vingroup', N'10.000+ nhân viên', N'Thương mại - Dịch vụ', N'Hà Nội, TP. Hồ Chí Minh, Hải Phòng', '/images/logos/vingroup.svg', N'Tập đoàn kinh tế tư nhân đa ngành lớn nhất Việt Nam với 3 trụ cột: Công nghệ - Công nghiệp (VinFast, VinAI, VinBigData), Thương mại Dịch vụ và Thiện nguyện Xã hội.'),
('techcombank', 'hr@techcombank.com.vn', N'Ngân hàng TMCP Kỹ Thương Việt Nam (Techcombank)', '0100230800', N'Số 6 Quang Trung, Trần Hưng Đạo, Hoàn Kiếm, Hà Nội', 'https://techcombankjobs.com', '1800588822', N'Techcombank Talent Hub', N'10.000+ nhân viên', N'Tài chính - Ngân hàng', N'Hà Nội, TP. Hồ Chí Minh', '/images/logos/techcombank.svg', N'Ngân hàng tư nhân hàng đầu Việt Nam tiên phong chuyển đổi số toàn diện trong ngành ngân hàng với nền tảng Cloud, Data Analytics và đội ngũ Engineering chuẩn quốc tế.'),
('vinamilk', 'recruitment@vinamilk.com.vn', N'Công ty Cổ phần Sữa Việt Nam (Vinamilk)', '0300588569', N'Số 10 Tân Trào, Phường Tân Phú, Quận 7, TP. Hồ Chí Minh', 'https://vinamilk.com.vn', '02854155555', N'Phòng Nhân sự Vinamilk', N'5.000 - 10.000 nhân viên', N'Thương mại - Dịch vụ', N'TP. Hồ Chí Minh, Bình Dương', '/images/logos/vinamilk.svg', N'Thương hiệu sữa quốc gia Top 40 doanh nghiệp sữa lớn nhất thế giới, sở hữu hệ thống nhà máy thông minh và mạng lưới phân phối khắp 63 tỉnh thành.'),
('tiki', 'careers@tiki.vn', N'Tiki Corporation', '0309532909', N'52 Út Tịch, Phường 4, Quận Tân Bình, TP. Hồ Chí Minh', 'https://tiki.vn', '19006035', N'Tiki Talent Team', N'1.000 - 2.000 nhân viên', N'Thương mại - Dịch vụ', N'TP. Hồ Chí Minh', '/images/logos/tiki.svg', N'Nền tảng thương mại điện tử uy tín tại Việt Nam nổi tiếng với dịch vụ giao nhanh TikiNOW 2 giờ và văn hóa kỹ thuật tập trung vào trải nghiệm khách hàng.'),
('shopee', 'careers.vn@shopee.com', N'Shopee Vietnam', '0313395232', N'Tầng 17 Saigon Centre Tower 2, 67 Lê Lợi, Quận 1, TP. Hồ Chí Minh', 'https://careers.shopee.vn', '19001221', N'Shopee Vietnam HR', N'2.000 - 5.000 nhân viên', N'Thương mại - Dịch vụ', N'TP. Hồ Chí Minh, Hà Nội', '/images/logos/shopee.svg', N'Nền tảng thương mại điện tử hàng đầu Đông Nam Á và Đài Loan thuộc tập đoàn Sea, mang đến môi trường làm việc trẻ trung, đa quốc gia và bứt phá.'),
('grab', 'careers.vn@grab.com', N'Grab Vietnam', '0312650437', N'Tòa nhà Mapletree Business Centre, 1060 Nguyễn Văn Linh, Quận 7, TP. HCM', 'https://grab.careers', '02871087108', N'Grab Tech & Operations', N'1.500 - 3.000 nhân viên', N'Công nghệ / IT', N'TP. Hồ Chí Minh, Hà Nội', '/images/logos/grab.svg', N'Siêu ứng dụng đa dịch vụ hàng đầu Đông Nam Á với trung tâm R&D Tech Hub tại TP.HCM phát triển các hệ thống bản đồ, thanh toán và điều phối thời gian thực.'),
('nab', 'vietnam.careers@nab.com.au', N'NAB Innovation Centre Vietnam', '0315693481', N'Tòa nhà Etown Central, 11 Đoàn Văn Bơ, Quận 4, TP. Hồ Chí Minh', 'https://nab.com.au/vietnam', '02838234567', N'NAB Vietnam People & Culture', N'1.500 - 2.500 nhân viên', N'Công nghệ / IT', N'TP. Hồ Chí Minh, Hà Nội', '/images/logos/nab.svg', N'Trung tâm công nghệ chiến lược của Ngân hàng Quốc gia Úc (National Australia Bank) tại Việt Nam, xây dựng hệ thống Cloud, Data và Banking toàn cầu.'),
('bosch', 'hr.bgsv@vn.bosch.com', N'Bosch Global Software Technologies Vietnam', '0310482311', N'Tòa nhà Etown 2, 364 Cộng Hòa, Tân Bình, TP. Hồ Chí Minh', 'https://bosch.com.vn', '02862583690', N'Bosch Vietnam Talent Acquisition', N'4.000+ nhân viên', N'Viễn thông - Sản xuất', N'TP. Hồ Chí Minh, Hà Nội', '/images/logos/bosch.svg', N'Trung tâm R&D phần mềm lớn nhất của Tập đoàn Bosch tại Đông Nam Á, chuyên phát triển phần mềm nhúng ô tô, AIoT, SAP và giải pháp công nghiệp 4.0.'),
('samsung', 'srv.recruit@samsung.com', N'Samsung R&D Center Vietnam (SRV)', '0106024581', N'Khu đô thị Tây Hồ Tây, Xuân Tảo, Bắc Từ Liêm, Hà Nội', 'https://samsung.com/vn', '02435567890', N'Samsung R&D HR Department', N'2.500+ nhân viên', N'Viễn thông - Sản xuất', N'Hà Nội', '/images/logos/samsung.svg', N'Trung tâm Nghiên cứu & Phát triển lớn nhất của Samsung tại Đông Nam Á với tòa nhà R&D hiện đại bậc nhất, nghiên cứu AI, 5G, Mobile OS và Big Data.'),
('kms', 'career@kms-technology.com', N'KMS Technology Vietnam', '0309184567', N'Số 2 Tản Viên, Phường 2, Quận Tân Bình, TP. Hồ Chí Minh', 'https://kms-technology.com', '02838486888', N'KMS Talent Acquisition', N'1.200+ nhân viên', N'Công nghệ / IT', N'TP. Hồ Chí Minh, Đà Nẵng', '/images/logos/kms.svg', N'Công ty phát triển phần mềm và ươm mầm startup công nghệ hàng đầu từ Hoa Kỳ tại Việt Nam, nổi tiếng với môi trường làm việc minh bạch và văn hóa kỹ thuật chuẩn mực.');

-- Insert missing Employer Users, Companies, and Company_Members
DECLARE @Slug NVARCHAR(100), @Email VARCHAR(255), @CompName NVARCHAR(255), @TaxCode VARCHAR(50),
        @Address NVARCHAR(500), @Website VARCHAR(255), @Phone NVARCHAR(50), @ContactName NVARCHAR(255),
        @CompSize NVARCHAR(100), @Industry NVARCHAR(200), @WorkArea NVARCHAR(255), @LogoUrl VARCHAR(500), @Desc NVARCHAR(MAX);

DECLARE comp_cur CURSOR FOR SELECT * FROM @SeedCompanies;
OPEN comp_cur;
FETCH NEXT FROM comp_cur INTO @Slug, @Email, @CompName, @TaxCode, @Address, @Website, @Phone, @ContactName, @CompSize, @Industry, @WorkArea, @LogoUrl, @Desc;

WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @Uid INT = (SELECT TOP 1 Id FROM Users WHERE Email = @Email);
    IF @Uid IS NULL
    BEGIN
        INSERT INTO Users (Email, PasswordHash, Role, IsEmailVerified, Status, IsDeleted, CreatedAt, UpdatedAt)
        VALUES (@Email, @DefaultPwdHash, 'EMPLOYER', 1, 'ACTIVE', 0, GETDATE(), GETDATE());
        SET @Uid = SCOPE_IDENTITY();
    END

    DECLARE @Cid INT = (SELECT TOP 1 Id FROM Companies WHERE CompanyName = @CompName AND IsDeleted = 0);
    IF @Cid IS NULL
    BEGIN
        INSERT INTO Companies (CompanyName, TaxCode, Address, Website, Phone, ContactName, CompanySize, Industry, WorkArea, LogoUrl, BusinessLicenseUrl, Description, Status, IsDeleted, CreatedAt, UpdatedAt)
        VALUES (@CompName, @TaxCode, @Address, @Website, @Phone, @ContactName, @CompSize, @Industry, @WorkArea, @LogoUrl, '/uploads/licenses/' + @Slug + '_license.pdf', @Desc, 'APPROVED', 0, DATEADD(DAY, -30, GETDATE()), GETDATE());
        SET @Cid = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        UPDATE Companies
        SET LogoUrl = @LogoUrl, Industry = @Industry, CompanySize = @CompSize, WorkArea = @WorkArea, Description = @Desc, Status = 'APPROVED'
        WHERE Id = @Cid;
    END

    IF NOT EXISTS (SELECT 1 FROM Company_Members WHERE CompanyId = @Cid AND UserId = @Uid)
    BEGIN
        INSERT INTO Company_Members (CompanyId, UserId, CompanyRole, JoinedAt)
        VALUES (@Cid, @Uid, 'ADMIN', GETDATE());
    END

    FETCH NEXT FROM comp_cur INTO @Slug, @Email, @CompName, @TaxCode, @Address, @Website, @Phone, @ContactName, @CompSize, @Industry, @WorkArea, @LogoUrl, @Desc;
END
CLOSE comp_cur;
DEALLOCATE comp_cur;

-- ============================================================================
-- 4. SEED 36 RICH JOBS ACROSS THE 14 COMPANIES
-- ============================================================================
DECLARE @SeedJobs TABLE (
    CompName NVARCHAR(255),
    Title NVARCHAR(255),
    SalaryMin DECIMAL(18,2),
    SalaryMax DECIMAL(18,2),
    IsAgree BIT,
    JobType VARCHAR(50),
    LevelId INT,
    CatId INT,
    LocId INT,
    ExpReq NVARCHAR(100),
    EduReq NVARCHAR(100),
    Province NVARCHAR(150),
    DaysLeft INT
);

INSERT INTO @SeedJobs VALUES
-- FPT Software (3 jobs)
(N'FPT Software', N'Senior .NET Core Microservices Engineer (Azure)', 28000000, 48000000, 0, 'FULL_TIME', @LvlSenior, @CatIT, @LocHN, N'3 - 5 năm', N'Đại học', N'Thành phố Hà Nội', 45),
(N'FPT Software', N'Java Spring Boot Technical Lead (Fintech Global)', 40000000, 65000000, 0, 'FULL_TIME', @LvlLead, @CatIT, @LocHCM, N'5+ năm', N'Đại học', N'Thành phố Hồ Chí Minh', 40),
(N'FPT Software', N'Bridge Software Engineer (BrSE - Tiếng Nhật N2)', 32000000, 55000000, 0, 'FULL_TIME', @LvlMiddle, @CatIT, @LocDN, N'2 - 4 năm', N'Đại học', N'Thành phố Đà Nẵng', 50),

-- VNG Corporation (3 jobs)
(N'VNG Corporation', N'Senior Golang Backend Engineer (ZaloPay Core)', 35000000, 60000000, 0, 'FULL_TIME', @LvlSenior, @CatIT, @LocHCM, N'3+ năm', N'Đại học', N'Thành phố Hồ Chí Minh', 42),
(N'VNG Corporation', N'Senior Product Designer (UI/UX - Zalo Ecosystem)', 25000000, 42000000, 0, 'FULL_TIME', @LvlSenior, @CatDesign, @LocHCM, N'3 năm', N'Đại học', N'Thành phố Hồ Chí Minh', 35),
(N'VNG Corporation', N'Performance Marketing Lead (Digital Ads)', 28000000, 45000000, 0, 'FULL_TIME', @LvlLead, @CatMkt, @LocHCM, N'4 năm', N'Đại học', N'Thành phố Hồ Chí Minh', 38),

-- Viettel Group (3 jobs)
(N'Tập đoàn Công nghiệp - Viễn thông Quân đội (Viettel)', N'Kỹ sư An toàn Thông tin / Cyber Security Specialist', 30000000, 55000000, 0, 'FULL_TIME', @LvlSenior, @CatIT, @LocHN, N'3 năm', N'Đại học', N'Thành phố Hà Nội', 55),
(N'Tập đoàn Công nghiệp - Viễn thông Quân đội (Viettel)', N'Kỹ sư AI / Computer Vision Engineer', 35000000, 65000000, 0, 'FULL_TIME', @LvlSenior, @CatEng, @LocHN, N'3 - 5 năm', N'Đại học / Thạc sĩ', N'Thành phố Hà Nội', 50),
(N'Tập đoàn Công nghiệp - Viễn thông Quân đội (Viettel)', N'Chuyên viên Phân tích Dữ liệu Kinh doanh (BI Analyst)', 20000000, 32000000, 0, 'FULL_TIME', @LvlMiddle, @CatFin, @LocHN, N'2 năm', N'Đại học', N'Thành phố Hà Nội', 40),

-- MoMo (3 jobs)
(N'MoMo (M_Service)', N'Principal Backend Engineer (Node.js / Java / Kafka)', 45000000, 75000000, 0, 'FULL_TIME', @LvlLead, @CatIT, @LocHCM, N'5+ năm', N'Đại học', N'Thành phố Hồ Chí Minh', 48),
(N'MoMo (M_Service)', N'Growth Marketing Manager (Fintech SuperApp)', 30000000, 48000000, 0, 'FULL_TIME', @LvlLead, @CatMkt, @LocHCM, N'4 năm', N'Đại học', N'Thành phố Hồ Chí Minh', 35),
(N'MoMo (M_Service)', N'Senior Talent Acquisition Partner (Tech Hiring)', 22000000, 35000000, 0, 'FULL_TIME', @LvlSenior, @CatHR, @LocHCM, N'3 năm', N'Đại học', N'Thành phố Hồ Chí Minh', 32),

-- Vingroup (2 jobs)
(N'Tập đoàn Vingroup', N'Trưởng phòng Kinh doanh Bất động sản Dự án', 35000000, 80000000, 0, 'FULL_TIME', @LvlLead, @CatSales, @LocHN, N'4+ năm', N'Đại học', N'Thành phố Hà Nội', 45),
(N'Tập đoàn Vingroup', N'Kế toán Tổng hợp & Kiểm soát Nội bộ Tập đoàn', 22000000, 35000000, 0, 'FULL_TIME', @LvlMiddle, @CatFin, @LocHN, N'3 năm', N'Đại học', N'Thành phố Hà Nội', 40),

-- Techcombank (3 jobs)
(N'Ngân hàng TMCP Kỹ Thương Việt Nam (Techcombank)', N'Cloud DevOps Engineer (AWS / Kubernetes)', 35000000, 58000000, 0, 'FULL_TIME', @LvlSenior, @CatIT, @LocHN, N'3+ năm', N'Đại học', N'Thành phố Hà Nội', 44),
(N'Ngân hàng TMCP Kỹ Thương Việt Nam (Techcombank)', N'Chuyên viên Quan hệ Khách hàng Doanh nghiệp (RM)', 18000000, 35000000, 0, 'FULL_TIME', @LvlMiddle, @CatSales, @LocHCM, N'2 năm', N'Đại học', N'Thành phố Hồ Chí Minh', 38),
(N'Ngân hàng TMCP Kỹ Thương Việt Nam (Techcombank)', N'Financial Risk & Data Analyst', 24000000, 40000000, 0, 'FULL_TIME', @LvlMiddle, @CatFin, @LocHN, N'2 - 4 năm', N'Đại học', N'Thành phố Hà Nội', 46),

-- Vinamilk (2 jobs)
(N'Công ty Cổ phần Sữa Việt Nam (Vinamilk)', N'Chuyên viên Hoạch định Chuỗi cung ứng (Supply Chain)', 18000000, 28000000, 0, 'FULL_TIME', @LvlMiddle, @CatLog, @LocHCM, N'2 năm', N'Đại học', N'Thành phố Hồ Chí Minh', 35),
(N'Công ty Cổ phần Sữa Việt Nam (Vinamilk)', N'Brand Marketing Executive (FMCG)', 16000000, 26000000, 0, 'FULL_TIME', @LvlJunior, @CatMkt, @LocHCM, N'1 - 2 năm', N'Đại học', N'Thành phố Hồ Chí Minh', 30),

-- Tiki (2 jobs)
(N'Tiki Corporation', N'Frontend Engineer (ReactJS / TypeScript / Next.js)', 22000000, 38000000, 0, 'REMOTE', @LvlMiddle, @CatIT, @LocRemote, N'2+ năm', N'Đại học', N'Thành phố Hồ Chí Minh', 40),
(N'Tiki Corporation', N'Trưởng nhóm Vận hành Kho vận & Giao nhận', 20000000, 32000000, 0, 'FULL_TIME', @LvlLead, @CatLog, @LocBD, N'3 năm', N'Cao đẳng / Đại học', N'Tỉnh Bình Dương', 36),

-- Shopee Vietnam (3 jobs)
(N'Shopee Vietnam', N'Key Account Manager (E-Commerce Brand Partners)', 25000000, 42000000, 0, 'FULL_TIME', @LvlMiddle, @CatSales, @LocHCM, N'2 - 3 năm', N'Đại học', N'Thành phố Hồ Chí Minh', 40),
(N'Shopee Vietnam', N'Campaign & Social Media Marketing Specialist', 18000000, 30000000, 0, 'FULL_TIME', @LvlMiddle, @CatMkt, @LocHCM, N'2 năm', N'Đại học', N'Thành phố Hồ Chí Minh', 34),
(N'Shopee Vietnam', N'Operations Excellence Analyst (Logistics)', 19000000, 31000000, 0, 'FULL_TIME', @LvlJunior, @CatLog, @LocHN, N'1 - 2 năm', N'Đại học', N'Thành phố Hà Nội', 38),

-- Grab Vietnam (3 jobs)
(N'Grab Vietnam', N'Senior Fullstack Engineer (Go / ReactJS)', 40000000, 70000000, 0, 'FULL_TIME', @LvlSenior, @CatIT, @LocHCM, N'4+ năm', N'Đại học', N'Thành phố Hồ Chí Minh', 50),
(N'Grab Vietnam', N'Senior UX Researcher & Product Designer', 30000000, 50000000, 0, 'FULL_TIME', @LvlSenior, @CatDesign, @LocHCM, N'3+ năm', N'Đại học', N'Thành phố Hồ Chí Minh', 45),
(N'Grab Vietnam', N'HR Business Partner (Tech & Ops)', 28000000, 45000000, 0, 'FULL_TIME', @LvlSenior, @CatHR, @LocHCM, N'4 năm', N'Đại học', N'Thành phố Hồ Chí Minh', 40),

-- NAB Innovation Centre Vietnam (3 jobs)
(N'NAB Innovation Centre Vietnam', N'Fullstack Software Engineer (.NET / React / AWS)', 38000000, 68000000, 0, 'FULL_TIME', @LvlSenior, @CatIT, @LocHCM, N'3 - 5 năm', N'Đại học', N'Thành phố Hồ Chí Minh', 55),
(N'NAB Innovation Centre Vietnam', N'Quality Assurance Automation Engineer (Playwright/Cypress)', 26000000, 44000000, 0, 'FULL_TIME', @LvlMiddle, @CatIT, @LocHN, N'2 - 4 năm', N'Đại học', N'Thành phố Hà Nội', 48),
(N'NAB Innovation Centre Vietnam', N'Scrum Master / Agile Delivery Lead', NULL, NULL, 1, 'FULL_TIME', @LvlLead, @CatIT, @LocHCM, N'5+ năm', N'Đại học', N'Thành phố Hồ Chí Minh', 50),

-- Bosch Global Software Technologies Vietnam (2 jobs)
(N'Bosch Global Software Technologies Vietnam', N'Embedded Software Engineer (C/C++ Automotive AUTOSAR)', 24000000, 42000000, 0, 'FULL_TIME', @LvlMiddle, @CatEng, @LocHCM, N'2+ năm', N'Đại học', N'Thành phố Hồ Chí Minh', 46),
(N'Bosch Global Software Technologies Vietnam', N'SAP ABAP / S4HANA Technical Consultant', 28000000, 48000000, 0, 'FULL_TIME', @LvlSenior, @CatIT, @LocHN, N'3 năm', N'Đại học', N'Thành phố Hà Nội', 42),

-- Samsung R&D Center Vietnam (2 jobs)
(N'Samsung R&D Center Vietnam (SRV)', N'Android / Mobile Application Developer (Fresher - Junior)', 15000000, 26000000, 0, 'FULL_TIME', @LvlJunior, @CatIT, @LocHN, N'0 - 2 năm', N'Đại học', N'Thành phố Hà Nội', 40),
(N'Samsung R&D Center Vietnam (SRV)', N'Embedded Linux & 5G Telecom Software Engineer', 26000000, 46000000, 0, 'FULL_TIME', @LvlMiddle, @CatEng, @LocHN, N'2 - 4 năm', N'Đại học', N'Thành phố Hà Nội', 44),

-- KMS Technology Vietnam (2 jobs)
(N'KMS Technology Vietnam', N'Remote Senior QA Engineer (API & Performance Testing)', 28000000, 46000000, 0, 'REMOTE', @LvlSenior, @CatIT, @LocRemote, N'3+ năm', N'Đại học', N'Thành phố Đà Nẵng', 45),
(N'KMS Technology Vietnam', N'Technical Recruiter / IT Talent Specialist', 16000000, 26000000, 0, 'FULL_TIME', @LvlMiddle, @CatHR, @LocHCM, N'2 năm', N'Đại học', N'Thành phố Hồ Chí Minh', 35);

DECLARE @JCompName NVARCHAR(255), @JTitle NVARCHAR(255), @JSalMin DECIMAL(18,2), @JSalMax DECIMAL(18,2),
        @JAgree BIT, @JType VARCHAR(50), @JLvl INT, @JCat INT, @JLoc INT,
        @JExp NVARCHAR(100), @JEdu NVARCHAR(100), @JProv NVARCHAR(150), @JDays INT;

DECLARE job_cur CURSOR FOR SELECT * FROM @SeedJobs;
OPEN job_cur;
FETCH NEXT FROM job_cur INTO @JCompName, @JTitle, @JSalMin, @JSalMax, @JAgree, @JType, @JLvl, @JCat, @JLoc, @JExp, @JEdu, @JProv, @JDays;

WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @TargetCid INT = (SELECT TOP 1 Id FROM Companies WHERE CompanyName = @JCompName AND IsDeleted = 0);
    IF @TargetCid IS NOT NULL AND NOT EXISTS (SELECT 1 FROM Jobs WHERE CompanyId = @TargetCid AND Title = @JTitle AND IsDeleted = 0)
    BEGIN
        INSERT INTO Jobs (CompanyId, LevelId, Title, SalaryMin, SalaryMax, IsSalaryAgreement, JobDescription, Benefits, Quantity, JobType, EducationLevel, ExperienceRequired, WorkProvince, Deadline, Status, IsDeleted, CreatedAt, UpdatedAt)
        VALUES (
            @TargetCid,
            @JLvl,
            @JTitle,
            @JSalMin,
            @JSalMax,
            @JAgree,
            N'• Tham gia thiết kế, phát triển và vận hành các sản phẩm quy mô lớn phục vụ hàng triệu người dùng tại ' + @JCompName + N'.' + CHAR(13) + CHAR(10) +
            N'• Phối hợp chặt chẽ với đội ngũ Product, Design, QA theo quy trình Agile/Scrum hiện đại.' + CHAR(13) + CHAR(10) +
            N'• Đảm bảo chất lượng mã nguồn, hiệu năng hệ thống, bảo mật và trải nghiệm người dùng tối ưu.',
            N'• Thu nhập cạnh tranh, thưởng hiệu suất hàng năm (lên đến 14-16 tháng lương).' + CHAR(13) + CHAR(10) +
            N'• Bảo hiểm sức khỏe cao cấp cho bản thân và người thân, khám sức khỏe định kỳ.' + CHAR(13) + CHAR(10) +
            N'• Chế độ làm việc linh hoạt Hybrid/Remote, hỗ trợ đào tạo chứng chỉ quốc tế và du lịch công ty hàng năm.',
            3,
            @JType,
            @JEdu,
            @JExp,
            @JProv,
            DATEADD(DAY, @JDays, CAST(GETDATE() AS DATE)),
            'PUBLISHED',
            0,
            DATEADD(HOUR, -ABS(CHECKSUM(NEWID()) % 120), GETDATE()),
            GETDATE()
        );
        DECLARE @NewJid INT = SCOPE_IDENTITY();

        IF @JCat IS NOT NULL
            INSERT INTO Job_Categories (JobId, CategoryId) VALUES (@NewJid, @JCat);
        IF @JLoc IS NOT NULL
            INSERT INTO Job_Locations (JobId, LocationId) VALUES (@NewJid, @JLoc);
    END

    FETCH NEXT FROM job_cur INTO @JCompName, @JTitle, @JSalMin, @JSalMax, @JAgree, @JType, @JLvl, @JCat, @JLoc, @JExp, @JEdu, @JProv, @JDays;
END
CLOSE job_cur;
DEALLOCATE job_cur;

-- ============================================================================
-- 5. SEED SAMPLE COMPANY REVIEWS (So ratings display on Top Employer cards)
-- ============================================================================
DECLARE @SampleCandId INT = (SELECT TOP 1 Id FROM Candidates WHERE IsDeleted = 0 ORDER BY Id);
IF @SampleCandId IS NOT NULL
BEGIN
    INSERT INTO Company_Reviews (CandidateId, CompanyId, Rating, Title, Content, IsAnonymous, Status, CreatedAt, UpdatedAt)
    SELECT @SampleCandId, c.Id,
           CASE WHEN c.Id % 3 = 0 THEN 4 ELSE 5 END,
           N'Môi trường chuyên nghiệp, đãi ngộ tốt',
           N'Quy trình làm việc rõ ràng, đồng nghiệp giỏi và hỗ trợ nhiệt tình. Chế độ bảo hiểm và thưởng cuối năm rất xứng đáng.',
           0, 'VISIBLE', GETDATE(), GETDATE()
    FROM Companies c
    WHERE c.IsDeleted = 0 AND c.Status = 'APPROVED'
      AND c.LogoUrl LIKE '/images/logos/%'
      AND NOT EXISTS (SELECT 1 FROM Company_Reviews r WHERE r.CompanyId = c.Id AND r.CandidateId = @SampleCandId);
END

SELECT
    (SELECT COUNT(*) FROM Companies WHERE IsDeleted = 0 AND Status = 'APPROVED') AS TotalApprovedCompanies,
    (SELECT COUNT(*) FROM Jobs WHERE IsDeleted = 0 AND Status = 'PUBLISHED' AND Deadline >= CAST(GETDATE() AS DATE)) AS TotalActiveJobs,
    (SELECT COUNT(*) FROM Categories) AS TotalCategories,
    (SELECT COUNT(*) FROM Locations) AS TotalLocations;
GO
