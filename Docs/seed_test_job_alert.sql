-- ============================================================================
-- TEST SCRIPT: Đăng tin tuyển dụng mới khớp với Job Alert "backend ASP.Net"
-- Tiêu chí khớp:
--   - Từ khóa: C#, ASP.NET
--   - Ngành nghề: IT - Phần mềm (CategoryId = 1)
--   - Địa điểm: Toàn quốc (Remote) (LocationId = 4)
--   - Mức lương: 6.000.000 - 10.000.000 VNĐ (giao với 3.000.000 - 10.000.000)
--   - Hình thức: FULL_TIME (Toàn thời gian)
-- ============================================================================

SET NOCOUNT ON;

DECLARE @CompanyId INT = (SELECT TOP 1 Id FROM Companies WHERE Status = 'APPROVED' AND IsDeleted = 0 ORDER BY Id);
DECLARE @LevelId INT = (SELECT TOP 1 Id FROM Levels ORDER BY Id);
DECLARE @CategoryId INT = (SELECT TOP 1 Id FROM Categories WHERE Name LIKE N'%IT%' OR Id = 1);
DECLARE @LocationId INT = (SELECT TOP 1 Id FROM Locations WHERE Name LIKE N'%Remote%' OR Id = 4);
DECLARE @JobTitle NVARCHAR(255) = N'Backend ASP.NET Core / C# Developer (Remote)';

IF @CompanyId IS NOT NULL AND @LevelId IS NOT NULL
BEGIN
    DECLARE @NewJobId INT;

    INSERT INTO Jobs (
        CompanyId, LevelId, Title, SalaryMin, SalaryMax, IsSalaryAgreement,
        JobDescription, Benefits, Quantity, JobType, EducationLevel,
        ExperienceRequired, WorkProvince, Deadline, Status, IsDeleted,
        CreatedAt, UpdatedAt
    )
    VALUES (
        @CompanyId,
        @LevelId,
        @JobTitle,
        6000000,
        10000000,
        0,
        N'<p>Tuyển dụng lập trình viên <b>Backend C# / ASP.NET Core</b> tham gia phát triển hệ thống web quy mô lớn, làm việc từ xa (Remote) toàn thời gian.</p><ul><li>Thành thạo C#, ASP.NET Core MVC / Web API, Entity Framework Core, SQL Server.</li><li>Có tư duy clean code và tối ưu truy vấn.</li></ul>',
        N'<ul><li>Lương tháng 13, thưởng hiệu suất theo quý.</li><li>Làm việc Remote linh hoạt, bảo hiểm đầy đủ.</li></ul>',
        2,
        'FULL_TIME',
        N'Đại học',
        N'1 năm',
        N'Toàn quốc (Remote)',
        DATEADD(DAY, 30, CAST(GETDATE() AS DATE)),
        'PUBLISHED',
        0,
        GETDATE(),
        GETDATE()
    );

    SET @NewJobId = SCOPE_IDENTITY();

    IF @CategoryId IS NOT NULL
        INSERT INTO Job_Categories (JobId, CategoryId) VALUES (@NewJobId, @CategoryId);

    IF @LocationId IS NOT NULL
        INSERT INTO Job_Locations (JobId, LocationId) VALUES (@NewJobId, @LocationId);

    SELECT @NewJobId AS CreatedJobId, @JobTitle AS JobTitle, @CompanyId AS CompanyId, @CategoryId AS CategoryId, @LocationId AS LocationId;
END
ELSE
BEGIN
    RAISERROR(N'Không tìm thấy Company APPROVED hoặc Level hợp lệ.', 16, 1);
END
GO
