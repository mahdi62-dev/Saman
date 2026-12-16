using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using DAL;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using LIB;
using Saman.APP.SAC;
using Saman.APP.SettingApp;
using Saman.APP.Stimul;
using Saman.BLL.Cash;
using Saman.BLL.Enc;
using Saman.Properties;
using Stimulsoft.Report.Dictionary;
using Control = App.Control;

namespace Saman.UC;

public partial class UcCashPage : XtraUserControl
{
    private readonly SettingApp _appSettingApp = new();


    private readonly Stimul _appStimul = new();

    private readonly Cash _bllCashWaitList = new();
    private readonly BLL.Page.Page _bllPage = new();
    private readonly BLL.Report.Report _bllReport = new();

    private readonly DataTable _dtEncCash;

    private readonly DataRow[] _rowEncCur;

    private readonly Cash bllCash = new();
    private readonly SACPermission sacPermission = new();

    public int _CashType = 1;

    private DataTable _dtCashWait;
    public DataTable _dtEncCur;

    public DataTable _dtPage, _dtCash;

    public DataTable _EncCashDataList;

    private int _EncStatus;


    private long _RemainAmount;
    private bool _pageChosenByEncSearch;
    private object[] _cashInputBaseline;

    private DataRow _rowEncSelect;
    private string _str;


    private TextEdit _subsidyAmount;
    private TextEdit _balanceAmount;
    private LabelControl _balanceTitle;
    private LabelControl _insuranceCaption;
    private LabelControl _insuranceName;

    public UcCashPage()
    {
        InitializeComponent();
        InitSubsidyAndBalanceDisplay();
        InitInsuranceDisplay();
    }

