using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using App;
using DAL;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using LIB;

namespace Saman.Form.Payroll;

/// <summary>Read-only month-to-month comparison of the existing payroll views.</summary>
public sealed class FrmPayrollCompare : XtraForm
{
    private readonly bool _benefits;
    private readonly BLL.Payroll.Payroll _payroll = new BLL.Payroll.Payroll();
    private readonly BLL.Payroll.Timex _timex = new BLL.Payroll.Timex();
    private readonly PanelControl _totalsPanel = new PanelControl();
    private readonly LabelControl _percaseSummary = new LabelControl();
    private readonly LabelControl _leaveSummary = new LabelControl();
    private readonly LookUpEdit _fromYear = new LookUpEdit();
    private readonly LookUpEdit _fromMonth = new LookUpEdit();
    private readonly LookUpEdit _toYear = new LookUpEdit();
    private readonly LookUpEdit _toMonth = new LookUpEdit();
    private readonly GridControl _grid = new GridControl();
    private readonly GridView _view = new GridView();

    public FrmPayrollCompare(bool benefits, int year, int month)
    {
        _benefits = benefits;
        Text = benefits ? "مقایسه ماهانه لیست مزایا" : "مقایسه ماهانه لیست حقوق";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterParent;
        Width = 1080;
        Height = 680;
        MinimizeBox = false;
        MaximizeBox = true;

        var selectors = new PanelControl { Dock = DockStyle.Top, Height = 66 };
        _totalsPanel.Dock = DockStyle.Top;
        _totalsPanel.Height = 54;
        _totalsPanel.Controls.Add(_percaseSummary);
        _totalsPanel.Controls.Add(_leaveSummary);
        _percaseSummary.SetBounds(20, 4, 1020, 22);
        _leaveSummary.SetBounds(20, 28, 1020, 22);
        _percaseSummary.Appearance.Font = new Font("IRANSansFaNum", 9F, FontStyle.Bold);
        _leaveSummary.Appearance.Font = new Font("IRANSansFaNum", 9F, FontStyle.Bold);
        Controls.Add(_grid);
        Controls.Add(_totalsPanel);
        Controls.Add(selectors);
        _grid.Dock = DockStyle.Fill;
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        _view.OptionsBehavior.Editable = false;
        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsView.ShowFooter = true;
        _view.OptionsView.ShowViewCaption = true;
        _view.ViewCaptionHeight = 72;
        _view.Appearance.ViewCaption.Font = new Font("IRANSansFaNum", 9F, FontStyle.Bold);
        _view.Appearance.ViewCaption.Options.UseFont = true;
        _view.Appearance.FooterPanel.Font = new Font("IRANSansFaNum", 9F);
        _view.Appearance.FooterPanel.Options.UseFont = true;
        _view.AppearancePrint.FooterPanel.Font = new Font("IRANSansFaNum", 9F);
        _view.AppearancePrint.FooterPanel.Options.UseFont = true;
        _view.Appearance.ViewCaption.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        _view.OptionsView.ColumnAutoWidth = false;
        _view.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

        // دوره مبنا در سمت راست و دوره مقایسه در سمت چپ؛ همه کنترل‌ها در یک ردیف.
        AddLookup(selectors, _fromYear, "سال مبنا", 850, 16, 82);
        AddLookup(selectors, _fromMonth, "ماه مبنا", 675, 16, 82);
        AddLookup(selectors, _toYear, "سال مقایسه", 480, 16, 82);
        AddLookup(selectors, _toMonth, "ماه مقایسه", 285, 16, 82);
        var refresh = new SimpleButton { Text = "نمایش مقایسه", Width = 112, Height = 32, Left = 145, Top = 14 };
        refresh.Click += (s, e) => LoadComparison();
        selectors.Controls.Add(refresh);
        var print = new SimpleButton { Name = "btnPrintComparison", Width = 38, Height = 32, Left = 100, Top = 14, ToolTip = "پیش‌نمایش و چاپ جدول مقایسه", ImageOptions = { Image = CreatePrintIcon() } };
        print.Click += (s, e) => _grid.ShowPrintPreview();
        selectors.Controls.Add(print);

        var date = new SDate().ShamsiDate();
        var currentYear = Convert.ToInt32(date.Substring(0, 4));
        var currentMonth = Convert.ToInt32(date.Substring(5, 2));
        var previousYear = currentMonth == 1 ? currentYear - 1 : currentYear;
        var previousMonth = currentMonth == 1 ? 12 : currentMonth - 1;
        SetupLookup(_fromYear, "Year", previousYear);
        SetupLookup(_toYear, "Year", currentYear);
        SetupLookup(_fromMonth, "Month", previousMonth);
        SetupLookup(_toMonth, "Month", currentMonth);
        FormClosed += (s, e) => ClearReportState();
        LoadComparison();
    }

