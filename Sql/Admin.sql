USE SiracPortfolioDev;
GO
IF COL_LENGTH(N'dbo.Projects', N'IncludeInCv') IS NULL
    ALTER TABLE dbo.Projects ADD IncludeInCv bit NOT NULL
        CONSTRAINT DF_Projects_IncludeInCv DEFAULT (0);
IF COL_LENGTH(N'dbo.Projects', N'CvSummary') IS NULL
    ALTER TABLE dbo.Projects ADD CvSummary nvarchar(500) NULL;
GO
IF OBJECT_ID(N'dbo.Profile', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Profile (
        Id int PRIMARY KEY CHECK (Id = 1),
        Name nvarchar(100) NOT NULL,
        Introduction nvarchar(600) NOT NULL,
        About nvarchar(2000) NOT NULL,
        Experience nvarchar(2000) NOT NULL,
        Education nvarchar(1500) NOT NULL,
        Skills nvarchar(1000) NOT NULL
    );

    INSERT dbo.Profile (Id, Name, Introduction, About, Experience, Education, Skills)
    VALUES (1, N'Ubeyd Sirac Öztürk',
        N'İstanbul Gelişim Üniversitesi’nde Endüstri Mühendisliği okuyorum. Neden Tekstil’de üretim, kalite ve operasyon takibinde edindiğim saha deneyiminden yararlanarak şirket içi iş süreçleri için web uygulamaları geliştiriyorum.',
        N'Neden Tekstil’de önce üretimden sevkiyata uzanan iş akışlarını ve kalite süreçlerini takip ettim. Ardından idari işler ve operasyon takibi görevinde farklı departmanlarla çalıştım. Bugün bu deneyimden yararlanarak ekiplerin ihtiyaçlarını analiz ediyor, C#, ASP.NET ve SQL Server ile şirket içi web uygulamaları geliştiriyorum.',
        CONCAT(N'Yazılım Geliştirici · Neden Tekstil · Haziran 2026 – devam ediyor', NCHAR(10),
            N'İdari İşler ve Operasyon Takibi · Neden Tekstil · Ekim 2024 – Haziran 2026', NCHAR(10),
            N'Üretim, Kalite ve Süreç Takibi · Neden Tekstil · Temmuz 2023 – Ekim 2024'),
        N'Endüstri Mühendisliği · İstanbul Gelişim Üniversitesi · 2023–2027',
        CONCAT(N'C# · ASP.NET · SQL Server', NCHAR(10), N'HTML · CSS · JavaScript', NCHAR(10), N'Git · GitHub'));
END;
GO
CREATE OR ALTER PROCEDURE dbo.Profile_Get
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Name, Introduction, About, Experience, Education, Skills
    FROM dbo.Profile WHERE Id = 1;
END;
GO
CREATE OR ALTER PROCEDURE dbo.Profile_Save
    @Name nvarchar(100), @Introduction nvarchar(600), @About nvarchar(2000),
    @Experience nvarchar(2000), @Education nvarchar(1500), @Skills nvarchar(1000)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Profile
    SET Name = @Name, Introduction = @Introduction, About = @About,
        Experience = @Experience, Education = @Education, Skills = @Skills
    WHERE Id = 1;
END;
GO
CREATE OR ALTER PROCEDURE dbo.Projects_GetForAdmin
    @Slug nvarchar(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Slug, Title, DetailTitle, Status, Summary, Description, ResultHeading, Result,
        RepositoryUrl, IsPublished, SortOrder, IncludeInCv, CvSummary
    FROM dbo.Projects
    WHERE @Slug IS NULL OR Slug = @Slug
    ORDER BY SortOrder, Slug;
END;
GO
CREATE OR ALTER PROCEDURE dbo.Projects_Save
    @Slug nvarchar(100), @Title nvarchar(200), @DetailTitle nvarchar(300), @Status nvarchar(80),
    @Summary nvarchar(500), @Description nvarchar(1500), @ResultHeading nvarchar(100),
    @Result nvarchar(1500), @RepositoryUrl nvarchar(300), @IsPublished bit, @SortOrder int, @Create bit,
    @IncludeInCv bit = 0, @CvSummary nvarchar(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Create = 1
    BEGIN
        INSERT dbo.Projects (Slug, Title, DetailTitle, Status, Summary, Description,
            ResultHeading, Result, RepositoryUrl, IsPublished, SortOrder, IncludeInCv, CvSummary)
        VALUES (@Slug, @Title, @DetailTitle, @Status, @Summary, @Description,
            @ResultHeading, @Result, @RepositoryUrl, @IsPublished, @SortOrder, @IncludeInCv, @CvSummary);
        SELECT 1;
    END
    ELSE
    BEGIN
        UPDATE dbo.Projects
        SET Title = @Title, DetailTitle = @DetailTitle, Status = @Status, Summary = @Summary,
            Description = @Description, ResultHeading = @ResultHeading, Result = @Result,
            RepositoryUrl = @RepositoryUrl, IsPublished = @IsPublished, SortOrder = @SortOrder,
            IncludeInCv = @IncludeInCv, CvSummary = @CvSummary
        WHERE Slug = @Slug;
        SELECT @@ROWCOUNT;
    END;
END;
GO
CREATE OR ALTER PROCEDURE dbo.Projects_GetForCv
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Title, COALESCE(NULLIF(CvSummary, N''), Summary), RepositoryUrl
    FROM dbo.Projects
    WHERE IsPublished = 1 AND IncludeInCv = 1
    ORDER BY SortOrder, Slug;
END;
GO
