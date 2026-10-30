-- ==============================================================================
-- 1. NHÓM DANH MỤC (MASTER DATA)
-- ==============================================================================
CREATE TABLE Categories (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500)
);

CREATE TABLE Locations (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Code VARCHAR(20)
);

CREATE TABLE Levels (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500)
);

-- ==============================================================================
-- 2. NHÓM TÀI KHOẢN & XÁC THỰC (IDENTITY & AUTH)
-- ==============================================================================
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Email VARCHAR(255) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    Role VARCHAR(20) NOT NULL CHECK (Role IN ('CANDIDATE', 'EMPLOYER', 'ADMIN')),
    IsEmailVerified BIT DEFAULT 0,
    Status VARCHAR(20) DEFAULT 'ACTIVE' CHECK (Status IN ('ACTIVE', 'INACTIVE', 'BLOCKED')),
    IsDeleted BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE()
);

CREATE TABLE User_Otps (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    OtpCode VARCHAR(6) NOT NULL,
    OtpType VARCHAR(20) NOT NULL CHECK (OtpType IN ('VERIFY_EMAIL', 'FORGOT_PASSWORD')),
    ExpiredAt DATETIME NOT NULL,
    IsUsed BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

CREATE TABLE User_RefreshTokens (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Token VARCHAR(255) NOT NULL UNIQUE,
    JwtId VARCHAR(255) NOT NULL,
    ExpiredAt DATETIME NOT NULL,
    IsRevoked BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

-- ==============================================================================
-- 3. NHÓM NHÀ TUYỂN DỤNG (EMPLOYER DOMAIN)
-- ==============================================================================
CREATE TABLE Companies (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CompanyName NVARCHAR(255) NOT NULL,
    TaxCode VARCHAR(50) NOT NULL UNIQUE,
    Address NVARCHAR(500) NOT NULL,
    Website VARCHAR(255),
    LogoUrl VARCHAR(500),
    BusinessLicenseUrl VARCHAR(500) NOT NULL,
    Status VARCHAR(20) DEFAULT 'PENDING' CHECK (Status IN ('PENDING', 'APPROVED', 'REJECTED', 'BLOCKED')),
    IsDeleted BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE()
);

CREATE TABLE Company_Members (
    CompanyId INT NOT NULL,
    UserId INT NOT NULL,
    CompanyRole VARCHAR(50) DEFAULT 'HR_STAFF' CHECK (CompanyRole IN ('ADMIN', 'HR_MANAGER', 'HR_STAFF')),
    JoinedAt DATETIME DEFAULT GETDATE(),
    PRIMARY KEY (CompanyId, UserId),
    FOREIGN KEY (CompanyId) REFERENCES Companies(Id),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

-- ==============================================================================
-- 4. NHÓM NGƯỜI TÌM VIỆC (CANDIDATE DOMAIN)
-- ==============================================================================
CREATE TABLE Candidates (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL UNIQUE,
    FullName NVARCHAR(100) NOT NULL,
    Phone VARCHAR(20),
    AvatarUrl VARCHAR(500),
    Headline NVARCHAR(255),
    JobSearchStatus BIT DEFAULT 1,
    IsPublicProfile BIT DEFAULT 0,
    IsDeleted BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

CREATE TABLE Candidate_Cvs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CandidateId INT NOT NULL,
    CvName NVARCHAR(255) NOT NULL,
    FileUrl VARCHAR(500) NOT NULL,
    IsDefault BIT DEFAULT 0,
    IsDeleted BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(Id)
);

CREATE TABLE Candidate_Skills (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CandidateId INT NOT NULL,
    SkillName NVARCHAR(100) NOT NULL,
    FOREIGN KEY (CandidateId) REFERENCES Candidates(Id)
);

CREATE TABLE Candidate_Experiences (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CandidateId INT NOT NULL,
    CompanyName NVARCHAR(255) NOT NULL,
    Position NVARCHAR(100) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE,
    Description NVARCHAR(MAX),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(Id)
);

CREATE TABLE Candidate_Educations (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CandidateId INT NOT NULL,
    SchoolName NVARCHAR(255) NOT NULL,
    Major NVARCHAR(100) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE,
    Description NVARCHAR(MAX),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(Id)
);

-- ==============================================================================
-- 5. NHÓM TIN TUYỂN DỤNG (JOB POSTING DOMAIN)
-- ==============================================================================
CREATE TABLE Jobs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CompanyId INT NOT NULL,
    LevelId INT,
    Title NVARCHAR(255) NOT NULL,
    SalaryMin DECIMAL(18,2),
    SalaryMax DECIMAL(18,2),
    IsSalaryAgreement BIT DEFAULT 0,
    JobDescription NVARCHAR(MAX) NOT NULL,
    Benefits NVARCHAR(MAX) NOT NULL,
    Quantity INT DEFAULT 1,
    JobType VARCHAR(50) CHECK (JobType IN ('FULL_TIME', 'PART_TIME', 'REMOTE')),
    Deadline DATE NOT NULL,
    Status VARCHAR(20) DEFAULT 'PUBLISHED' CHECK (Status IN ('PUBLISHED', 'CLOSED', 'EXPIRED')),
    IsDeleted BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CompanyId) REFERENCES Companies(Id),
    FOREIGN KEY (LevelId) REFERENCES Levels(Id)
);

CREATE TABLE Job_Categories (
    JobId INT NOT NULL,
    CategoryId INT NOT NULL,
    PRIMARY KEY (JobId, CategoryId),
    FOREIGN KEY (JobId) REFERENCES Jobs(Id) ON DELETE CASCADE,
    FOREIGN KEY (CategoryId) REFERENCES Categories(Id) ON DELETE CASCADE
);

CREATE TABLE Job_Locations (
    JobId INT NOT NULL,
    LocationId INT NOT NULL,
    PRIMARY KEY (JobId, LocationId),
    FOREIGN KEY (JobId) REFERENCES Jobs(Id) ON DELETE CASCADE,
    FOREIGN KEY (LocationId) REFERENCES Locations(Id) ON DELETE CASCADE
);

CREATE TABLE Saved_Jobs (
    CandidateId INT NOT NULL,
    JobId INT NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    PRIMARY KEY (CandidateId, JobId),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(Id),
    FOREIGN KEY (JobId) REFERENCES Jobs(Id)
);

-- ==============================================================================
-- 6. NHÓM ỨNG TUYỂN & THEO DÕI (ATS DOMAIN)
-- ==============================================================================
CREATE TABLE Applications (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    JobId INT NOT NULL,
    CandidateId INT NOT NULL,
    CvId INT NOT NULL,
    CoverLetter NVARCHAR(MAX),
    Status VARCHAR(20) DEFAULT 'PENDING' CHECK (Status IN ('PENDING', 'VIEWED', 'INTERVIEW', 'REJECTED')),
    EmployerNote NVARCHAR(500),
    IsDeleted BIT DEFAULT 0,
    AppliedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE(),
    CONSTRAINT UQ_Job_Candidate UNIQUE (JobId, CandidateId),
    FOREIGN KEY (JobId) REFERENCES Jobs(Id),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(Id),
    FOREIGN KEY (CvId) REFERENCES Candidate_Cvs(Id)
);

CREATE TABLE Application_Histories (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ApplicationId INT NOT NULL,
    OldStatus VARCHAR(20),
    NewStatus VARCHAR(20) NOT NULL,
    Note NVARCHAR(500),
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ApplicationId) REFERENCES Applications(Id)
);

