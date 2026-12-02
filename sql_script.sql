IF DB_ID('Lab10ArtGalleryDB') IS NULL
BEGIN
    CREATE DATABASE Lab10ArtGalleryDB;
END
GO

USE Lab10ArtGalleryDB;
GO

IF OBJECT_ID('dbo.Artworks', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Artworks]
    (
        [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
        [Title] NVARCHAR(100) NOT NULL,
        [ArtistName] NVARCHAR(100) NOT NULL,
        [Medium] NVARCHAR(50) NOT NULL,
        [Description] NVARCHAR(500) NULL,
        [Price] DECIMAL(10, 2) NOT NULL,
        [Status] NVARCHAR(30) NOT NULL,
        [ImageUrl] NVARCHAR(260) NULL
    );
END
GO
