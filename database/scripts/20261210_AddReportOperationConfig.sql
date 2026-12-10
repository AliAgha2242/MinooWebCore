/* Optional per-report row operation configuration. Run against DefaultConnection. */
IF COL_LENGTH(N'dbo.ReportDefinitions', N'OperationConfigJson') IS NULL
    ALTER TABLE dbo.ReportDefinitions ADD OperationConfigJson NVARCHAR(MAX) NULL;
GO
