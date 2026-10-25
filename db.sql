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
    JobSearchStatus BIT DEFAULT 1,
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