    private static Image CreatePrintIcon()
    {
        var image = new Bitmap(22, 22);
        using (var graphics = Graphics.FromImage(image))
        using (var pen = new Pen(Color.FromArgb(1, 90, 158), 2))
        using (var brush = new SolidBrush(Color.FromArgb(1, 90, 158)))
        {
            graphics.Clear(Color.Transparent);
            graphics.DrawRectangle(pen, 6, 2, 10, 6);
            graphics.DrawRectangle(pen, 3, 8, 16, 8);
            graphics.FillRectangle(brush, 6, 13, 10, 7);
            graphics.DrawLine(Pens.White, 8, 16, 14, 16);
            graphics.DrawLine(Pens.White, 8, 18, 14, 18);
            graphics.FillEllipse(brush, 15, 10, 2, 2);
        }
        return image;
    }

    private static void AddLookup(System.Windows.Forms.Control parent, LookUpEdit lookup, string label, int left, int top, int width)
    {
        var title = new LabelControl { Text = label, Left = left, Top = top + 5, Width = 75 };
        lookup.Left = left + 78;
        lookup.Top = top;
        lookup.Width = width;
        parent.Controls.Add(title);
        parent.Controls.Add(lookup);
    }

    private static void SetupLookup(LookUpEdit edit, string dsTable, int value)
    {
        edit.Properties.DisplayMember = "Name";
        edit.Properties.ValueMember = "ID";
        edit.Properties.NullText = "";
        UL.FillLookupRep(edit.Properties, null, cSet.cnStringA, true, "ID,Name", "vADR", dsTable,
            "ADName='" + dsTable + "'", null);
        edit.EditValue = value;
    }

    private void ClearReportState()
    {
        _grid.DataSource = null;
        _percaseSummary.Text = "";
        _leaveSummary.Text = "";
        _view.ViewCaption = "";
        _fromYear.EditValue = null;
        _fromMonth.EditValue = null;
        _toYear.EditValue = null;
        _toMonth.EditValue = null;
    }

