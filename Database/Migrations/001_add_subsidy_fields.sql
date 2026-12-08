/*
  Stage 1: add storage for service-level subsidy amounts and the page total.
  Target: SamanHIS
  This migration is additive, repeatable, and does not update existing rows.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF DB_NAME() <> N'SamanHIS'
BEGIN
    RAISERROR(N'This migration must run in the SamanHIS database.', 16, 1);
    RETURN;
END;

IF OBJECT_ID(N'dbo.ServiceReg', N'U') IS NULL OR OBJECT_ID(N'dbo.Page', N'U') IS NULL
BEGIN
    RAISERROR(N'Required SamanHIS tables dbo.ServiceReg and dbo.Page were not found.', 16, 1);
    RETURN;
END;

BEGIN TRANSACTION;

IF COL_LENGTH(N'dbo.ServiceReg', N'SubsidyCalculatedAmount') IS NULL
    ALTER TABLE dbo.ServiceReg ADD SubsidyCalculatedAmount int NULL;

IF COL_LENGTH(N'dbo.ServiceReg', N'SubsidyOverrideAmount') IS NULL
    ALTER TABLE dbo.ServiceReg ADD SubsidyOverrideAmount int NULL;

IF COL_LENGTH(N'dbo.Page', N'SubsidyAmount') IS NULL
    ALTER TABLE dbo.Page ADD SubsidyAmount int NULL;

IF EXISTS
(
    SELECT 1
    FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.ServiceReg')
      AND name IN (N'SubsidyCalculatedAmount', N'SubsidyOverrideAmount')
      AND (system_type_id <> 56 OR is_nullable <> 1)
)
BEGIN
    ROLLBACK TRANSACTION;
    RAISERROR(N'Subsidy columns on dbo.ServiceReg exist with an unexpected type or nullability.', 16, 1);
    RETURN;
END;

IF EXISTS
(
    SELECT 1
    FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.Page')
      AND name = N'SubsidyAmount'
      AND (system_type_id <> 56 OR is_nullable <> 1)
)
BEGIN
    ROLLBACK TRANSACTION;
    RAISERROR(N'SubsidyAmount on dbo.Page exists with an unexpected type or nullability.', 16, 1);
    RETURN;
END;

COMMIT TRANSACTION;

SELECT N'dbo.ServiceReg' AS TableName, name AS ColumnName, TYPE_NAME(system_type_id) AS DataType, is_nullable AS IsNullable
FROM sys.columns
WHERE object_id = OBJECT_ID(N'dbo.ServiceReg')
  AND name IN (N'SubsidyCalculatedAmount', N'SubsidyOverrideAmount')
UNION ALL
SELECT N'dbo.Page', name, TYPE_NAME(system_type_id), is_nullable
FROM sys.columns
WHERE object_id = OBJECT_ID(N'dbo.Page')
  AND name = N'SubsidyAmount';
