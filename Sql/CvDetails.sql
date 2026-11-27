USE SiracPortfolioDev;
GO
IF OBJECT_ID(N'dbo.CvDetails', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CvDetails (
        Id int PRIMARY KEY CHECK (Id = 1),
        Headline nvarchar(100) NOT NULL, Phone nvarchar(40) NOT NULL, Email nvarchar(100) NOT NULL,
        Location nvarchar(100) NOT NULL, Languages nvarchar(700) NOT NULL, Hobbies nvarchar(700) NOT NULL,
        ReferenceEntries nvarchar(1500) NOT NULL, Certificates nvarchar(1500) NOT NULL,
        ExperienceDescriptions nvarchar(2000) NOT NULL, Photo varbinary(max) NULL
    );
    INSERT dbo.CvDetails
        (Id, Headline, Phone, Email, Location, Languages, Hobbies, ReferenceEntries, Certificates, ExperienceDescriptions)
    VALUES (1, N'Endüstri Mühendisliği · Yazılım Geliştirme', N'', N'', N'',
        N'İngilizce | Sınırlı mesleki yeterlilik', N'', N'', N'',
        CONCAT(
            N'Yazılım Geliştirici | Şirket içi iş süreçlerini analiz ediyor, C#, ASP.NET ve SQL Server ile web uygulamaları geliştiriyorum. Veritabanı, kullanıcı arayüzü ve yetki yönetimi üzerinde çalışıyorum.', NCHAR(10),
            N'İdari İşler ve Operasyon Takibi | Personel ve ön muhasebe süreçlerini takip ettim. Operasyonel verilerin raporlanmasına ve üretim, kalite ve sevkiyat ekipleri arasındaki koordinasyona katkı sağladım.', NCHAR(10),
            N'Üretim, Kalite ve Süreç Takibi | Üretimden sevkiyata uzanan iş akışlarını ve kalite kontrol süreçlerini takip ettim. Tespit edilen uygunsuzlukların ilgili birimlere iletilmesine ve süreç raporlamasına destek oldum.'));
END;
GO
CREATE OR ALTER PROCEDURE dbo.CvDetails_Get
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Headline, Phone, Email, Location, Languages, Hobbies, ReferenceEntries,
        Certificates, ExperienceDescriptions, Photo
    FROM dbo.CvDetails WHERE Id = 1;
END;
GO
CREATE OR ALTER PROCEDURE dbo.CvDetails_Save
    @Headline nvarchar(100), @Phone nvarchar(40), @Email nvarchar(100), @Location nvarchar(100),
    @Languages nvarchar(700), @Hobbies nvarchar(700), @References nvarchar(1500),
    @Certificates nvarchar(1500), @ExperienceDescriptions nvarchar(2000),
    @Photo varbinary(max), @RemovePhoto bit
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.CvDetails
    SET Headline = @Headline, Phone = @Phone, Email = @Email, Location = @Location,
        Languages = @Languages, Hobbies = @Hobbies, ReferenceEntries = @References,
        Certificates = @Certificates, ExperienceDescriptions = @ExperienceDescriptions,
        Photo = CASE WHEN @RemovePhoto = 1 THEN NULL ELSE COALESCE(@Photo, Photo) END
    WHERE Id = 1;
END;
GO
