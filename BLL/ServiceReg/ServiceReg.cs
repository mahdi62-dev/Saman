using System.Data;
using System.Data.SqlClient;
using DAL;

namespace Saman.BLL.ServiceReg;

public class ServiceReg
{
    public bool HasSubsidySupport()
    {
        const string query = @"
SELECT CASE WHEN
    (SELECT COUNT(DISTINCT c.name)
     FROM SamanHIS.sys.columns c
     JOIN SamanHIS.sys.objects o ON o.object_id=c.object_id
     JOIN SamanHIS.sys.schemas s ON s.schema_id=o.schema_id
     WHERE s.name=N'dbo' AND o.name=N'vServiceReg'
       AND c.name IN (N'SubsidyCalculatedAmount',N'SubsidyPayStatus',N'SubsidyOverrideAmount'))=3
AND (SELECT COUNT(DISTINCT c.name)
     FROM SamanHIS.sys.columns c
     JOIN SamanHIS.sys.objects o ON o.object_id=c.object_id
     JOIN SamanHIS.sys.schemas s ON s.schema_id=o.schema_id
     WHERE s.name=N'dbo' AND o.name=N'ServiceReg'
       AND c.name IN (N'SubsidyCalculatedAmount',N'SubsidyOverrideAmount',N'SubsidyPayStatus',N'SubsidyEligibleAtRegistration',N'SubsidyInsuranceAtRegistration'))=5
AND EXISTS (SELECT 1 FROM SamanHIS.sys.columns c
            JOIN SamanHIS.sys.objects o ON o.object_id=c.object_id
            JOIN SamanHIS.sys.schemas s ON s.schema_id=o.schema_id
            WHERE s.name=N'dbo' AND o.name=N'Insurance' AND c.name=N'IsCurrencySubsidyEligible')
AND EXISTS (SELECT 1 FROM SamanHIS.sys.objects o
            JOIN SamanHIS.sys.schemas s ON s.schema_id=o.schema_id
            WHERE s.name=N'dbo' AND o.name=N'fntServiceSubsidy' AND o.type=N'FN')
AND EXISTS (SELECT 1 FROM SamanHIS.sys.objects o
            JOIN SamanHIS.sys.schemas s ON s.schema_id=o.schema_id
            WHERE s.name=N'dbo' AND o.name=N'spSubsidyServiceEditTest' AND o.type=N'P')
THEN 1 ELSE 0 END AS IsSupported";
        var schema = new Data().GetDataTableByText(cSet.cnStringA, new SqlCommand(), query);
        return schema.Rows.Count > 0 && System.Convert.ToInt32(schema.Rows[0]["IsSupported"]) == 1;
    }

    private string GetSubsidySelectFields()
    {
        if (HasSubsidySupport())
            return @",
sr.SubsidyCalculatedAmount AS SubsidyAmount,
sr.SubsidyPayStatus,
CAST(CASE WHEN ISNULL(sr.SubsidyPayStatus,0)=2 THEN 0
          WHEN ISNULL(sr.SubsidyPayStatus,0)=3 THEN ISNULL(sr.SubsidyOverrideAmount,0)
          ELSE ISNULL(sr.SubsidyCalculatedAmount,0) END AS int) AS SubsidyApproved";

        return @",
CAST(NULL AS int) AS SubsidyAmount,
CAST(0 AS tinyint) AS SubsidyPayStatus,
CAST(0 AS int) AS SubsidyApproved";
    }

