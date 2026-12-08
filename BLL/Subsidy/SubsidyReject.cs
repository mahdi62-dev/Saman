using System.Data.SqlClient;
using DAL;

namespace Saman.BLL.Subsidy
{
    /// <summary>
    /// مکانیزم رد و تأیید بخشی یارانه ارزی توسط بیمه
    /// </summary>
    public class SubsidyReject
    {
        /// <summary>
        /// رد کامل یارانه توسط بیمه — کل یارانه به سهم بیمار
        /// </summary>
        public void Reject(int encID, int userPersID)
        {
            var com = new SqlCommand();
            com.Parameters.AddWithValue("@EncID", encID);
            com.Parameters.AddWithValue("@PersID", userPersID);

            var dalData = new Data();
            dalData.ExecuteNonQueryBySP(cSet.cnStringA, com, "spSubsidyReject");
        }

        /// <summary>
        /// تأیید بخشی یارانه — اپراتور مبلغ تأییدشده بیمه را وارد می‌کند
        /// مابه‌التفاوت به سهم بیمار اضافه می‌شود
        /// </summary>
        public void PartialApprove(int encID, long approvedAmount, int userPersID)
        {
            var com = new SqlCommand();
            com.Parameters.AddWithValue("@EncID", encID);
            com.Parameters.AddWithValue("@ApprovedAmount", approvedAmount);
            com.Parameters.AddWithValue("@PersID", userPersID);

            var dalData = new Data();
            dalData.ExecuteNonQueryBySP(cSet.cnStringA, com, "spSubsidyPartialApprove");
        }

        /// <summary>
        /// بازگردانی — یارانه دوباره به حالت در انتظار (Status=0) برمی‌گردد
        /// </summary>
        public void Restore(int encID, int userPersID)
        {
            var query = @"
UPDATE sr
SET sr.SubsidyPayStatus = 0,
    sr.SubsidyOverrideAmount = NULL
FROM dbo.ServiceReg sr
INNER JOIN dbo.Page p ON p.PageID = sr.PageID
WHERE p.EncID = @EncID
  AND ISNULL(sr.SubsidyCalculatedAmount, 0) > 0
";
            var com = new SqlCommand();
            com.Parameters.AddWithValue("@EncID", encID);
            var dalData = new Data();
            dalData.ExecuteNonQueryByText(cSet.cnStringA, com, query);

            // قیمت‌گذاری مجدد
            var com2 = new SqlCommand();
            com2.Parameters.AddWithValue("@EncID", encID);
            com2.Parameters.AddWithValue("@PersID", userPersID);
            dalData.ExecuteNonQueryBySP(cSet.cnStringA, com2, "spSubsidyReject");
        }
    }
}
