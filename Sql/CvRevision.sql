USE SiracPortfolioDev;
GO
IF COL_LENGTH(N'dbo.Profile', N'Experiences') IS NULL
    ALTER TABLE dbo.Profile ADD Experiences nvarchar(max) NULL, Educations nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.CvDetails', N'ReferenceRecords') IS NULL
    ALTER TABLE dbo.CvDetails ADD ReferenceRecords nvarchar(max) NULL, CertificateRecords nvarchar(max) NULL,
        LinkedIn nvarchar(300) NOT NULL CONSTRAINT DF_CvDetails_LinkedIn DEFAULT (N'https://www.linkedin.com/in/ubeyd-sirac-%C3%B6zt%C3%BCrk-39a1982a5'),
        GitHub nvarchar(300) NOT NULL CONSTRAINT DF_CvDetails_GitHub DEFAULT (N'https://github.com/sir-ozturk'),
        PublishContact bit NOT NULL CONSTRAINT DF_CvDetails_PublishContact DEFAULT (0);
IF COL_LENGTH(N'dbo.CvDetails', N'AdditionalSocialProfiles') IS NULL
    ALTER TABLE dbo.CvDetails ADD AdditionalSocialProfiles nvarchar(max) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.extended_properties WHERE class = 1 AND major_id = OBJECT_ID(N'dbo.Profile') AND minor_id = 0 AND name = N'CvRevisionDefaults')
BEGIN
    BEGIN TRANSACTION;
    UPDATE dbo.CvDetails SET Headline = N'Endüstri Mühendisi'
    WHERE Id = 1 AND Headline = N'Endüstri Mühendisliği · Yazılım Geliştirme';
    UPDATE dbo.CvDetails SET Hobbies = CONCAT(N'Kitap okuma', NCHAR(10), N'Futbol')
    WHERE Id = 1 AND Hobbies = N'';
    EXEC sys.sp_addextendedproperty @name=N'CvRevisionDefaults', @value=1,
        @level0type=N'SCHEMA', @level0name=N'dbo', @level1type=N'TABLE', @level1name=N'Profile';
    COMMIT TRANSACTION;
END;
UPDATE dbo.Profile
SET Skills = CONCAT(
    N'C#, ASP.NET ve SQL Server ile şirket içi web uygulamaları geliştirme', NCHAR(10),
    N'HTML, CSS ve JavaScript ile kullanıcı arayüzü geliştirme', NCHAR(10),
    N'Git ve GitHub ile sürüm kontrolü', NCHAR(10),
    N'İş süreçleri ve kullanıcı ihtiyaçları analizi', NCHAR(10),
    N'Veritabanı ve kullanıcı yetkilendirme süreçleri', NCHAR(10),
    N'Üretim, kalite ve sevkiyat takibi', NCHAR(10),
    N'Operasyonel raporlama ve departmanlar arası koordinasyon')
WHERE Id = 1 AND REPLACE(REPLACE(Skills, NCHAR(13), N''), NCHAR(10), N'') = CONCAT(N'C# · ASP.NET · SQL Server', N'HTML · CSS · JavaScript', N'Git · GitHub');
GO
CREATE OR ALTER PROCEDURE dbo.Profile_GetRevision
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.Name, p.Introduction, p.About, p.Experience, p.Education, p.Skills,
        p.Experiences, p.Educations, COALESCE(c.ExperienceDescriptions, N''), c.CertificateRecords
    FROM dbo.Profile p LEFT JOIN dbo.CvDetails c ON c.Id = p.Id WHERE p.Id = 1;
END;
GO
CREATE OR ALTER PROCEDURE dbo.Profile_SaveRevision
    @Name nvarchar(100), @Introduction nvarchar(600), @About nvarchar(2000),
    @Experiences nvarchar(max), @Educations nvarchar(max), @Skills nvarchar(1000), @Certificates nvarchar(max) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    UPDATE dbo.Profile
    SET Name = @Name, Introduction = @Introduction, About = @About,
        Experiences = @Experiences, Educations = @Educations, Skills = @Skills
    WHERE Id = 1;
    IF @Certificates IS NOT NULL
        UPDATE dbo.CvDetails SET CertificateRecords = @Certificates WHERE Id = 1;
    COMMIT;
END;
GO
CREATE OR ALTER PROCEDURE dbo.CvDetails_GetRevision
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Headline, Phone, Email, Location, Languages, Hobbies, ReferenceRecords,
        CertificateRecords, LinkedIn, Photo, GitHub, PublishContact, AdditionalSocialProfiles
    FROM dbo.CvDetails WHERE Id = 1;
END;
GO
CREATE OR ALTER PROCEDURE dbo.CvSocialLinks_Get
AS
BEGIN
    SET NOCOUNT ON;
    SELECT LinkedIn, GitHub, AdditionalSocialProfiles FROM dbo.CvDetails WHERE Id = 1;
END;
GO
CREATE OR ALTER PROCEDURE dbo.CvDetails_SaveRevision
    @Headline nvarchar(100), @Phone nvarchar(40), @Email nvarchar(100), @Location nvarchar(100),
    @Languages nvarchar(700), @Hobbies nvarchar(700), @References nvarchar(max),
    @Certificates nvarchar(max), @LinkedIn nvarchar(300), @GitHub nvarchar(300), @PublishContact bit,
    @Photo varbinary(max), @RemovePhoto bit, @AdditionalSocialProfiles nvarchar(max) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.CvDetails
    SET Headline = @Headline, Phone = @Phone, Email = @Email, Location = @Location,
        Languages = @Languages, Hobbies = @Hobbies, ReferenceRecords = @References,
        CertificateRecords = COALESCE(@Certificates, CertificateRecords), LinkedIn = @LinkedIn, GitHub = @GitHub,
        PublishContact = @PublishContact,
        AdditionalSocialProfiles = COALESCE(@AdditionalSocialProfiles, AdditionalSocialProfiles),
        Photo = CASE WHEN @RemovePhoto = 1 THEN NULL ELSE COALESCE(@Photo, Photo) END
    WHERE Id = 1;
END;
GO
