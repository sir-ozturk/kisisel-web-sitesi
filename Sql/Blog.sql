USE SiracPortfolioDev;
GO
IF OBJECT_ID(N'dbo.BlogPosts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BlogPosts (
        Id int IDENTITY PRIMARY KEY,
        Title nvarchar(200) NOT NULL,
        Body nvarchar(max) NOT NULL,
        IsPublished bit NOT NULL,
        PublishedAt datetime2(0) NULL
    );
END;
GO
CREATE OR ALTER PROCEDURE dbo.BlogPosts_Delete
    @Id int
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.BlogPosts WHERE Id = @Id;
    SELECT @@ROWCOUNT;
END;
GO
CREATE OR ALTER PROCEDURE dbo.BlogPosts_Read
    @Id int = NULL, @PublishedOnly bit = 1, @Limit int = 2147483647
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Limit) Id, Title, Body, IsPublished, PublishedAt
    FROM dbo.BlogPosts
    WHERE (@Id IS NULL OR Id = @Id) AND (@PublishedOnly = 0 OR IsPublished = 1)
    ORDER BY PublishedAt DESC, Id DESC;
END;
GO
CREATE OR ALTER PROCEDURE dbo.BlogPosts_Save
    @Id int = NULL, @Title nvarchar(200), @Body nvarchar(max), @IsPublished bit
AS
BEGIN
    SET NOCOUNT ON;
    IF @Id IS NULL
    BEGIN
        INSERT dbo.BlogPosts (Title, Body, IsPublished, PublishedAt)
        OUTPUT inserted.Id
        VALUES (@Title, @Body, @IsPublished, CASE WHEN @IsPublished = 1 THEN SYSUTCDATETIME() END);
    END
    ELSE
    BEGIN
        UPDATE dbo.BlogPosts
        SET Title = @Title, Body = @Body, IsPublished = @IsPublished,
            PublishedAt = COALESCE(PublishedAt, CASE WHEN @IsPublished = 1 THEN SYSUTCDATETIME() END)
        OUTPUT inserted.Id
        WHERE Id = @Id;
    END;
END;
GO