-- ==============================================================================
-- 7. NHÓM HỆ THỐNG (SYSTEM)
-- ==============================================================================
CREATE TABLE Notifications (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Title NVARCHAR(255) NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    IsRead BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

-- ==============================================================================
-- 8. NHÓM MỞ RỘNG HƯỚNG ỨNG VIÊN (CANDIDATE-CENTRIC EXTENSION)
-- ==============================================================================

-- Bảng thông báo việc làm tự động theo tiêu chí (Job Alerts)
CREATE TABLE Candidate_JobAlerts (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CandidateId INT NOT NULL,
    AlertName NVARCHAR(100) NOT NULL,
    Keywords NVARCHAR(255),
    CategoryId INT,
    LocationId INT,
    SalaryMin DECIMAL(18,2),
    SalaryMax DECIMAL(18,2),
    JobType VARCHAR(50) CHECK (JobType IN ('FULL_TIME', 'PART_TIME', 'REMOTE') OR JobType IS NULL),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(Id),
    FOREIGN KEY (CategoryId) REFERENCES Categories(Id),
    FOREIGN KEY (LocationId) REFERENCES Locations(Id)
);

-- Bảng đánh giá và nhận xét công ty từ ứng viên đã ứng tuyển
CREATE TABLE Company_Reviews (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CandidateId INT NOT NULL,
    CompanyId INT NOT NULL,
    Rating TINYINT NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    Title NVARCHAR(255),
    Content NVARCHAR(MAX),
    IsAnonymous BIT NOT NULL DEFAULT 0,
    Status VARCHAR(20) NOT NULL DEFAULT 'VISIBLE' CHECK (Status IN ('VISIBLE', 'HIDDEN')),
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT UQ_Candidate_Company_Review UNIQUE (CandidateId, CompanyId),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(Id),
    FOREIGN KEY (CompanyId) REFERENCES Companies(Id)
);

-- Bảng theo dõi công ty (Follow Companies)
CREATE TABLE Candidate_FollowedCompanies (
    CandidateId INT NOT NULL,
    CompanyId INT NOT NULL,
    FollowedAt DATETIME NOT NULL DEFAULT GETDATE(),
    PRIMARY KEY (CandidateId, CompanyId),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(Id),
    FOREIGN KEY (CompanyId) REFERENCES Companies(Id)
);

-- Bảng kỳ vọng nghề nghiệp và hồ sơ tìm việc nâng cao
CREATE TABLE Candidate_CareerExpectations (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CandidateId INT NOT NULL UNIQUE,
    DesiredSalaryMin DECIMAL(18,2),
    DesiredSalaryMax DECIMAL(18,2),
    DesiredJobType VARCHAR(50) CHECK (DesiredJobType IN ('FULL_TIME', 'PART_TIME', 'REMOTE', 'ANY') OR DesiredJobType IS NULL),
    DesiredLocationId INT,
    DesiredCategoryId INT,
    Summary NVARCHAR(MAX),
    UpdatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(Id),
    FOREIGN KEY (DesiredLocationId) REFERENCES Locations(Id),
    FOREIGN KEY (DesiredCategoryId) REFERENCES Categories(Id)
);
