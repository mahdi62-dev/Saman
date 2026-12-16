using System.Data;
using System.Data.SqlClient;
using DAL;

namespace Saman.BLL.Payroll;

/// <summary>
/// قواعد مشمولیت بیمه و مالیات اقلام حقوق (جدول dbo.SalaryItemRule در SamanERP)
/// هر ردیف = یک تصمیم برای یک جزء، یک موضوع (1=بیمه، 2=مالیات)، یک نوع قرارداد حکم.
/// بدون ردیف فعال برای یک نوع قرارداد = دقیقاً رفتار فرمول فعلی.
/// </summary>
public class SalaryItemRule
{
    /// <summary>لیست نوع قراردادهای حکم (از ADR)</summary>
    public DataTable ContractTypeLoad()
    {
        var TSQL = "SELECT ID, Name FROM vADR WHERE ADName='ContractType' ORDER BY ID";

        var com = new SqlCommand();

        var dalData = new Data();
        return dalData.GetDataTableByText(cSet.cnStringERP, com, TSQL);
    }

    /// <summary>ردیف‌های قواعد یک نوع قرارداد</summary>
    public DataTable SalaryItemRuleLoad(object ContractType)
    {
        var TSQL = "SELECT * FROM vSalaryItemRule WHERE ContractType=@ContractType ORDER BY RuleSubject, ComponentKey";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@ContractType", ContractType);

        var dalData = new Data();
        return dalData.GetDataTableByText(cSet.cnStringERP, com, TSQL);
    }

    /// <summary>ذخیره یک ردیف قاعده</summary>
    public void SalaryItemRuleSave(object RuleID, object IsInclude, object StartDate, object EndDate, object IsActive, object Explain, object UserPersID)
    {
        var TSQL = @"UPDATE dbo.SalaryItemRule
                     SET IsInclude=@IsInclude, StartDate=@StartDate, EndDate=@EndDate,
                         IsActive=@IsActive, Explain=@Explain, UserPersID=@UserPersID
                     WHERE RuleID=@RuleID";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@RuleID", RuleID);
        com.Parameters.AddWithValue("@IsInclude", IsInclude);
        com.Parameters.AddWithValue("@StartDate", StartDate);
        com.Parameters.AddWithValue("@EndDate", EndDate);
        com.Parameters.AddWithValue("@IsActive", IsActive);
        com.Parameters.AddWithValue("@Explain", Explain);
        com.Parameters.AddWithValue("@UserPersID", UserPersID);

        var dalData = new Data();
        dalData.ExecuteNonQueryByText(cSet.cnStringERP, com, TSQL);
    }

    /// <summary>
    /// ساخت ردیف‌های پایه (فرمول فعلی) برای نوع قراردادی که هنوز ردیف ندارد.
    /// idempotent: ردیف تکراری ساخته نمی‌شود.
    /// </summary>
    public void SalaryItemRuleEnsureBaseline(object ContractType, object UserPersID)
    {
        var TSQL = @"INSERT INTO dbo.SalaryItemRule
                       (ComponentKey, ContractType, RuleSubject, IsInclude, StartDate, EndDate, IsActive, Explain, UserPersID, ActionDate)
                     SELECT v.ComponentKey, @ContractType, v.RuleSubject, v.IsInclude, N'1405/09/01', NULL, v.IsActive, v.Explain, @UserPersID, NULL
                     FROM (VALUES
                        (N'SalaryCalc', 1, 1, 1, N'پایه فرمول فعلی - حقوق پایه مشمول بیمه'),
                        (N'Bon',        1, 1, 1, N'پایه فرمول فعلی - بن مشمول بیمه'),
                        (N'Housing',    1, 1, 1, N'پایه فرمول فعلی - مسکن مشمول بیمه'),
                        (N'Married',    1, 1, 1, N'پایه فرمول فعلی - تأهل مشمول بیمه'),
                        (N'Years',      1, 1, 1, N'پایه فرمول فعلی - سنوات مشمول بیمه'),
                        (N'Child',      1, 1, 0, N'نمونه - غیرفعال: فعال‌سازی، رفتار میراثی بیمه فرزند را تغییر می‌دهد'),
                        (N'SalaryCalc',    2, 1, 1, N'پایه فرمول فعلی - حقوق پایه مشمول مالیات'),
                        (N'Bon',           2, 1, 1, N'پایه فرمول فعلی - بن مشمول مالیات'),
                        (N'Housing',       2, 1, 1, N'پایه فرمول فعلی - مسکن مشمول مالیات'),
                        (N'Married',       2, 1, 1, N'پایه فرمول فعلی - تأهل مشمول مالیات'),
                        (N'Years',         2, 1, 1, N'پایه فرمول فعلی - سنوات مشمول مالیات'),
                        (N'Child',         2, 1, 1, N'پایه فرمول فعلی - فرزند (کل مبلغ) مشمول مالیات'),
                        (N'FoodAllowance', 2, 1, 1, N'پایه فرمول فعلی - کمک‌هزینه/خواربار مشمول مالیات'),
                        (N'Transport',     2, 1, 1, N'پایه فرمول فعلی - ایاب‌وذهاب مشمول مالیات'),
                        (N'Scrub',        2, 1, 1, N'پایه فرمول فعلی - اسکراب مشمول مالیات'),
                        (N'Circular',     2, 1, 1, N'پایه فرمول فعلی - چرخشی مشمول مالیات'),
                        (N'Tech',         2, 1, 1, N'پایه فرمول فعلی - تکنیک/فنی مشمول مالیات'),
                        (N'HardWork',     2, 1, 1, N'پایه فرمول فعلی - سختی کار مشمول مالیات'),
                        (N'ExtraTime',    2, 1, 1, N'پایه فرمول فعلی - اضافه‌کار مشمول مالیات'),
                        (N'Percase',      2, 1, 1, N'پایه فرمول فعلی - پرکیس مشمول مالیات'),
                        (N'Anes',         2, 1, 1, N'پایه فرمول فعلی - بیهوشی مشمول مالیات'),
                        (N'Recovery',     2, 1, 1, N'پایه فرمول فعلی - ریکاوری مشمول مالیات'),
                        (N'Nurse1',       2, 1, 1, N'پایه فرمول فعلی - پرستاری 1 مشمول مالیات'),
                        (N'Nurse2',       2, 1, 1, N'پایه فرمول فعلی - پرستاری 2 مشمول مالیات'),
                        (N'Nurse3',       2, 1, 1, N'پایه فرمول فعلی - پرستاری 3 مشمول مالیات'),
                        (N'Response',     2, 1, 1, N'پایه فرمول فعلی - ریسپانس مشمول مالیات'),
                        (N'OtherBenefit', 2, 1, 1, N'پایه فرمول فعلی - سایر مزایا مشمول مالیات')
                     ) v(ComponentKey, RuleSubject, IsInclude, IsActive, Explain)
                     WHERE NOT EXISTS (
                        SELECT 1 FROM dbo.SalaryItemRule r
                        WHERE r.ComponentKey = v.ComponentKey
                          AND r.RuleSubject  = v.RuleSubject
                          AND r.ContractType = @ContractType
                          AND LTRIM(RTRIM(r.StartDate)) = N'1405/09/01')";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@ContractType", ContractType);
        com.Parameters.AddWithValue("@UserPersID", UserPersID);

        var dalData = new Data();
        dalData.ExecuteNonQueryByText(cSet.cnStringERP, com, TSQL);
    }
}
