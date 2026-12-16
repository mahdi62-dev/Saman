// نسخه 2 — اصلاحیه Build: GridGroupSummaryItem با نام کامل DevExpress.XtraGrid + رویداد EditValueChanged
// اگر این خط را در فایل پروژه نمی‌بینید، فایل قدیمی را کپی کرده‌اید.
using System;
using System.Data;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace Saman.Form.Payroll;

public partial class FrmSalaryItemRule : XtraForm
{
    private readonly BLL.Payroll.SalaryItemRule _bllRule = new();
    private readonly SUI _sui = new();

    public FrmSalaryItemRule()
    {
        InitializeComponent();
    }

    private void FrmSalaryItemRule_Load(object sender, EventArgs e)
    {
        // چک‌باکس برای ستون‌های مشمول/فعال
        var checkEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
        checkEdit.NullText = string.Empty;
        colIsInclude.ColumnEdit = checkEdit;
        colIsActive.ColumnEdit = checkEdit;

        // ستون ردیف (Unbound)
        colRecNo.Visible = true;
        colRecNo.UnboundType = UnboundColumnType.Integer;
        grvRule.CustomUnboundColumnData += GridView1_CustomUnboundColumnData;

        // گروه‌بندی بر اساس موضوع (بیمه/مالیات) + زیرمجموعه در ردیف گروه
        colRuleSubjectName.GroupIndex = 0;
        grvRule.GroupSummary.Add(new DevExpress.XtraGrid.GridGroupSummaryItem(SummaryItemType.Sum, "IsIncludeInt", colIsIncludeInt, "قلم مشمول: {0}"));
        grvRule.OptionsBehavior.AlignGroupSummaryInGroupRow = DevExpress.Utils.DefaultBoolean.True;
        grvRule.OptionsView.ShowGroupPanel = false;

        grvRule.CellValueChanged += GrvRule_CellValueChanged;

        // لیست نوع قراردادهای حکم
        var dtTypes = _bllRule.ContractTypeLoad();
        lueContractType.Properties.DataSource = dtTypes;
        lueContractType.Properties.ValueMember = "ID";
        lueContractType.Properties.DisplayMember = "Name";
        lueContractType.Properties.NullText = "انتخاب نوع قرارداد...";
        if (dtTypes.Rows.Count > 0)
            lueContractType.EditValue = dtTypes.Rows[0]["ID"];

        lueContractType.EditValueChanged += LueContractType_EditValueChanged;

        LoadRules();
    }

    private void LueContractType_EditValueChanged(object sender, EventArgs e)
    {
        LoadRules();
    }

    private void LoadRules()
    {
        if (lueContractType.EditValue == null) return;

        var dt = _bllRule.SalaryItemRuleLoad(lueContractType.EditValue);

        // ستون کمکی برای زیرمجموعه گروه (جمع مشمول‌ها)
        if (!dt.Columns.Contains("IsIncludeInt"))
        {
            dt.Columns.Add("IsIncludeInt", typeof(int));
            foreach (DataRow r in dt.Rows)
                r["IsIncludeInt"] = Convert.ToBoolean(r["IsInclude"]) ? 1 : 0;
        }

        grdRule.DataSource = dt;

        // اگر برای این نوع قرارداد ردیفی نیست، دکمه ساخت پایه فعال شود
        btnCreateBaseline.Enabled = dt.Rows.Count == 0;

        UpdateSummary();
    }

    private void GrvRule_CellValueChanged(object sender, CellValueChangedEventArgs e)
    {
        if (e.Column.FieldName == "IsInclude")
            grvRule.SetRowCellValue(e.RowHandle, "IsIncludeInt", Convert.ToBoolean(e.Value) ? 1 : 0);

        UpdateSummary();
    }

    private void GridView1_CustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
    {
        if (e.IsGetData) e.Value = e.ListSourceRowIndex + 1;
    }

    private void UpdateSummary()
    {
        var dt = grdRule.DataSource as DataTable;
        if (dt == null)
        {
            lblSummary.Text = string.Empty;
            return;
        }

        int CountSubject(int subject, bool includedOnly)
        {
            var n = 0;
            foreach (DataRow r in dt.Rows)
            {
                if (Convert.ToInt32(r["RuleSubject"]) != subject) continue;
                if (!Convert.ToBoolean(r["IsActive"])) continue;
                if (includedOnly && !Convert.ToBoolean(r["IsInclude"])) continue;
                n++;
            }
            return n;
        }

        lblSummary.Text = $"بیمه: {CountSubject(1, true)} از {CountSubject(1, false)} قلم مشمول" +
                          $"   |   مالیات: {CountSubject(2, true)} از {CountSubject(2, false)} قلم مشمول";
    }

    private static bool IsValidDate(string s) =>
        string.IsNullOrEmpty(s) || (s.Length == 10 && s[4] == '/' && s[7] == '/');

    private void btnSave_Click(object sender, EventArgs e)
    {
        grvRule.CloseEditor();
        grvRule.UpdateCurrentRow();

        // ⚠ در گرید گروه‌بندی‌شده، ردیف‌های گروه هم handle جدا دارند؛
        // به‌جای چرخش روی handleهای گرید، مستقیم از DataTable مقید به گرید می‌خوانیم
        // تا هیچ ردیفی جا نیفتد (باگ قبلی: ردیف‌های آخر گرید ذخیره نمی‌شدند).
        var dt = grdRule.DataSource as DataTable;
        if (dt == null) return;

        // اعتبارسنجی فرمت تاریخ‌ها (مثل 1405/09/01 یا خالی)
        foreach (DataRow row in dt.Rows)
        {
            var sd = Convert.ToString(row["StartDate"])?.Trim() ?? string.Empty;
            var ed = Convert.ToString(row["EndDate"])?.Trim() ?? string.Empty;

            if (!IsValidDate(sd) || !IsValidDate(ed))
            {
                _sui.ShowWarningMessageForm("پیغام خطا",
                    "فرمت تاریخ باید مثل 1405/09/01 باشد یا خالی. جزء: " + row["ComponentName"], true);
                return;
            }
        }

        try
        {
            foreach (DataRow row in dt.Rows)
            {
                _bllRule.SalaryItemRuleSave(
                    row["RuleID"],
                    Convert.ToBoolean(row["IsInclude"]) ? 1 : 0,
                    Convert.ToString(row["StartDate"])?.Trim() ?? string.Empty,
                    Convert.ToString(row["EndDate"])?.Trim() ?? string.Empty,
                    Convert.ToBoolean(row["IsActive"]) ? 1 : 0,
                    Convert.ToString(row["Explain"]) ?? string.Empty,
                    GL.UserPersID);
            }

            _sui.FormShowMessage("موفق", "قواعد با موفقیت ذخیره شد. تغییرات روی محاسبه‌های بعدی اثر می‌گذارد.");
            LoadRules();
        }
        catch (Exception ex)
        {
            _sui.ShowWarningMessageForm("پیغام خطا", ex.Message, true);
        }
    }

    private void btnCreateBaseline_Click(object sender, EventArgs e)
    {
        if (lueContractType.EditValue == null) return;

        try
        {
            _bllRule.SalaryItemRuleEnsureBaseline(lueContractType.EditValue, GL.UserPersID);
            LoadRules();
            _sui.FormShowMessage("موفق", "ردیف‌های پایه (فرمول فعلی) برای این نوع قرارداد ساخته شد.");
        }
        catch (Exception ex)
        {
            _sui.ShowWarningMessageForm("پیغام خطا", ex.Message, true);
        }
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        Close();
    }
}