    // نمایش اطلاعاتی بیمه پایه پذیرش در همان پنل صندوق؛ بدون دخالت در محاسبه.
    private void InitInsuranceDisplay()
    {
        _insuranceCaption = new LabelControl
        {
            Text = "بیمه پایه", Location = new Point(130, 365),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        _insuranceCaption.Appearance.Assign(labelControl15.Appearance);
        _insuranceName = new LabelControl
        {
            Location = new Point(25, 388), Size = new Size(158, 24),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        _insuranceName.Appearance.Assign(lblPageDepName.Appearance);
        _insuranceName.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
        _insuranceName.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
        _insuranceName.Appearance.Options.UseTextOptions = true;
        panelControl1.Controls.Add(_insuranceCaption);
        panelControl1.Controls.Add(_insuranceName);
    }

    // دو پنل فقط‌خواندنی با همان الگوی تخفیفات؛ تأثیری در محاسبات ندارند.
    private void InitSubsidyAndBalanceDisplay()
    {
        floMain.SuspendLayout();
        try
        {
            // زیر ردیف تخفیفات ردیف تازه آغاز شود، نه در فضای خالی همان ردیف.
            floMain.SetFlowBreak(panel13, true);
            var subsidyPanel = CreateInfoPanel("از جمله یارانه ارزی", out var subsidyTitle, out _subsidyAmount);
            var balancePanel = CreateInfoPanel("بدهکاری بیمار", out _balanceTitle, out _balanceAmount);
            floMain.Controls.Add(subsidyPanel);
            floMain.Controls.Add(balancePanel);
            int rowHeight = panel13.Height + panel13.Margin.Vertical;
            floMain.Height += rowHeight;
            labelControl17.Top += rowHeight;
            panelControl2.Top += rowHeight;
            // پایین گرید و دکمه‌ها در جای قبلی می‌مانند.
            var oldBottom = grdEncCashData.Bottom;
            grdEncCashData.Top += rowHeight;
            grdEncCashData.Height = Math.Max(40, oldBottom - grdEncCashData.Top);
        }
        finally
        {
            floMain.ResumeLayout(true);
        }
    }

    private Panel CreateInfoPanel(string caption, out LabelControl title, out TextEdit value)
    {
        var panel = new Panel { Size = panel13.Size, Margin = panel13.Margin, Enabled = false };
        title = new LabelControl
        {
            Text = caption, AutoSizeMode = LabelAutoSizeMode.None,
            Location = labelControl14.Location, Size = labelControl14.Size,
            Anchor = labelControl14.Anchor, Margin = labelControl14.Margin
        };
        title.Appearance.Assign(labelControl14.Appearance);
        value = new TextEdit
        {
            Location = txtDiscountAmount.Location, Size = txtDiscountAmount.Size,
            Anchor = txtDiscountAmount.Anchor, Margin = txtDiscountAmount.Margin,
            EditValue = "0"
        };
        value.Properties.Appearance.Assign(txtDiscountAmount.Properties.Appearance);
        value.Properties.BorderStyle = txtDiscountAmount.Properties.BorderStyle;
        value.Properties.ReadOnly = true;
        panel.Controls.Add(title);
        panel.Controls.Add(value);
        return panel;
    }

    private void LoadSubsidyInfo(int pageId)
    {
        _subsidyAmount.Text = "—";
        try
        {
            var cmd = new SqlCommand();
            cmd.Parameters.Add("@PageID", SqlDbType.Int).Value = pageId;
            var query = @"SELECT ISNULL(SUM(CAST(CASE WHEN SubsidyPayStatus=2 THEN 0
                WHEN SubsidyPayStatus=3 THEN ISNULL(SubsidyOverrideAmount,0)
                ELSE ISNULL(SubsidyCalculatedAmount,0) END AS bigint)),0) AS Amount
                FROM dbo.ServiceReg WHERE PageID=@PageID";
            var data = new Data().GetDataTableByText(cSet.cnStringA, cmd, query);
            _subsidyAmount.Text = Convert.ToInt64(data.Rows[0]["Amount"]).ToString("N0");
        }
        catch (Exception)
        {
            // مقدار نامعلوم صفر نشان داده نمی‌شود.
            _subsidyAmount.Text = "نامشخص";
        }
    }


    public int _ModID { get; set; }
    public int _DepID { get; set; }
    public int _EncID { get; set; }
    public int _EncType { get; set; }
    public bool _ReadOnly { get; set; }

    public int _PageID { get; set; }
    public int _CashID { get; set; }

    private void FormNull()
    {
        _EncID = 0;
        _CashID = 0;
        lblTitle.Text = null;
        lblTitle2.Text = null;
        lblTitleEncDate.Text = null;
        if (_insuranceName != null) { _insuranceName.Text = ""; _insuranceName.ToolTip = ""; }
        txtCashID.Text = null;

        datCashDate.Text = null;
        timCashTime.EditValue = "00:00";

        luePayGroup.EditValue = null;
        luePayType.EditValue = null;
        lueBank.EditValue = null;
        txtTotalAmount.Text = "0";
        txtInsuranceAmount.Text = "0";
        _subsidyAmount.Text = "0";
        _balanceTitle.Text = "بدهکاری بیمار";
        _balanceAmount.Text = "0";
        txtPatientAmount.Text = "0";
        txtTotalPayAmount.Text = "0";
        txtDiscountAmount.Text = "0";

        grdEncCashData.DataSource = null;
    }

    private void UcCashPage_Load(object sender, EventArgs e)
    {
        UL.LangChange(2);

        ActiveControl = txtEncID;
        CheckPermission();

        if (_EncType == 1 || _EncType == 2) return;

        EncCashNew();

        UL.FillLookup(luePayType, "1", cSet.cnStringA, false, "ID,Name", "vADR", "PayType", "ADName='PayType'",
            null);
        UL.FillLookup(lueBank, "0", cSet.cnStringA, false, "ID,Name", "vADR", "Bank",
            "ADName='Bank' and IsDisable=0", null);
        UL.FillLookup(luePayGroup, "0", cSet.cnStringA, false, "ID,Name", "vADR", "PayGroup", "ADName='PayGroup'",
            null);
    }

    private void CheckPermission()
    {
        txtCashID.Enabled = lblCashID.Enabled = sacPermission.CheckPermission(_ModID, 200011);
    }

    private void EncSearch(int encID)
    {
        _EncID = 0;
        if (_insuranceName != null) { _insuranceName.Text = ""; _insuranceName.ToolTip = ""; }
        txtEncID.ErrorText = null;
        _str = null;
        lblTitle.ForeColor = Color.White;

        var bllEnc = new EncList();
        _dtEncCur = bllEnc.EncSearch(encID, true);

        if (_dtEncCur.Rows.Count > 0)
        {
            txtEncID.Text = _dtEncCur.Rows[0]["EncID"].ToString();
            _EncID = Convert.ToInt32(_dtEncCur.Rows[0]["EncID"]);
            _EncType = Convert.ToInt32(_dtEncCur.Rows[0]["EncType"].ToString());

            if (_EncType == 1 || _EncType == 2)
            {
                FormNull();
                var strMessage = _dtEncCur.Rows[0]["FirstName"] + " " + _dtEncCur.Rows[0]["LastName"]
                                 + "\n"
                                 + "\n بیمار سرپایی نمی باشد";
                var sui = new SUI();
                var result = sui.ShowWarningMessageForm("کد پذیرش : " + _EncID, strMessage, true);
                return;
            }

            _EncStatus = Convert.ToInt32(_dtEncCur.Rows[0]["EncStatus"].ToString());
            txtEncID.Text = _EncID.ToString();

            if (_EncStatus == 5)
            {
                _str = " کنسل گردیده است";
                lblTitle.ForeColor = Color.DarkRed;
            }

            if (_EncStatus == 4)
            {
                _str = " ترخیص نهایی گردیده است";
                lblTitle.ForeColor = Color.Lime;
            }

            lblTitle.Text = _dtEncCur.Rows[0]["FirstName"] + " " + _dtEncCur.Rows[0]["LastName"] + "    " + _str;
            lblTitle2.Text = _dtEncCur.Rows[0]["Age"] + " سال - فرزند " + _dtEncCur.Rows[0]["FatherName"];
            lblTitleEncDate.Text = _dtEncCur.Rows[0]["StartDate"].ToString().Replace(' ', ' ');
            picGender.Image = Convert.ToByte(_dtEncCur.Rows[0]["Gender"]) == 1 ? Resources.male : Resources.female;
            lblPageDepName.Text = _dtEncCur.Rows[0]["DepName"].ToString();
            var insurance = Convert.ToString(_dtEncCur.Rows[0]["InsuranceName"]);
            _insuranceName.Text = string.IsNullOrWhiteSpace(insurance) ? "نامشخص" : insurance;
            _insuranceName.ToolTip = _insuranceName.Text;
        }
        else
        {
            FormNull();
            txtEncID.ErrorText = "بیماری یافت نشد";
        }

        GL.SetEncCurVal(_DepID, _dtEncCur);


        CheckReadOnly();
    }

    private void PageLoad(int PageID)
    {
        _dtPage = _bllPage.PageCashLoad(_PageID, 0, 0);
        PageDataLoad();
        EncSearch(_EncID);
    }

    private void PageDataLoad()
    {
        if (_dtPage.Rows.Count > 0)
        {
            txtEncID.Text = _dtPage.Rows[0]["EncID"].ToString();
            _EncID = Convert.ToInt32(_dtPage.Rows[0]["EncID"]);
            txtPageCode.Text = _dtPage.Rows[0]["PageCode"].ToString();

            var TotalAmount = Convert.ToInt64(_dtPage.Rows[0]["TotalAmount"]);
            txtTotalAmount.Text = TotalAmount.ToString("n0");

            var InsuranceAmount = Convert.ToInt64(_dtPage.Rows[0]["InsuranceAmount"]);
            txtInsuranceAmount.Text = InsuranceAmount.ToString("n0");


            var PatientAmount = Convert.ToInt64(_dtPage.Rows[0]["PatientAmount"]);
            txtPatientAmount.Text = PatientAmount.ToString("n0");

            var PayAmount = Convert.ToInt64(_dtPage.Rows[0]["PayAmount"]);
            txtTotalPayAmount.EditValue = PayAmount.ToString("n0");

            var DiscountAmount = Convert.ToInt64(_dtPage.Rows[0]["DiscountAmount"]);
            txtDiscountAmount.Text = DiscountAmount.ToString("n0");

            var RemainAmount = Convert.ToInt64(_dtPage.Rows[0]["RemainAmount"]);
            _balanceTitle.Text = RemainAmount < 0 ? "بستانکاری بیمار" : "بدهکاری بیمار";
            _balanceAmount.Text = Math.Abs(RemainAmount).ToString("N0");
            LoadSubsidyInfo(Convert.ToInt32(_dtPage.Rows[0]["PageID"]));
            // مبلغ منفی هرگز خودکار به فیلد دریافت منتقل نشود؛ استرداد جداگانه است.
            txtPayAmount.EditValue = Math.Max(0L, RemainAmount).ToString();
        }
        else
        {
            FormNull();
            txtPageCode.ErrorText = "بیماری یافت نشد";
        }

        CheckReadOnly();
    }

    private void CashDataLoad()
    {
        var CashPayAmount = Convert.ToInt64(_dtCash.Rows[0]["PayAmount"]);
        txtPayAmount.EditValue = CashPayAmount.ToString();
        luePayGroup.EditValue = _dtCash.Rows[0]["PayGroup"];
        luePayType.EditValue = _dtCash.Rows[0]["PayType"];
        lueBank.EditValue = _dtCash.Rows[0]["Bank"];
        txtNote.Text = _dtCash.Rows[0]["Note"].ToString();

        datCashDate.EditValue = Convert.ToDateTime(_dtCash.Rows[0]["CashDate"]);
        timCashTime.EditValue = DateTime.Parse(Convert.ToString(_dtCash.Rows[0]["CashDate"]));

        CheckReadOnly();
    }

    private void CheckReadOnly()
    {
        _ReadOnly = false;
        if (_EncStatus >= 4)
        {
            _ReadOnly = true;
            btnCashSave.Enabled = !_ReadOnly;
        }

        if (_CashID != 0)
        {
            _ReadOnly = true;
            txtPayAmount.Enabled = !_ReadOnly;
        }
        else
        {
            txtPayAmount.Enabled = true;
            txtCashID.Text = null;
            datCashDate.Text = null;
            timCashTime.EditValue = "00:00";
        }
    }

    private void panMain_Paint(object sender, PaintEventArgs e)
    {
    }

    // اطلاعات قبض ثبت‌شده در پایگاه حذف نمی‌شود؛ این بررسی فقط ورودی ذخیره‌نشده صفحه است.
    private object[] CashInputValues()
    {
        return new object[] { txtPayAmount.Text, luePayGroup.EditValue, luePayType.EditValue,
            lueBank.EditValue, txtNote.Text, datCashDate.Text, timCashTime.Text };
    }

    private void CaptureCashInputBaseline()
    {
        _cashInputBaseline = CashInputValues();
    }

    private bool HasUnsavedCashInput()
    {
        if (_cashInputBaseline == null) return true; // در وضعیت نامعلوم محافظه‌کارانه هشدار بده.
        var current = CashInputValues();
        for (int i = 0; i < current.Length; i++)
            if (!object.Equals(current[i] ?? DBNull.Value, _cashInputBaseline[i] ?? DBNull.Value)) return true;
        return false;
    }

    // شماره این کادر EncID است؛ با آن برگه‌های همان پذیرش جست‌وجو می‌شوند.
    private void txtEncID_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar != (char)13) return;
        e.Handled = true;
        int encId;
        if (!int.TryParse(txtEncID.Text.Trim(), out encId) || encId <= 0)
        {
            XtraMessageBox.Show("کد پذیرش معتبر وارد کنید.", "انتخاب برگه");
            return;
        }
        try
        {
            var enc = new EncList().EncSearch(encId, true);
            if (enc == null || enc.Rows.Count != 1 || Convert.ToInt32(enc.Rows[0]["EncID"]) != encId)
            {
                XtraMessageBox.Show("پذیرش پیدا نشد یا اطلاعات آن قابل تشخیص نیست.", "انتخاب برگه");
                return;
            }
            if (Convert.ToInt32(enc.Rows[0]["EncType"]) != 0)
            {
                XtraMessageBox.Show("این پذیرش سرپایی نیست.", "انتخاب برگه");
                return;
            }
            var cmd = new SqlCommand();
            cmd.Parameters.Add("@EncID", SqlDbType.Int).Value = encId;
            var pages = new Data().GetDataTableByText(cSet.cnStringA, cmd, @"
                SELECT p.PageID, p.DepID, d.Name AS DepName, p.PageCode, p.Date,
                       p.PatientAmount, p.PayAmount, p.RemainAmount
                FROM dbo.vPage p LEFT JOIN dbo.Dep d ON d.DepID=p.DepID
                WHERE p.EncID=@EncID ORDER BY p.Date DESC, p.PageID DESC");
            if (pages == null || pages.Rows.Count == 0)
            {
                XtraMessageBox.Show("برای این پذیرش برگه‌ای در صندوق یافت نشد.", "انتخاب برگه");
                return;
            }
            int selectedPage;
            if (pages.Rows.Count == 1) selectedPage = Convert.ToInt32(pages.Rows[0]["PageID"]);
            else
            {
                string name = Convert.ToString(enc.Rows[0]["FirstName"]) + " " + Convert.ToString(enc.Rows[0]["LastName"]);
                selectedPage = SelectCashPage(pages, name, encId);
                if (selectedPage == 0) return;
            }
            // اینتر روی همان پذیرش نیز باید برگه را از پایگاه بازخوانی کند.
            // در صورت وجود ورودی ذخیره‌نشده، قبل از پاک شدن آن تأیید بگیرید.
            bool samePage = _PageID == selectedPage && _EncID == encId;
            if (_PageID > 0 && HasUnsavedCashInput() &&
                XtraMessageBox.Show(samePage
                    ? "اطلاعات قبض تغییر کرده ولی ذخیره نشده است. با بازخوانی، این ورودی‌ها از بین می‌روند؛ قبض‌های ذخیره‌شده تغییری نمی‌کنند. ادامه می‌دهید؟"
                    : "اطلاعات قبض در این صفحه تغییر کرده ولی ذخیره نشده است. با تغییر برگه، این ورودی‌ها از بین می‌روند؛ قبض‌های ذخیره‌شده تغییری نمی‌کنند. ادامه می‌دهید؟",
                    samePage ? "بازخوانی برگه" : "تغییر برگه", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            // پیش از تغییر صفحه، برگه از همان مسیر صندوق مجدداً خوانده و تطبیق داده می‌شود.
            var page = _bllPage.PageCashLoad(selectedPage, 0, 0);
            if (page == null || page.Rows.Count != 1 || Convert.ToInt32(page.Rows[0]["PageID"]) != selectedPage ||
                Convert.ToInt32(page.Rows[0]["EncID"]) != encId)
                throw new InvalidOperationException("برگه پیدا نشد یا با پذیرش انتخاب‌شده مطابقت ندارد.");
            try
            {
                FormNull();
                txtNote.Text = null;
                _PageID = selectedPage;
                _CashID = 0;
                _dtPage = page;
                txtPageDepID.Text = Convert.ToString(page.Rows[0]["DepID"]);
                PageDataLoad();
                EncSearch(encId);
                if (_EncID != encId) throw new InvalidOperationException("اطلاعات پذیرش بارگذاری نشد.");
                var chosen = pages.Select("PageID=" + selectedPage);
                if (chosen.Length == 1) lblPageDepName.Text = Convert.ToString(chosen[0]["DepName"]);
                _EncCashDataList = bllCash.GetCashDataPage(_EncID, _PageID);
                grdEncCashData.DataSource = _EncCashDataList;
                _pageChosenByEncSearch = true;
                btnCashSave.Enabled = _EncStatus < 4;
                CheckReadOnly();
                CaptureCashInputBaseline();
            }
            catch
            {
                FormNull();
                _PageID = 0;
                _dtPage = null;
                btnCashSave.Enabled = false;
                throw;
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("انتخاب برگه انجام نشد: " + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private int SelectCashPage(DataTable pages, string patientName, int encId)
    {
        using (var dialog = new System.Windows.Forms.Form())
        using (var grid = new DataGridView())
        {
            dialog.Text = "انتخاب برگه پذیرش " + PersianDigits(encId.ToString()) + " - " + patientName;
            dialog.Font = new Font("IRANSansFaNum", 9F);
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.Size = new Size(850, 450);
            dialog.RightToLeft = RightToLeft.Yes;
            dialog.RightToLeftLayout = true;
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoGenerateColumns = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.DataSource = pages;
            grid.Font = dialog.Font;
            grid.DefaultCellStyle.Font = dialog.Font;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font(dialog.Font, FontStyle.Bold);
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.RowTemplate.Height = 32;
            grid.ColumnHeadersHeight = 36;
            grid.CellFormatting += CashPageCellFormatting;
            AddCashPageColumn(grid, "DepID", "کد بخش");
            AddCashPageColumn(grid, "DepName", "نام بخش");
            AddCashPageColumn(grid, "PageCode", "کد برگه");
            AddCashPageColumn(grid, "Date", "تاریخ برگه");
            AddCashPageColumn(grid, "PatientAmount", "سهم بیمار");
            AddCashPageColumn(grid, "PayAmount", "پرداخت‌شده");
            AddCashPageColumn(grid, "RemainAmount", "مانده");
            var footer = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 45, FlowDirection = FlowDirection.RightToLeft };
            var ok = new Button { Text = "انتخاب برگه", Width = 110, DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "انصراف", Width = 90, DialogResult = DialogResult.Cancel };
            footer.Controls.Add(ok); footer.Controls.Add(cancel);
            dialog.Controls.Add(grid); dialog.Controls.Add(footer);
            dialog.AcceptButton = ok; dialog.CancelButton = cancel;
            grid.CellDoubleClick += (sender, args) => { if (args.RowIndex >= 0) dialog.DialogResult = DialogResult.OK; };
            if (dialog.ShowDialog(this) != DialogResult.OK || grid.CurrentRow == null) return 0;
            var row = grid.CurrentRow.DataBoundItem as DataRowView;
            return row == null ? 0 : Convert.ToInt32(row["PageID"]);
        }
    }

    private static string PersianDigits(string text)
    {
        if (text == null) return "";
        var result = new System.Text.StringBuilder(text.Length);
        foreach (char ch in text)
            result.Append(ch >= '0' && ch <= '9' ? (char)('۰' + ch - '0') : ch);
        return result.ToString();
    }

    private static void CashPageCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        var grid = (DataGridView)sender;
        if (e.Value == null || e.Value == DBNull.Value || e.ColumnIndex < 0) return;
        string field = grid.Columns[e.ColumnIndex].DataPropertyName;
        if (field == "PatientAmount" || field == "PayAmount" || field == "RemainAmount")
        {
            decimal amount;
            if (decimal.TryParse(Convert.ToString(e.Value), out amount))
            {
                e.Value = PersianDigits(amount.ToString("N0", System.Globalization.CultureInfo.InvariantCulture));
                e.FormattingApplied = true;
            }
        }
        else if (field == "DepID" || field == "PageCode" || field == "Date")
        {
            e.Value = PersianDigits(Convert.ToString(e.Value));
            e.FormattingApplied = true;
        }
    }

    private static void AddCashPageColumn(DataGridView grid, string field, string caption)
    {
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = field, HeaderText = caption, Name = field });
    }

    private void EncCashNew()
    {
        FormNull();
        if (_EncID == 0) return;

        _EncCashDataList = bllCash.GetCashDataPage(_EncID, _PageID);
        grdEncCashData.DataSource = _EncCashDataList;
    }


    private void panelControl1_Paint(object sender, PaintEventArgs e)
    {
        Control.TextEditLine(txtEncID, e);
    }

    private bool CheckValidation()
    {
        var isValid = true;

        if (string.IsNullOrEmpty(txtEncID.Text))
        {
            txtEncID.ErrorText = "لطفا کد را وارد نمایید";

            isValid = false;
        }

        //if (!string.IsNullOrEmpty(txtCashID.Text))
        //{
        //    //ucMessageCashNotSave1.Visible = true;

        //    isValid = false;
        //}

        if (datCashDate.Enabled && string.IsNullOrEmpty(datCashDate.Text))
        {
            datCashDate.ErrorText = "لطفا تاریخ را به صورت صحیح وارد نمایید";
            isValid = false;
        }

        if (timCashTime.Enabled && timCashTime.Text == "00:00")
        {
            timCashTime.ErrorText = "لطفا ساعت را به صورت صحیح وارد نمایید";
            isValid = false;
        }

        if (luePayType.EditValue.ToString() == "0" || string.IsNullOrEmpty(luePayType.Text))
        {
            luePayType.ErrorText = "لطفا نوع پرداخت را انتخاب نمایید";
            isValid = false;
        }

        if (luePayGroup.EditValue.ToString() == "0" || string.IsNullOrEmpty(luePayGroup.Text))
        {
            luePayGroup.ErrorText = "لطفا گروه پرداخت را انتخاب نمایید";
            isValid = false;
        }

        if (lueBank.EditValue.ToString() == "0" || string.IsNullOrEmpty(lueBank.Text))
        {
            lueBank.ErrorText = "لطفا بانک را انتخاب نمایید";
            isValid = false;
        }


        return isValid;
    }

    private void btnCashSave_Click(object sender, EventArgs e)
    {
        // جلوگیری از ثبت قبض با شماره پذیرش تایپ‌شده و برگه متعلق به بیمار قبلی.
        int typedEnc;
        if (!int.TryParse(txtEncID.Text.Trim(), out typedEnc) || typedEnc != _EncID || _PageID <= 0 ||
            _dtPage == null || _dtPage.Rows.Count != 1 || Convert.ToInt32(_dtPage.Rows[0]["PageID"]) != _PageID ||
            Convert.ToInt32(_dtPage.Rows[0]["EncID"]) != _EncID)
        {
            XtraMessageBox.Show("ابتدا برگه مربوط به همین پذیرش را انتخاب و بارگذاری کنید.", "کنترل برگه");
            return;
        }
        if (!CheckValidation()) return;

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@CashType", 1);
        com.Parameters.AddWithValue("@PersID", GL.UserPersID);
        com.Parameters.AddWithValue("@ModID", _ModID);
        com.Parameters.AddWithValue("@DepID", _DepID);
        com.Parameters.AddWithValue("@EncID", txtEncID.Text);
        com.Parameters.AddWithValue("@PageID", _PageID);
        com.Parameters.AddWithValue("@PayGroup", luePayGroup.EditValue);
        com.Parameters.AddWithValue("@PayType", luePayType.EditValue);
        com.Parameters.AddWithValue("@Bank", lueBank.EditValue);
        com.Parameters.AddWithValue("@Note", txtNote.Text);
        //com.Parameters.AddWithValue("@PayAmount", Convert.ToInt64(value: txtPayAmount.Text.Replace(",","")));
        com.Parameters.AddWithValue("@PayAmount", Convert.ToInt64(txtPayAmount.EditValue));

        //com.Parameters.AddWithValue("@TransType", lueTransType.EditValue);
        //com.Parameters.AddWithValue("@BankNumber", txtBankNumber.Text);
        //com.Parameters.AddWithValue("@BankDate", txtBankDate.Text);

        if (datCashDate.Enabled) com.Parameters.AddWithValue("@CashDate", datCashDate.Text + " " + timCashTime.Text);

        if (_CashID > 0)
        {
            com.Parameters.AddWithValue("@CRUD", 2);
            com.Parameters.AddWithValue("@CashID", _CashID);
        }

        var dalData = new Data();
        var dtCash = dalData.GetDataTableBySP(cSet.cnStringA, com, "spCash");

        var CashID = (int)dtCash.Rows[0]["CashID"];
        txtCashID.Text = dtCash.Rows[0]["CashID"].ToString();
        datCashDate.EditValue = Convert.ToDateTime(dtCash.Rows[0]["CashDate"]);
        timCashTime.EditValue = DateTime.Parse(Convert.ToString(dtCash.Rows[0]["CashDate"]));
        var totalPayAmount = Convert.ToInt32(dtCash.Rows[0]["TotalPayAmount"]);

        ucShowTextSave.ShowText("قبض با موفقیت ذخیره گردید", 5000);

        _EncCashDataList = bllCash.GetCashDataPage(_EncID, _PageID);
        grdEncCashData.DataSource = _EncCashDataList;

        if (_CashID == 0) CashPrint(CashID.ToString());
        // EncCashNew();
        //Stimulsoft.Report.StiReport report = _bllReport.RepRptFileLoad(100003);
        //_appStimul.PrintReport(cSet.cnStringA, report, "CashID", CashID.ToString());
        PageLoad(_PageID);
        // در انتخاب دستی برگه، ردیف متمرکز لیست انتظار لزوماً متعلق به این بیمار نیست.
        if (!_pageChosenByEncSearch) grvCashWait_Click(null, null);
        CaptureCashInputBaseline();

        //_dtCash = _bllPage.CashLoadByCashID(_CashID);

        //if (_CashID > 0)
        //{
        //    _dtCash = _bllPage.CashLoadByCashID(_CashID);
        //    CashDataLoad();
        //    return;
        //}
    }


    private void btnEsc_Click(object sender, EventArgs e)
    {
        var panUC = Parent as PanelControl;
        panUC.Controls.Clear();

        var ucDefult = new UcDefult
            { Anchor = AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom, Dock = DockStyle.Fill };
        panUC.Controls.Add(ucDefult);
    }

    private void lblRefreshListWiat_Click(object sender, EventArgs e)
    {
        LoadCashWaitLiast();
    }

    private void chkOtherDays_CheckedChanged(object sender, EventArgs e)
    {
        LoadCashWaitLiast();
    }

    private void LoadCashWaitLiast()
    {
        _dtCashWait = _bllCashWaitList.CashWaitListLoad(1, _CashType, chkOtherDays.Checked);

        grdCashWait.DataSource = _dtCashWait;
        var rowSelectgrv = grvCashWait.GetFocusedDataSourceRowIndex();
        grvCashWait.SelectRow(rowSelectgrv);
        grvCashWait.FocusedRowHandle = rowSelectgrv;
    }

    private void grvCashWait_GotFocus(object sender, EventArgs e)
    {
        LoadCashWaitLiast();
    }

    private void txtPageDepID_KeyPress(object sender, KeyPressEventArgs e)
    {
    }

    private void txtPageCode_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == 13 && !string.IsNullOrEmpty(txtPageDepID.Text) && !string.IsNullOrEmpty(txtPageCode.Text))
        {
            _pageChosenByEncSearch = false;
            _CashID = 0;
            CheckReadOnly();

            var DepID = Convert.ToInt32(txtPageDepID.EditValue);
            var PageCode = Convert.ToInt32(txtPageCode.EditValue);

            _dtPage = _bllPage.PageCashLoad(0, DepID, PageCode);

            if (_dtPage.Rows.Count == 0) return;

            PageDataLoad();

            _EncID = Convert.ToInt32(_dtPage.Rows[0]["EncID"]);
            _PageID = Convert.ToInt32(_dtPage.Rows[0]["PageID"]);

            EncSearch(_EncID);


            _EncCashDataList = bllCash.GetCashDataPage(_EncID, _PageID);
            grdEncCashData.DataSource = _EncCashDataList;
            CaptureCashInputBaseline();
        }
    }

    private void grvCashWait_Click(object sender, EventArgs e)
    {
        _rowEncSelect = grvCashWait.GetDataRow(grvCashWait.FocusedRowHandle);
        if (_rowEncSelect == null) return;
        _pageChosenByEncSearch = false;

        txtPageDepID.Text = _rowEncSelect["DepID"].ToString();

        _EncID = Convert.ToInt32(_rowEncSelect["EncID"]);
        _PageID = Convert.ToInt32(_rowEncSelect["PageID"]);

        _EncCashDataList = bllCash.GetCashDataPage(_EncID, _PageID);
        grdEncCashData.DataSource = _EncCashDataList;

        PageLoad(_PageID);
        EncSearch(_EncID);

        _CashID = 0;
        CheckReadOnly();
        CaptureCashInputBaseline();
    }

    private void CashPrint(string cashid)
    {
        var tsqlvCash =
            @"select * 
                        from vCash
                        INNER JOIN SamanHIS.dbo.vEncFullName e ON e.EncID = vCash.EncID
                        WHERE CashID=@CashID";

        tsqlvCash = tsqlvCash.Replace("@CashID", cashid);


        var report = _bllReport.RepRptFileLoad(100003);

        var sti = new StiSqlDatabase("SamanServer", cSet.cnStringA);
        report.Dictionary.Databases[0] = sti;

        ((StiSqlSource)report.Dictionary.DataSources["vCash"]).SqlCommand = tsqlvCash;
        report.Print();
    }

    private void barBtnDetailServiceReg_ItemClick(object sender, ItemClickEventArgs e)
    {
        var tsqlvServiceRegFull =
            @"select * from vServiceRegFull
                  WHERE EncID=@EncID AND ServiceCategory not in (31,32,33,34) AND ServiceType<>2";

        tsqlvServiceRegFull = tsqlvServiceRegFull.Replace("@EncID", _EncID.ToString());

        var tsqlvEncFullName =
            @"  select * 
                    FROM [SamanHIS].[dbo].vEncFullName e
                    LEFT OUTER JOIN [SamanHIS].[dbo].[vEncInsurance2] ei ON ei.EncID = e.EncID
                    WHERE e.EncID=@EncID";

        tsqlvEncFullName = tsqlvEncFullName.Replace("@EncID", _EncID.ToString());


        var tsqlvPage =
            @"select * from vPage
                  WHERE EncID=@EncID";

        tsqlvPage = tsqlvPage.Replace("@EncID", _EncID.ToString());

        var tsqlRptProperty =
            @"
               SELECT
               SamanHIS.dbo.SCurDateTime() AS PrintDate
               ,@UserPersName AS ReportUserName ";

        tsqlRptProperty = tsqlRptProperty.Replace("@UserPersName", "'" + GL.UserPersName + "'");

        var report = _bllReport.RepRptFileLoad(100019);

        var sti = new StiSqlDatabase("SamanServer", cSet.cnStringA);
        report.Dictionary.Databases[0] = sti;

        ////var t = report.Dictionary.DataSources.Items;

        ((StiSqlSource)report.Dictionary.DataSources["vServiceRegFull"]).SqlCommand = tsqlvServiceRegFull;
        ((StiSqlSource)report.Dictionary.DataSources["vEncFullName"]).SqlCommand = tsqlvEncFullName;
        ((StiSqlSource)report.Dictionary.DataSources["vPage"]).SqlCommand = tsqlvPage;
        ((StiSqlSource)report.Dictionary.DataSources["RptProperty"]).SqlCommand = tsqlRptProperty;

        report.Show();
    }

    private void barBtnDetailServiceRegWithoutAmount_ItemClick(object sender, ItemClickEventArgs e)
    {
        var tsqlvServiceRegFull =
            @"select * from vServiceRegFull
                  WHERE EncID=@EncID AND ServiceCategory not in (31,32,33,34) AND ServiceType<>2";

        tsqlvServiceRegFull = tsqlvServiceRegFull.Replace("@EncID", _EncID.ToString());

        var tsqlvEncFullName =
            @"select * from vEncFullName
                  WHERE EncID=@EncID";

        tsqlvEncFullName = tsqlvEncFullName.Replace("@EncID", _EncID.ToString());


        var tsqlRptProperty =
            @"
               SELECT
               SamanHIS.dbo.SCurDateTime() AS PrintDate
               ,@UserPersName AS ReportUserName ";

        tsqlRptProperty = tsqlRptProperty.Replace("@UserPersName", "'" + GL.UserPersName + "'");

        var report = _bllReport.RepRptFileLoad(100020);

        var sti = new StiSqlDatabase("SamanServer", cSet.cnStringA);
        report.Dictionary.Databases[0] = sti;

        ////var t = report.Dictionary.DataSources.Items;

        ((StiSqlSource)report.Dictionary.DataSources["vServiceRegFull"]).SqlCommand = tsqlvServiceRegFull;
        ((StiSqlSource)report.Dictionary.DataSources["vEncFullName"]).SqlCommand = tsqlvEncFullName;
        ((StiSqlSource)report.Dictionary.DataSources["RptProperty"]).SqlCommand = tsqlRptProperty;

        report.Show();
    }

    private void txtCashID_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == 13 && !string.IsNullOrEmpty(txtCashID.Text))
        {
            _pageChosenByEncSearch = false;
            _CashID = Convert.ToInt32(txtCashID.Text);
            _dtCash = _bllPage.CashLoadByCashID(_CashID);

            if (_dtCash.Rows.Count == 0)
            {
                _CashID = 0;
                return;
            }

            _EncID = Convert.ToInt32(_dtCash.Rows[0]["EncID"]);
            _PageID = Convert.ToInt32(_dtCash.Rows[0]["PageID"]);

            _dtPage = _bllPage.PageCashLoad(_PageID, 0, 0);

            PageDataLoad();
            EncSearch(_EncID);
            CashDataLoad();

            _EncCashDataList = bllCash.GetCashDataPage(_EncID, _PageID);
            grdEncCashData.DataSource = _EncCashDataList;


            CaptureCashInputBaseline();
            //   grvEncCashData.FocusedRowHandle = 3;
        }
    }
}