    private void LoadComparison()
    {
        if (_fromYear.EditValue == null || _fromMonth.EditValue == null || _toYear.EditValue == null || _toMonth.EditValue == null)
        {
            XtraMessageBox.Show("سال و ماه هر دو دوره را انتخاب کنید.", "مقایسه ماهانه");
            return;
        }

        // Drop the previous result before each query so a failed/new period can never leave stale figures visible.
        _grid.DataSource = null;
        _percaseSummary.Text = "";
        _leaveSummary.Text = "";
        _view.ViewCaption = (_benefits ? "گزارش مقایسه‌ای لیست مزایا" : "گزارش مقایسه‌ای لیست حقوق") +
                             " | مبنا: " + _fromMonth.Text + " " + _fromYear.Text +
                             " | مقایسه: " + _toMonth.Text + " " + _toYear.Text;
        try
        {
            var before = _benefits
                ? _payroll.PayrollItemSummaryLoad(_fromYear.EditValue, _fromMonth.EditValue)
                : _payroll.SalaryTotalLoad(_fromYear.EditValue, _fromMonth.EditValue);
            var after = _benefits
                ? _payroll.PayrollItemSummaryLoad(_toYear.EditValue, _toMonth.EditValue)
                : _payroll.SalaryTotalLoad(_toYear.EditValue, _toMonth.EditValue);
            var amountField = _benefits ? "BenefitTempTotalAmount" : "TotalPayAmount";
            var result = new DataTable();
            result.Columns.Add("PersID", typeof(int));
            result.Columns.Add("FullName", typeof(string));
            result.Columns.Add("مبلغ دوره مبنا", typeof(decimal));
            result.Columns.Add("مبلغ دوره مقایسه", typeof(decimal));
            result.Columns.Add("اختلاف", typeof(decimal));
            result.Columns.Add("وضعیت", typeof(string));

            var rows = new System.Collections.Generic.Dictionary<int, DataRow>();
            AddRows(before, amountField, rows, result, true);
            AddRows(after, amountField, rows, result, false);
            var beforeStats = _benefits ? before : _payroll.PayrollItemSummaryLoad(_fromYear.EditValue, _fromMonth.EditValue);
            var afterStats = _benefits ? after : _payroll.PayrollItemSummaryLoad(_toYear.EditValue, _toMonth.EditValue);
            var beforePerCase = FirstColumnValue(beforeStats, "PercaseVal");
            var afterPerCase = FirstColumnValue(afterStats, "PercaseVal");
            var beforeLeaveDays = SumColumn(_timex.GetTimexDayOff(_fromYear.EditValue, _fromMonth.EditValue), "Val");
            var afterLeaveDays = SumColumn(_timex.GetTimexDayOff(_toYear.EditValue, _toMonth.EditValue), "Val");
            UpdateMonthlyTotals(beforePerCase, afterPerCase, beforeLeaveDays, afterLeaveDays);
            foreach (DataRow row in result.Rows)
            {
                var oldValue = Convert.ToDecimal(row["مبلغ دوره مبنا"]);
                var newValue = Convert.ToDecimal(row["مبلغ دوره مقایسه"]);
                row["اختلاف"] = newValue - oldValue;
                if (oldValue == 0 && newValue != 0) row["وضعیت"] = "اضافه‌شده";
                else if (oldValue != 0 && newValue == 0) row["وضعیت"] = "حذف‌شده";
                else row["وضعیت"] = "مشترک";
            }
            _grid.DataSource = result;
            _view.BestFitColumns();
            _view.Columns["PersID"].Visible = false;
            foreach (var name in new[] { "مبلغ دوره مبنا", "مبلغ دوره مقایسه", "اختلاف" })
            {
                _view.Columns[name].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                _view.Columns[name].DisplayFormat.FormatString = "n0";
                _view.Columns[name].SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum;
                _view.Columns[name].SummaryItem.DisplayFormat = "{0:n0}";
            }
            _view.Columns["FullName"].Caption = "نام و نام خانوادگی";
            _view.Columns["وضعیت"].SortOrder = DevExpress.Data.ColumnSortOrder.Ascending;
            _view.Columns["وضعیت"].SortIndex = 0;
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("بارگذاری مقایسه انجام نشد: " + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateMonthlyTotals(decimal beforePerCase, decimal afterPerCase, decimal beforeLeaveDays, decimal afterLeaveDays)
    {
        var perCaseDifference = afterPerCase - beforePerCase;
        var leaveDifference = afterLeaveDays - beforeLeaveDays;
        _percaseSummary.Text = "جمع تعداد پرکیس | مبنا: " + beforePerCase.ToString("n0") +
                               " | مقایسه: " + afterPerCase.ToString("n0") +
                               " | اختلاف: " + perCaseDifference.ToString("+#,##0;-#,##0;0");
        _leaveSummary.Text = "جمع مرخصی روزانه (روز) | مبنا: " + beforeLeaveDays.ToString("n0") +
                             " | مقایسه: " + afterLeaveDays.ToString("n0") +
                             " | اختلاف: " + leaveDifference.ToString("+#,##0;-#,##0;0");
        UpdatePrintedTitle(beforePerCase, afterPerCase, perCaseDifference, beforeLeaveDays, afterLeaveDays, leaveDifference);
    }

    private void UpdatePrintedTitle(decimal beforePerCase, decimal afterPerCase, decimal perCaseDifference, decimal beforeLeaveDays, decimal afterLeaveDays, decimal leaveDifference)
    {
        var title = _benefits ? "گزارش مقایسه‌ای لیست مزایا" : "گزارش مقایسه‌ای لیست حقوق";
        _view.ViewCaption = title + " | مبنا: " + _fromMonth.Text + " " + _fromYear.Text +
                            " | مقایسه: " + _toMonth.Text + " " + _toYear.Text + Environment.NewLine +
                            "پرکیس: " + beforePerCase.ToString("n0") + " ← " + afterPerCase.ToString("n0") +
                            " (اختلاف " + perCaseDifference.ToString("+#,##0;-#,##0;0") + ")" + Environment.NewLine +
                            "مرخصی روزانه: " + beforeLeaveDays.ToString("n0") + " ← " + afterLeaveDays.ToString("n0") +
                            " روز (اختلاف " + leaveDifference.ToString("+#,##0;-#,##0;0") + ")";
    }

    private static decimal FirstColumnValue(DataTable source, string columnName)
    {
        if (source == null || !source.Columns.Contains(columnName)) return 0m;
        decimal firstValue = 0m;
        var foundValue = false;
        foreach (DataRow row in source.Rows)
        {
            if (row.IsNull(columnName)) continue;
            var value = Convert.ToDecimal(row[columnName]);
            if (!foundValue)
            {
                firstValue = value;
                foundValue = true;
            }
            // Ignore leading zero rows; if the value is repeated for all personnel this yields the same monthly figure,
            // and it avoids displaying zero only because the first person had no per-case entry.
            if (value != 0m) return value;
        }
        return foundValue ? firstValue : 0m;
    }

    private static decimal SumColumn(DataTable source, string columnName)
    {
        if (source == null || !source.Columns.Contains(columnName)) return 0m;
        decimal total = 0m;
        foreach (DataRow row in source.Rows)
            if (!row.IsNull(columnName)) total += Convert.ToDecimal(row[columnName]);
        return total;
    }

    private static void AddRows(DataTable source, string amountField, System.Collections.Generic.Dictionary<int, DataRow> rows, DataTable result, bool isBefore)
    {
        foreach (DataRow sourceRow in source.Rows)
        {
            var id = Convert.ToInt32(sourceRow["PersID"]);
            if (!rows.TryGetValue(id, out var target))
            {
                target = result.NewRow();
                target["PersID"] = id;
                target["FullName"] = source.Columns.Contains("FullName") ? Convert.ToString(sourceRow["FullName"]) : "";
                target["مبلغ دوره مبنا"] = 0m;
                target["مبلغ دوره مقایسه"] = 0m;
                target["اختلاف"] = 0m;
                target["وضعیت"] = "";
                result.Rows.Add(target);
                rows.Add(id, target);
            }
            if (source.Columns.Contains("FullName") && string.IsNullOrWhiteSpace(Convert.ToString(target["FullName"])))
                target["FullName"] = Convert.ToString(sourceRow["FullName"]);
            var amount = sourceRow.IsNull(amountField) ? 0m : Convert.ToDecimal(sourceRow[amountField]);
            target[isBefore ? "مبلغ دوره مبنا" : "مبلغ دوره مقایسه"] = amount;
        }
    }
}