    // پیش‌نمایش فقط خواندنی؛ محاسبه نهایی هنگام ذخیره در SQL تکرار می‌شود.
    public int SubsidyPreview(int encID, int pageID, int serviceID, double num)
    {
        if (!HasSubsidySupport()) return 0;

        const string query = @"
DECLARE @CalcDate nchar(16), @InsID int=0, @priorMin int, @priorMax int,
        @insMin int, @insMax int, @eligible bit=0;
SELECT @CalcDate = p.Date FROM dbo.Page p WHERE p.PageID=@PageID AND p.EncID=@EncID;
IF @CalcDate IS NULL SET @CalcDate=dbo.SCurdatetime();
SELECT @InsID=ISNULL(Insurance,0) FROM dbo.EncInsurance WHERE EncID=@EncID;
SELECT @priorMin=MIN(CAST(sr.SubsidyEligibleAtRegistration AS int)),
       @priorMax=MAX(CAST(sr.SubsidyEligibleAtRegistration AS int)),
       @insMin=MIN(sr.SubsidyInsuranceAtRegistration), @insMax=MAX(sr.SubsidyInsuranceAtRegistration)
FROM dbo.ServiceReg sr JOIN dbo.Page p ON p.PageID=sr.PageID
WHERE p.EncID=@EncID AND sr.SubsidyEligibleAtRegistration IS NOT NULL;
IF @priorMin<>@priorMax OR @insMin<>@insMax OR
   (@priorMin IS NOT NULL AND (@insMin IS NULL OR @insMin<>@InsID))
 THROW 51026, N'سابقه شمول یا بیمه خدمات این پذیرش ناسازگار است؛ بررسی لازم است.', 1;
IF @priorMin IS NOT NULL SET @eligible=CAST(@priorMin AS bit);
ELSE IF EXISTS (SELECT 1 FROM dbo.EncInsurance ei INNER JOIN dbo.Insurance ins ON ins.InsuranceID=ei.Insurance
                WHERE ei.EncID=@EncID AND ei.Insurance>1 AND ins.IsCurrencySubsidyEligible=1)
 SET @eligible=1;
SELECT ISNULL(CASE WHEN @eligible=1 AND EXISTS(SELECT 1 FROM dbo.Insurance WHERE InsuranceID=@InsID AND InsuranceID>1)
 THEN dbo.fntServiceSubsidy(s.ServiceID,s.ServiceCategory,@Num,@CalcDate)
 ELSE CAST(0 AS bigint) END,0) AS SubsidyAmount
FROM dbo.Service s WHERE s.ServiceID=@ServiceID";
        var cmd = new SqlCommand();
        cmd.Parameters.Add("@EncID", SqlDbType.Int).Value = encID;
        cmd.Parameters.Add("@PageID", SqlDbType.Int).Value = pageID;
        cmd.Parameters.Add("@ServiceID", SqlDbType.Int).Value = serviceID;
        cmd.Parameters.Add("@Num", SqlDbType.Float).Value = num;
        var table = new Data().GetDataTableByText(cSet.cnStringA, cmd, query);
        if (table.Rows.Count != 1) throw new System.InvalidOperationException("خدمت برای محاسبه یارانه یافت نشد.");
        return System.Convert.ToInt32(table.Rows[0]["SubsidyAmount"]);
    }

    public void SubsidySave(int encID, int pageID, int persID, string changesXml)
    {
        if (!HasSubsidySupport())
            throw new System.InvalidOperationException("قابلیت یارانه در دیتابیس فعلی فعال نیست.");

        var cmd = new SqlCommand();
        cmd.Parameters.Add("@EncID", SqlDbType.Int).Value = encID;
        cmd.Parameters.Add("@PageID", SqlDbType.Int).Value = pageID;
        cmd.Parameters.Add("@PersID", SqlDbType.Int).Value = persID;
        cmd.Parameters.Add("@Changes", SqlDbType.Xml).Value = changesXml;
        new Data().ExecuteNonQueryBySP(cSet.cnStringA, cmd, "spSubsidyServiceEditTest");
    }

    public void ServiceRegSave
    (int CRUD, int EncID, int PageID, object StorageID, object StoragePeriodID, object DrID, object SRID,
        object ServiceID,
        object Num, object ServiceCategory, int TotalAmountManual, int UserPersID)
    {
        var com = new SqlCommand();
        com.Parameters.Add("@CRUD", CRUD);
        com.Parameters.Add("@EncID", EncID);
        com.Parameters.Add("@PageID", PageID);
        com.Parameters.Add("@StorageID", StorageID);
        com.Parameters.Add("@StoragePeriodID", StoragePeriodID);
        com.Parameters.Add("@DrID", DrID);
        com.Parameters.Add("@SRID", SRID);
        com.Parameters.Add("@ServiceID", ServiceID);
        com.Parameters.Add("@Num", Num);
        com.Parameters.Add("@ServiceCategory", ServiceCategory);
        com.Parameters.Add("@TotalAmountManual", TotalAmountManual);
        com.Parameters.AddWithValue("@UserPersID", UserPersID);


