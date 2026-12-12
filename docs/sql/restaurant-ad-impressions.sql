-- Run once on the Menro SQL Server database before deploying the new API.
-- Safe to rerun or to skip if the local EF migration already created the table.
IF OBJECT_ID(N'dbo.RestaurantAdImpressions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RestaurantAdImpressions (
        AdId int NOT NULL,
        AccountKey varchar(64) NOT NULL,
        LastCountedUtc datetime2 NOT NULL,
        CONSTRAINT PK_RestaurantAdImpressions PRIMARY KEY (AdId, AccountKey),
        CONSTRAINT FK_RestaurantAdImpressions_RestaurantAds_AdId
            FOREIGN KEY (AdId) REFERENCES dbo.RestaurantAds (Id) ON DELETE CASCADE
    );
END;
