IF DB_ID(N'SiracPortfolioDev') IS NULL
    CREATE DATABASE SiracPortfolioDev;
GO
USE SiracPortfolioDev;
GO
IF OBJECT_ID(N'dbo.Projects', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Projects (
        Slug nvarchar(100) PRIMARY KEY,
        Title nvarchar(200) NOT NULL,
        DetailTitle nvarchar(300) NOT NULL,
        Status nvarchar(80) NOT NULL,
        Summary nvarchar(500) NOT NULL,
        Description nvarchar(1500) NOT NULL,
        ResultHeading nvarchar(100) NOT NULL,
        Result nvarchar(1500) NOT NULL,
        RepositoryUrl nvarchar(300) NOT NULL,
        IsPublished bit NOT NULL,
        SortOrder int NOT NULL
    );

    INSERT dbo.Projects
        (Slug, Title, DetailTitle, Status, Summary, Description, ResultHeading, Result, RepositoryUrl, IsPublished, SortOrder)
    VALUES
        (N'modbus', N'Modbus ile Örme Makinesi Kontrolü', N'Modbus ile Örme Makinesi Kontrolü',
         N'Otomasyon · Saha testinde',
         N'Yazılımını ve saha çalışmalarını yürüttüğüm projede örme makinesini uzaktan durdurmayı saha testinde doğruladım.',
         N'Örme makinelerine uzaktan komut gönderebilmek için Modbus tabanlı bir kontrol altyapısı geliştirdim. Yazılım geliştirmeyi ve saha çalışmalarını başından bu yana ben yürüttüm.',
         N'Saha testi',
         N'İlk işlev olan uzaktan durdurma komutuyla saha testinde makineyi başarıyla durdurdum. İlerleyen aşamalarda aynı altyapıya uzaktan başlatma gibi işlevler eklemeyi planlıyorum.',
         N'https://github.com/sir-ozturk/ModbusProjesi', 1, 1),
        (N'izlenebilirlik', N'Triko Üretiminde Dijital İzlenebilirlik',
         N'Bir Triko İşletmesinde Dijital Ürün Pasaportuna Hazırlık Kapsamında İzlenebilirlik Sürecinin AHP ve TOPSIS Yöntemleriyle Tasarlanması',
         N'Bitirme projesi · Devam ediyor',
         N'Dijital Ürün Pasaportuna hazırlık için triko üretimindeki izlenebilirlik seçeneklerini AHP ve TOPSIS ile değerlendirmeyi planlıyorum.',
         N'Mevcut QR kodlu çuval takibi ve üretim kayıtlarından yola çıkarak çuvaldan bitmiş ürüne kadar izlenebilirliği sağlayacak bir süreç tasarlamayı hedefliyorum. AHP ile değerlendirme kriterlerini ağırlıklandırmayı, TOPSIS ile alternatif süreçleri sıralamayı planlıyorum.',
         N'Güncel durum', N'Literatür taramasını tamamladım, kaynakçayı hazırladım ve ara raporu teslim ettim.',
         N'https://github.com/sir-ozturk/DPP-Knitwear-Traceability-AHP-TOPSIS', 0, 2);
END;
GO

CREATE OR ALTER PROCEDURE dbo.Projects_GetPublished
    @Slug nvarchar(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Slug, Title, DetailTitle, Status, Summary, Description, ResultHeading, Result, RepositoryUrl
    FROM dbo.Projects
    WHERE IsPublished = 1 AND (@Slug IS NULL OR Slug = @Slug)
    ORDER BY SortOrder, Slug;
END;
GO
