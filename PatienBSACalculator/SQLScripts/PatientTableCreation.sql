
-- Create Patient table
CREATE TABLE [dbo].[Patient] (
    [PatientId] INT PRIMARY KEY IDENTITY(1,1),
    [HeightCm] DECIMAL(10, 2) NOT NULL,
    [WeightKg] DECIMAL(10, 2) NOT NULL,
    [Gender] NVARCHAR(50) NULL,
    [Age] INT NOT NULL,
    [BsaFormulaType] NVARCHAR(100) NULL,
    [BSA] DECIMAL(10, 4) NOT NULL,
    [PatientName] NVARCHAR(255) NULL,
    [SiteID] INT NOT NULL DEFAULT 0,
    [CreatedDate] DATETIME DEFAULT GETDATE()
);

-- Create index on SiteID for better query performance
CREATE INDEX [IX_Patient_SiteID] ON [dbo].[Patient] ([SiteID]);

-- Create index on PatientName for search optimization
CREATE INDEX [IX_Patient_PatientName] ON [dbo].[Patient] ([PatientName]);