        var dalData = new Data();
        dalData.ExecuteNonQueryBySP(cSet.cnStringA, com, "spServiceRegSave");
    }

    public DataTable ServiceRegLoad(int pageID)
    {
        var query = @"
SELECT
ROW_NUMBER() OVER (PARTITION BY PageID ORDER BY SRID) AS RecNO
,2 as 'CRUD'
,[SRID]
,sr.DrID
,dr.Name AS DrName
,[PageID]
,[ServiceID]
,[ServiceCategory]
,Price
,[Num]
,[ServiceCode]
,[ServiceName]
,[TotalAmount]
,[ProAmount]
,[TechAmount]
,[PatientAmount]
,[DiscountAmount]
,[ResultAmount]
,IsManualPrice
" + GetSubsidySelectFields() + @"
FROM SamanHIS.[dbo].[vServiceReg] sr
INNER JOIN vDr dr on Dr.DrID=sr.DrID

WHERE PageID=@PageID AND sr.ServiceCategory not in (31,32,33,34)
";

        var com = new SqlCommand();
        com.Parameters.AddRange(new[]
        {
            new SqlParameter("@PageID", pageID)
        });
        var dalData = new Data();
        return dalData.GetDataTableByText(cSet.cnStringA, com, query);
    }

    public DataTable ServiceRegWithoutDrugLoad(int pageID)
    {
        var query = @"
SELECT
ROW_NUMBER() OVER (PARTITION BY PageID ORDER BY SRID) AS RecNO
,2 as 'CRUD'
,[SRID]
,sr.DrID
,dr.Name AS DrName
,[PageID]
,[ServiceID]
,[ServiceCategory]
--,Price
,[Num]
,[TotalPrice]
,[ServiceCode]
,[ServiceName]
,[TotalAmount]
,[ProAmount]
,[TechAmount]
,[PatientAmount]
,[DiscountAmount]
,[ResultAmount]
,IsManualPrice
" + GetSubsidySelectFields() + @"
FROM SamanHIS.[dbo].[vServiceReg] sr
INNER JOIN vDr dr on Dr.DrID=sr.DrID

WHERE PageID=@PageID AND sr.ServiceCategory not in (31,32,33,34) AND sr.ServiceType<>2
";

        var com = new SqlCommand();
        com.Parameters.AddRange(new[]
        {
            new SqlParameter("@PageID", pageID)
        });
        var dalData = new Data();
        return dalData.GetDataTableByText(cSet.cnStringA, com, query);
    }

    public DataTable ServiceRegDrugLoad(int PageID)
    {
        var query = @"
SELECT
ROW_NUMBER() OVER (PARTITION BY PageID ORDER BY SRID) AS RecNO
,2 as 'CRUD'
,[SRID]
,sr.DrID
,dr.Name AS DrName
,[PageID]
,[ServiceID]
,ServiceCategory
,Price
,[Num]
,[ServiceCode]
,[ServiceName]
,[TotalAmount]
,[ProAmount]
,[TechAmount]
,[PatientAmount]
,[DiscountAmount]
,[ResultAmount]
,IsManualPrice

FROM SamanHIS.[dbo].[vServiceReg] sr
INNER JOIN vDr dr on Dr.DrID=sr.DrID

WHERE PageID=@PageID AND sr.ServiceType=2
";

        var com = new SqlCommand();
        com.Parameters.Add("@PageID", PageID);

        var dalData = new Data();
        return dalData.GetDataTableByText(cSet.cnStringA, com, query);
    }


    public DataTable ServicePakageItemLoad(int ServicePackageID)
    {
        var query = @"
SELECT [PackageID],[ServiceCode],[ServiceNum]
FROM [SamanHIS].[dbo].[ServicePackageItem]
WHERE PackageID = @PackageID
";

        var com = new SqlCommand();
        com.Parameters.AddRange(new[]
        {
            new SqlParameter("@PackageID", ServicePackageID)
        });
        var dalData = new Data();
        return dalData.GetDataTableByText(cSet.cnStringA, com, query);
    }
}
