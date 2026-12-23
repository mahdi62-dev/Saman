using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using App;
using DAL;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using LIB;
using Saman.BLL.Dep;
using Saman.BLL.Enc;
using Saman.BLL.ServiceReg;
using Saman.Form.Insurance;
using Saman.Properties;
using Control = App.Control;
using DataTable = System.Data.DataTable;

namespace Saman.UC.ServiceReg;

public partial class UcServiceReg : XtraUserControl
{
    private readonly Dep _bllDep = new();
    private readonly ServicePrice _bllServicePrice = new();
    private readonly BLL.ServiceReg.ServiceReg _bllServiceReg = new();
    private readonly bool _IsOpr = false;
    private readonly long _ManualPrice = 0;
    private readonly double _ServiceNum;
    private readonly string _str;
    private DataTable _dtDep = new();
    private DataTable _dtEncPage = new();
    private DataTable _dtServicePackageItem = new();


    private DataTable _dtServicePrice = new();
    private DataTable _dtServiceReg = new();

    private int _EncStatus;
    private bool _encNavigationBusy;
    private bool _encNavigationLoaded;
    private bool _encNavigationForcedReadOnly;
    private object[] _savedPageFields;
    private object[] _emptyServiceFields;
    private int _savedPageId;


    private bool _IsEditRow;
    private bool _IsManualPrice, _IsOIC;
    private bool _hasSubsidySupport;

    private object _PageDate;
    public bool _ReadOnly;
    private int _RecNoServiceReg;

    private DataRowView _rowCurServie;
    private DataRow[] _rowEncCur;

    private string _ServiceCode, _ServiceName;
    private int _ServiceID, _DrIDFunctor, _ServiceCategoryID;
    private double _ServiceTotalPrice;

    public UcServiceReg()
    {
        InitializeComponent();
    }

    public int _ModID { get; set; }
    public int _DepID { get; set; }
    public int _StorageID { get; set; }
    public int _StoragePeriodID { get; set; }
    public bool _WithDrug { get; set; }
    public byte _EncType { get; set; }
    public int _EncID { get; set; }
    public int _PageID { get; set; }
    private int _PageListRecNo { get; set; }

    private void panMain_Paint(object sender, PaintEventArgs e)
    {
        Control.LookupEditLine(lueService, e);
        Control.TextEditLine(txtServiceNum, e);
        Control.TextEditLine(txtServicePrice, e);
        Control.LookupEditLine(lueDrFunctor, e);
        Control.LookupEditLine(lueTech, e);
    }

    private void UcRegService_Load(object sender, EventArgs e)
    {
        _hasSubsidySupport = _bllServiceReg.HasSubsidySupport();
        // حالت فقط‌خواندنی‌ای که صفحه فراخواننده تعیین کرده جدا از وضعیت پذیرش است.
        _encNavigationForcedReadOnly = _ReadOnly;
        _dtDep = _bllDep.DepDataLoad(_DepID);
        _StorageID = Convert.ToInt32(_dtDep.Rows[0]["StorageID"]);

        btnServiceRegSave.Enabled = !_ReadOnly;

        UL.LangChange(2);
        ActiveControl = lueService;

        var appSDate = new SDate();
        datPageDate.Text = appSDate.ShamsiDateTime();

        var bllServceReg = new DT();
        bllServceReg.CreateTableServiceReg(_dtServiceReg);

       

        UL.FillLookup(lueDrApplicant, "0", cSet.cnStringA, false, "*", "vDr", "Dr", "IsDisable=0", null);
        UL.FillLookup(lueDrFunctor, "0", cSet.cnStringA, false, "*", "vDr", "Dr", "IsDisable=0", null);
        UL.FillLookup(lueDrTechAssist, "0", cSet.cnStringA, false, "*", "vDr", "Dr", "IsDisable=0", null);
        UL.FillLookup(lueTech, "0", cSet.cnStringA, false, "PersID, Name", "vPersonnel", "Personnel", "IsDisable=0",
            null);


        _rowEncCur = GL.dtEncCur.Select("CurDepID=" + _DepID);
        if (_rowEncCur.Length > 0)
        {
            _EncID = Convert.ToInt32(_rowEncCur[0]["EncID"]);
            _EncType = Convert.ToByte(_rowEncCur[0]["EncType"]);

            _EncStatus = Convert.ToInt32(_rowEncCur[0]["EncStatus"]);
            var EncStatusName = _rowEncCur[0]["EncStatusName"].ToString();

            lblTitle.Text = _rowEncCur[0]["FirstName"] + " " + _rowEncCur[0]["LastName"] + "      " + EncStatusName;
            txtEncID.Text = _rowEncCur[0]["EncId"].ToString();
            lblTitle2.Text = _rowEncCur[0]["Age"] + @" سال - فرزند " + _rowEncCur[0]["FatherName"];
            lblTitleEncDate.Text = "تاریخ پذیرش " + _rowEncCur[0]["StartDate"].ToString().Replace(' ', ' ');
            picGender.Image = Convert.ToByte(_rowEncCur[0]["Gender"]) == 1 ? Resources.male : Resources.female;
            lblDrName.Text = _rowEncCur[0]["DrName"].ToString();
            lblDepName.Text = _rowEncCur[0]["DepName"].ToString();
            UL.SetLookupValueByText(lueDrApplicant, _rowEncCur[0]["DrName"].ToString());

            lueDrFunctor.EditValue = Convert.ToInt32(_rowEncCur[0]["DrID"]);
        }

        //if (_PageID > 0)
        //    panPageNavigator.Visible = false;   //از برنامه دیگری دارو و لوازم ثبت می کنیم
        EncPageLoad();


        var strServiceWhere = "DepID=" + _DepID;

        if (_ModID == 27) strServiceWhere += " AND ServiceType<>4";


        if (_PageID == 0)
        {
            strServiceWhere += " AND EndDate IS Null";
        }
        else
        {
            strServiceWhere += " AND (('" + _PageDate + "' >= StartDate AND '" + _PageDate + "' <= EndDate) OR ('" + _PageDate + "' >= StartDate AND EndDate IS NULL))";
        }

        UL.FillLookup(lueService, null, cSet.cnStringA, false, "*", "vServiceAccessDep", "ServiceAccessDep",
            strServiceWhere, "ServiceCode Desc");


        CheckReadOnly();

        //بیمه تکمیلی فقط در بستری
        if (_EncType > 0) lblInsurance2.Visible = false;

        // یارانه ارزی: ایجاد دکمه و ستون گرید به‌صورت دینامیک
        InitSubsidyUI();
        InitEncNavigation();
        CapturePageBaseline();
        CaptureServiceInputBaseline();
        _encNavigationLoaded = true;
    }

    // یارانه ارزی: ایجاد ستون گرید و دکمه‌ها
    private void InitSubsidyUI()
    {
        if (!_hasSubsidySupport) return;

        // --- ستون یارانه در گرید ---
        var colSubsidy = grvServiceReg.Columns.AddField("SubsidyAmount");
        colSubsidy.Caption = "یارانه محاسبه‌شده";
        colSubsidy.Visible = true;
        colSubsidy.VisibleIndex = grvServiceReg.Columns["DrName"].VisibleIndex + 1;
        colSubsidy.Width = 100;
        colSubsidy.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        colSubsidy.DisplayFormat.FormatString = "N0";
        colSubsidy.AppearanceCell.Font = new Font("IRANSansFaNum", 10F);
        colSubsidy.AppearanceCell.Options.UseFont = true;

        // ستون وضعیت یارانه (مخفی)
        var colSubsidyStatus = grvServiceReg.Columns.AddField("SubsidyPayStatus");
        colSubsidyStatus.Caption = "وضعیت یارانه";
        colSubsidyStatus.Visible = false;

        // جمع مبلغ محاسبه‌شده خدماتِ برگه فعلی؛ این ستون فعلاً فقط خواندنی است.
        colSubsidy.OptionsColumn.AllowEdit = false;
        colSubsidy.Summary.Add(DevExpress.Data.SummaryItemType.Sum, "SubsidyAmount", "{0:N0}");
        grvServiceReg.OptionsView.ShowFooter = true;
        // فقط ستون تأییدیه قابل ویرایش است؛ سایر ستون‌ها همانند قبل قفل می‌مانند.
        foreach (DevExpress.XtraGrid.Columns.GridColumn c in grvServiceReg.Columns)
            c.OptionsColumn.AllowEdit = false;
        var approved = grvServiceReg.Columns.AddField("SubsidyApproved");
        approved.Caption = "یارانه تأیید بیمه (ریال)";
        approved.Visible = true;
        approved.VisibleIndex = colSubsidy.VisibleIndex + 1;
        approved.Width = 135;
        approved.OptionsColumn.AllowEdit = true;
        approved.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        approved.DisplayFormat.FormatString = "N0";
        approved.Summary.Add(DevExpress.Data.SummaryItemType.Sum, "SubsidyApproved", "{0:N0}");
        grvServiceReg.OptionsBehavior.Editable = true;
        grvServiceReg.ShowingEditor += SubsidyShowingEditor;
        grvServiceReg.ValidatingEditor += SubsidyValidatingEditor;

    }

    private void SubsidyShowingEditor(object sender, System.ComponentModel.CancelEventArgs e)
    {
        if (grvServiceReg.FocusedColumn == null || grvServiceReg.FocusedColumn.FieldName != "SubsidyApproved") return;
        var row = grvServiceReg.GetFocusedDataRow();
        int id, calculated, crud;
        if (_ReadOnly || row == null || !int.TryParse(Convert.ToString(row["SRID"]), out id) || id <= 0 ||
            !int.TryParse(Convert.ToString(row["CRUD"]), out crud) || crud != 2 ||
            !int.TryParse(Convert.ToString(row["SubsidyAmount"]), out calculated) || calculated <= 0)
            e.Cancel = true;
    }

    private void SubsidyValidatingEditor(object sender, DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs e)
    {
        if (grvServiceReg.FocusedColumn == null || grvServiceReg.FocusedColumn.FieldName != "SubsidyApproved") return;
        var row = grvServiceReg.GetFocusedDataRow();
        decimal value;
        int calculated;
        var text = Convert.ToString(e.Value).Replace(",", "").Trim();
        if (row == null || !int.TryParse(Convert.ToString(row["SubsidyAmount"]), out calculated) ||
            !decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value) ||
            value != Math.Truncate(value) || value < 0 || value > calculated)
        {
            e.Valid = false;
            e.ErrorText = "مبلغ باید عدد صحیح ریالی بین صفر و یارانه محاسبه‌شده باشد.";
            return;
        }
        e.Value = Convert.ToInt32(value);
    }

    // در این مسیر فقط ویرایش یارانه ذخیره می‌شود و ذخیره هم‌زمان خدمات مجاز نیست.
    private bool SaveSubsidyEditsIfAny()
    {
        if (!_hasSubsidySupport) return false;
        var items = new StringBuilder();
        foreach (DataRow row in _dtServiceReg.Rows)
        {
            if (!row.HasVersion(DataRowVersion.Original) || row.RowState == DataRowState.Deleted) continue;
            var oldValue = row["SubsidyApproved", DataRowVersion.Original];
            var newValue = row["SubsidyApproved"];
            if (oldValue == DBNull.Value || newValue == DBNull.Value || Convert.ToInt32(oldValue) == Convert.ToInt32(newValue)) continue;
            items.AppendFormat(CultureInfo.InvariantCulture,
                "<r id=\"{0}\" amount=\"{1}\" old=\"{2}\" calc=\"{3}\" status=\"{4}\" />",
                Convert.ToInt32(row["SRID"]), Convert.ToInt32(newValue), Convert.ToInt32(oldValue),
                Convert.ToInt32(row["SubsidyAmount", DataRowVersion.Original]),
                Convert.ToInt32(row["SubsidyPayStatus", DataRowVersion.Original]));
        }
        if (items.Length == 0) return false;
        try
        {
            if (_ReadOnly || _PageID <= 0 || _EncID <= 0) throw new Exception("پذیرش یا برگه قابل ویرایش نیست.");
            foreach (DataRow row in _dtServiceReg.Rows)
                if (row.RowState == DataRowState.Deleted || Convert.ToInt32(row["CRUD"]) != 2)
                    throw new Exception("ابتدا تغییرات خدمات را جداگانه ذخیره کنید؛ سپس یارانه را ویرایش کنید.");
            if (XtraMessageBox.Show("مبلغ تأییدشده خدمات تغییر می‌کند و مابه‌التفاوت به سهم بیمار منتقل می‌شود. ادامه می‌دهید؟",
                "ذخیره یارانه", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return true;
            _bllServiceReg.SubsidySave(_EncID, _PageID, GL.UserPersID, "<rows>" + items + "</rows>");
            ServiceRegLoad(_PageID);
            XtraMessageBox.Show("ویرایش یارانه ذخیره شد.", "نتیجه", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("ویرایش یارانه ذخیره نشد: " + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return true;
    }

    // پایان یارانه ارزی

    // پیمایش پذیرش‌ها؛ فلش‌های برگه فعلی در محل قبلی خود باقی می‌مانند.
    private void InitEncNavigation()
    {
        if (panelControl1.Controls.Find("panEncNavigator", false).Length != 0) return;

        // در EncCur فلش‌ها زیر کد پذیرش هستند. فیلدهای پایین برای جلوگیری از هم‌پوشانی جابه‌جا می‌شوند.
        int shiftFrom = labelControl3.Top;
        foreach (System.Windows.Forms.Control child in panelControl1.Controls)
            if (child.Top >= shiftFrom) child.Top += 35;

        var nav = new Panel
        {
            Name = "panEncNavigator", BackColor = Color.Transparent,
            Location = new Point(30, 163), Size = new Size(158, 35),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        var next = new LabelControl
        {
            Name = "lblEncNextService", AutoSizeMode = LabelAutoSizeMode.None,
            Location = new Point(127, 2), Size = new Size(32, 32),
            Anchor = AnchorStyles.Top | AnchorStyles.Right, ToolTip = "پذیرش بعدی"
        };
        var previous = new LabelControl
        {
            Name = "lblEncPreviousService", AutoSizeMode = LabelAutoSizeMode.None,
            Location = new Point(4, 2), Size = new Size(32, 32),
            Anchor = AnchorStyles.Top | AnchorStyles.Right, ToolTip = "پذیرش قبلی"
        };
        // فایل‌های تصویر این دو آیکون در resx ثبت خدمت و EncCur یکسان هستند.
        if (lblPageNextRec.ImageOptions.Image != null)
            next.ImageOptions.Image = new Bitmap(lblPageNextRec.ImageOptions.Image);
        if (lblPagePreRec.ImageOptions.Image != null)
            previous.ImageOptions.Image = new Bitmap(lblPagePreRec.ImageOptions.Image);
        next.AppearanceHovered.BackColor = Color.FromArgb(152, 204, 253);
        previous.AppearanceHovered.BackColor = Color.FromArgb(152, 204, 253);
        next.AppearanceHovered.Options.UseBackColor = true;
        previous.AppearanceHovered.Options.UseBackColor = true;
        next.Click += (sender, args) => NavigateEnc(1);
        previous.Click += (sender, args) => NavigateEnc(-1);
        nav.Controls.Add(next);
        nav.Controls.Add(previous);
        panelControl1.Controls.Add(nav);
        nav.BringToFront();
    }

    private static void CheckEncContextSchema(DataTable current, DataTable target)
    {
        if (current == null || target == null) throw new InvalidOperationException("اطلاعات پذیرش جاری در دسترس نیست.");
        if (current.Rows.Count == 0) return;
        if (!current.Columns.Contains("CurDepID") || current.Columns[0].ColumnName != "CurDepID" ||
            target.Columns.Contains("CurDepID") || current.Columns.Count != target.Columns.Count + 1)
            throw new InvalidOperationException("ساختار اطلاعات پذیرش جاری با مقصد متفاوت است؛ جابه‌جایی انجام نشد.");
        for (int i = 0; i < target.Columns.Count; i++)
            if (!string.Equals(current.Columns[i + 1].ColumnName, target.Columns[i].ColumnName, StringComparison.OrdinalIgnoreCase) ||
                current.Columns[i + 1].DataType != target.Columns[i].DataType)
                throw new InvalidOperationException("ترتیب یا نوع ستون‌های اطلاعات پذیرش جاری با مقصد متفاوت است؛ جابه‌جایی انجام نشد.");
    }

    // مبنا بعد از بارگذاری و فقط پس از ذخیره موفق ثبت می‌شود.
    private object[] PageFields()
    {
        return new object[] { datPageDate.Text, timPageTime.Text, datPageDate2.Text, timPageTime2.Text,
            datPageAnsDate.Text, timPageAnsTime.Text, lueDrApplicant.EditValue, lueDrTechAssist.EditValue };
    }

    private object[] ServiceInputFields()
    {
        return new object[] { lueService.EditValue, txtServiceNum.Text, txtServicePrice.Text,
            lueDrFunctor.EditValue, chkIsOIC.Checked };
    }

    private static bool SameFields(object[] first, object[] second)
    {
        if (first == null || second == null || first.Length != second.Length) return false;
        for (int i = 0; i < first.Length; i++)
            if (!object.Equals(first[i] ?? DBNull.Value, second[i] ?? DBNull.Value)) return false;
        return true;
    }

    private void CapturePageBaseline()
    {
        _savedPageId = _PageID;
        _savedPageFields = PageFields();
    }

    private void CaptureServiceInputBaseline()
    {
        _emptyServiceFields = ServiceInputFields();
    }

    private bool HasPendingEncChanges()
    {
        if (_savedPageFields == null || _emptyServiceFields == null) return true;
        if (_PageID != _savedPageId || !SameFields(_savedPageFields, PageFields()) ||
            _IsEditRow || !SameFields(_emptyServiceFields, ServiceInputFields())) return true;
        foreach (DataRow row in _dtServiceReg.Rows)
        {
            if (row.RowState == DataRowState.Deleted) return true;
            int crud;
            if (!int.TryParse(Convert.ToString(row["CRUD"]), out crud) || crud != 2) return true;
            if (row.HasVersion(DataRowVersion.Original) && _dtServiceReg.Columns.Contains("SubsidyApproved") &&
                !object.Equals(row["SubsidyApproved", DataRowVersion.Original], row["SubsidyApproved"])) return true;
        }
        return false;
    }

    // همان رفتار EncCur: فقط EncID +/- 1. در صورت نبودن شماره، روی پذیرش فعلی می‌مانیم.
    private void NavigateEnc(int direction)
    {
        if (_encNavigationBusy || _EncID <= 0 || (direction != -1 && direction != 1)) return;
        long candidate = (long)_EncID + direction;
        if (candidate < 1 || candidate > int.MaxValue) return;
        if (!grvServiceReg.PostEditor() || !grvServiceReg.UpdateCurrentRow()) return;

        _encNavigationBusy = true;
        try
        {
            // مقصد ابتدا بدون تغییر وضعیت جاری خوانده می‌شود.
            var target = new EncList().EncSearch(candidate, true);
            if (target == null || target.Rows.Count != 1 || Convert.ToInt32(target.Rows[0]["EncID"]) != (int)candidate)
            {
                XtraMessageBox.Show("پذیرش با شماره مورد نظر یافت نشد؛ در همین پذیرش می‌مانید.",
                    "پیمایش پذیرش", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // فقط زمانی هشدار می‌دهیم که تغییری نسبت به وضعیت بارگذاری یا ذخیره موفق وجود داشته باشد.
            if (HasPendingEncChanges() && XtraMessageBox.Show("با رفتن به پذیرش دیگر، تغییرات ذخیره‌نشده خدمات، یارانه و اطلاعات برگه از بین می‌رود.\nآیا ادامه می‌دهید؟",
                "پیمایش پذیرش", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            var parent = Parent as PanelControl;
            if (parent == null) throw new InvalidOperationException("میزبان صفحه ثبت خدمت یافت نشد.");
            // SetEncCurVal ردیف‌ها را بر اساس ترتیب ستون‌ها کپی می‌کند؛ تفاوت ساختار نباید به اطلاعات نادرست منجر شود.
            CheckEncContextSchema(GL.dtEncCur, target);
            var globalBefore = GL.dtEncCur;
            UcServiceReg replacement = null;
            try
            {
                // تغییر ابتدا روی کپی انجام می‌شود تا در صورت خطا جدول اصلی دست‌نخورده بماند.
                GL.dtEncCur = globalBefore.Copy();
                // صفحه جدید با PageID صفر ساخته می‌شود؛ برگه بیمار قبلی قابل حمل نیست.
                GL.SetEncCurVal(_DepID, target);
                replacement = new UcServiceReg
                {
                    _ModID = _ModID, _DepID = _DepID, _EncID = (int)candidate,
                    _PageID = 0, _WithDrug = _WithDrug, _ReadOnly = _encNavigationForcedReadOnly,
                    _StorageID = _StorageID, _StoragePeriodID = _StoragePeriodID,
                    Dock = DockStyle.Fill
                };
                parent.Controls.Add(replacement);
                replacement.BringToFront();
                if (!replacement._encNavigationLoaded || replacement._EncID != (int)candidate)
                    throw new InvalidOperationException("بارگذاری پذیرش مقصد کامل نشد.");
                parent.Controls.Remove(this);
                // بعد از قطعی شدن جابه‌جایی، خرابی آزادسازی فرم قبلی باعث بازگردانی ناقص نمی‌شود.
                try { Dispose(); } catch { }
            }
            catch
            {
                if (replacement != null)
                {
                    parent.Controls.Remove(replacement);
                    replacement.Dispose();
                }
                GL.dtEncCur = globalBefore;
                throw;
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("پذیرش تغییر نکرد: " + ex.Message,
                "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _encNavigationBusy = false;
        }
    }

    private void CheckReadOnly()
    {
        _ReadOnly = _encNavigationForcedReadOnly || _EncStatus > 2;

        btnServiceRegSave.Enabled = !_ReadOnly;
    }

    private void FormNull()
    {
        lueService.EditValue = null;
        lblServiceCode.Text = null;
        txtServicePrice.Text = null;
        txtServiceNum.Text = "1";
        ActiveControl = lueService;
        if (_encNavigationLoaded) CaptureServiceInputBaseline();
    }

    private void EncPageLoad()
    {
        var bllPage = new BLL.Page.Page();
        _dtEncPage = bllPage.EncPageLoad(_EncID, _ModID, _DepID, _PageID);

        _PageListRecNo = _dtEncPage.Rows.Count;

        if (_PageListRecNo > 0) // && _PageID==0)
        {
            _PageID = Convert.ToInt32(_dtEncPage.Rows[_PageListRecNo - 1]["PageID"].ToString());
            PageDataLoad();
            lblPageList.Text = "صفحه " + _PageListRecNo + " از " + _dtEncPage.Rows.Count;
        }
    }

    private void PageDataLoad()
    {
        if (_dtEncPage.Rows.Count == 0) return;

        var rowPage = _dtEncPage.Select("PageID=" + _PageID)[0];
        // lblPageID.Text = _PageID.ToString();

        _PageDate = rowPage["Date"].ToString();
        lblPageID.Text = rowPage["PageCode"].ToString();
        datPageDate.DateTime = DateTime.Parse(rowPage["Date"].ToString());
        timPageTime.Time = DateTime.Parse(rowPage["Date"].ToString());
        lueDrTechAssist.EditValue = Convert.ToInt32(rowPage["DrTechAssist"]);
        ServiceRegLoad(_PageID);
    }

    private void ServiceRegLoad(int pageID)
    {
        var bllServiceLerg = new BLL.ServiceReg.ServiceReg();
        if (_WithDrug) _dtServiceReg = bllServiceLerg.ServiceRegLoad(pageID);

        if (!_WithDrug) _dtServiceReg = bllServiceLerg.ServiceRegWithoutDrugLoad(pageID);

        grdServiceReg.DataSource = _dtServiceReg;
    }

    private void ServicePriceLoad()
    {
        if (_PageDate == null) _PageDate = DBNull.Value;

        _dtServicePrice = _bllServicePrice.ServicePriceLoad(_PageDate, _ServiceID, _EncID, _DrIDFunctor, _IsOIC,
            _ManualPrice, _IsOpr);

        if (_dtServicePrice.Rows.Count > 0 && !_IsManualPrice)
        {
            _ServiceTotalPrice = Convert.ToInt32(_dtServicePrice.Rows[0]["TotalPrice"]);
            txtServicePrice.Text = _ServiceTotalPrice.ToString();
        }
        else
        {
            txtServicePrice.Text = "0";
        }
    }

    private bool SetSubsidyPreview(DataRow row)
    {
        if (!_hasSubsidySupport)
        {
            row["SubsidyAmount"] = 0;
            row["SubsidyApproved"] = 0;
            row["SubsidyPayStatus"] = 0;
            return true;
        }

        try
        {
            var amount = _bllServiceReg.SubsidyPreview(_EncID, _PageID,
                Convert.ToInt32(row["ServiceID"]), Convert.ToDouble(row["Num"]));
            row["SubsidyAmount"] = amount;
            row["SubsidyApproved"] = amount;
            row["SubsidyPayStatus"] = 0;
            return true;
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("پیش‌نمایش یارانه محاسبه نشد و خدمت اضافه نشد:\n" + ex.Message,
                "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    private void btnServiceAdd_Click(object sender, EventArgs e)
    {
        if (_IsEditRow && Convert.ToInt32(lueService.EditValue) > 0 && _rowCurServie != null)
        {
            EditService();
            return;
        }

        if (Convert.ToInt32(lueService.EditValue) > 0 && _rowCurServie != null)
        {
            var _ServiceNum = Convert.ToDouble(txtServiceNum.Text);

            var rowService = _dtServiceReg.NewRow();
            rowService["RecNo"] = _dtServiceReg.Rows.Count + 1;

            rowService["CRUD"] = 0;
            rowService["SRID"] = 0;
            rowService["DrID"] = _DrIDFunctor;
            rowService["DrName"] = lueDrFunctor.Properties.GetDisplayText(_DrIDFunctor);
            rowService["ServiceID"] = _ServiceID;
            rowService["ServiceCategory"] = _ServiceCategoryID;
            rowService["ServiceCode"] = _ServiceCode;
            rowService["ServiceName"] = _ServiceName;

            rowService["TotalPrice"] = _ServiceTotalPrice;
            rowService["Num"] = _ServiceNum;
            rowService["IsManualPrice"] = _IsManualPrice;

            rowService["TotalAmount"] = _ServiceTotalPrice * _ServiceNum;


            if (_IsManualPrice)
            {
                // rowService["Price"] = 0;
                rowService["IsManualPrice"] = _IsManualPrice;
                rowService["TotalAmount"] = Convert.ToDouble(txtServicePrice.EditValue);
            }

            if (!SetSubsidyPreview(rowService)) return;
            _dtServiceReg.Rows.Add(rowService);
        }
        //else
        //{
        //    ucMessageAddReg1.Visible = true;
        //}

        grdServiceReg.DataSource = _dtServiceReg;

        FormNull();

        ActiveControl = lueService;
    }

    private void EditService()
    {
        var rowService = _dtServiceReg.Select("RecNO=" + _RecNoServiceReg)[0];

        rowService["CRUD"] = 3;

        rowService["ServiceID"] = _rowCurServie["ServiceId"];
        rowService["ServiceCode"] = _rowCurServie["ServiceCode"];
        rowService["ServiceName"] = _rowCurServie["Name"];
        //rowService["Price"] = _rowCurServie["Price"];
        rowService["Num"] = txtServiceNum.Text;
        rowService["IsManualPrice"] = false;

        //double price = Convert.ToDouble(_rowCurServie["Price"]);
        var ManualPrice = Convert.ToDouble(txtServicePrice.EditValue);
        var IsNamualPrice = Convert.ToBoolean(_rowCurServie["IsManualPrice"]);

        if (IsNamualPrice)
        {
            rowService["Num"] = Convert.ToInt32(1);
            rowService["Price"] = 0;
            rowService["IsManualPrice"] = IsNamualPrice;
            rowService["TotalAmount"] = txtServicePrice.EditValue;
        }

        _IsEditRow = false;
        FormNull();

        ActiveControl = lueService;
    }

    private void lueService_EditValueChanged(object sender, EventArgs e)
    {
        var row = lueService.Properties.GetDataSourceRowByKeyValue(lueService.EditValue) as DataRowView;

        if (row == null) return;

        var serviceType = Convert.ToInt32(row["ServiceType"]);


        if (Convert.ToInt32(lueService.EditValue) == 0)
        {
        }

        else if (Convert.ToInt32(lueService.EditValue) > 0 && serviceType > 0)
        {
            _rowCurServie = lueService.Properties.GetDataSourceRowByKeyValue(lueService.EditValue) as DataRowView;
            lblServiceCode.Text = _rowCurServie["ServiceCode"].ToString();

            _ServiceID = Convert.ToInt32(_rowCurServie["ServiceID"]);
            _ServiceCode = _rowCurServie["ServiceCode"].ToString();
            _ServiceName = _rowCurServie["Name"].ToString();

            _ServiceCategoryID = Convert.ToInt32(_rowCurServie["ServiceCategory"]);
            _DrIDFunctor = Convert.ToInt32(lueDrFunctor.EditValue);
            _IsOIC = chkIsOIC.Checked;
            _IsManualPrice = Convert.ToBoolean(_rowCurServie["IsManualPrice"]);


            ServicePriceLoad();

            txtServicePrice.Enabled = _IsManualPrice;
        }

        //for ServicePackage
        else if (Convert.ToInt32(lueService.EditValue) > 0 && serviceType < 0)
        {
            ServicePackageItemLoad(Convert.ToInt32(row["ServiceID"]));
        }
    }

    private void ServicePackageItemLoad(int servicePackageID)
    {
        //nima

        _dtServicePackageItem = _bllServiceReg.ServicePakageItemLoad(servicePackageID);

        if (_dtServicePackageItem.Rows.Count > 0)
        {
            var bindingSource = (BindingSource)lueService.Properties.DataSource;
            var dtService = (DataTable)bindingSource.DataSource;

            var packageRows = new System.Collections.Generic.List<DataRow>();
            foreach (DataRow rowPItem in _dtServicePackageItem.Rows)
            {
                // Find the row that matches the value.
                var rowServiceSel = dtService.Select("ServiceCode = " + rowPItem["ServiceCode"])[0];


                var _ServiceNum = Convert.ToDouble(rowPItem["ServiceNum"]);


                _ServiceID = Convert.ToInt32(rowServiceSel["ServiceID"]);
                _ServiceCode = rowServiceSel["ServiceCode"].ToString();
                _ServiceName = rowServiceSel["Name"].ToString();

                _ServiceCategoryID = Convert.ToInt32(rowServiceSel["ServiceCategory"]);
                _DrIDFunctor = Convert.ToInt32(lueDrFunctor.EditValue);
                _IsOIC = chkIsOIC.Checked;
                _IsManualPrice = false;

                ServicePriceLoad();


                var rowService = _dtServiceReg.NewRow();
                rowService["RecNo"] = _dtServiceReg.Rows.Count + 1;

                rowService["CRUD"] = 0;
                rowService["SRID"] = 0;
                rowService["DrID"] = _DrIDFunctor;
                rowService["DrName"] = lueDrFunctor.Properties.GetDisplayText(_DrIDFunctor);

                rowService["ServiceID"] = _ServiceID;
                rowService["ServiceCategory"] = _ServiceCategoryID;
                rowService["ServiceCode"] = _ServiceCode;
                rowService["ServiceName"] = _ServiceName;

                rowService["TotalPrice"] = _ServiceTotalPrice;

                rowService["Num"] = _ServiceNum;
                rowService["IsManualPrice"] = _IsManualPrice;

                rowService["TotalAmount"] = _ServiceTotalPrice * _ServiceNum;


                if (!SetSubsidyPreview(rowService))
                {
                    foreach (DataRow added in packageRows) _dtServiceReg.Rows.Remove(added);
                    return;
                }
                _dtServiceReg.Rows.Add(rowService);
                packageRows.Add(rowService);
            }

            grdServiceReg.DataSource = _dtServiceReg;
            btnServiceRegSave_Click(null, null);

            FormNull();
            ActiveControl = lueService;
        }
    }

    private bool CheckValidation()
    {
        var isValid = true;

        if (string.IsNullOrEmpty(txtEncID.Text))
        {
            txtEncID.ErrorText = "لطفا کد را وارد نمایید";

            isValid = false;
        }

        return isValid;
    }

    private void btnServiceRegSave_Click(object sender, EventArgs e)
    {
        if (!grvServiceReg.PostEditor() || !grvServiceReg.UpdateCurrentRow()) return;
        if (SaveSubsidyEditsIfAny()) return;
        if (!CheckValidation()) return;

        var date2 = datPageDate2.Text + " " + timPageTime2.Text;
        var date3 = datPageAnsDate.Text + " " + timPageAnsTime.Text;


        var bllPage = new BLL.Page.Page();
        var dtPage = bllPage.PageSave(_ModID, _DepID, _StorageID, _StoragePeriodID, _EncID, GL.UserPersID, _PageID,
            date2,
            date3,
            Convert.ToInt32(lueDrApplicant.EditValue),
            Convert.ToInt32(lueDrTechAssist.EditValue));

        _PageID = (int)dtPage.Rows[0]["PageID"];

        // lblPageID.Text = dtPage.Rows[0]["PageID"].ToString();
        lblPageID.Text = dtPage.Rows[0]["PageCode"].ToString();


        var bllEncServiceControl = new EncServiceControl();
        if (_ModID == 7 || _ModID == 8)
            bllEncServiceControl.EncServiceControlSave(_EncID, 2, _dtServiceReg.Select("CRUD<>4").Length > 0);

        ServiceRegSave();
        bllPage.PageAmountSave(_PageID);

        EncPageLoad();
        PageDataLoad();
        CapturePageBaseline();

        ucShowTextRegSave.ShowText("خدمات ذخیره گردید", 5000);
    }

    private void ServiceRegSave()
    {
        if (_dtServiceReg.Rows.Count == 0) return;

        int crud;
        var TotalAmountManual = 0;
        bool IsManualPrice;


        DataTable dtService = null;
        var result = _dtServiceReg.Select("CRUD<>2");

        if (result.Length > 0) dtService = result.CopyToDataTable();

        if (dtService == null) return;

        foreach (DataRow row in dtService.Rows)
        {
            crud = Convert.ToInt32(row["CRUD"]);
            //قیمت دستی
            IsManualPrice = Convert.ToBoolean(row["IsManualPrice"]);
            if (IsManualPrice) TotalAmountManual = Convert.ToInt32(row["TotalAmount"]);

            _bllServiceReg.ServiceRegSave
            (crud, _EncID, _PageID, _StorageID, _StoragePeriodID, row["DrID"], row["SRID"], row["ServiceID"],
                row["Num"], row["ServiceCategory"], TotalAmountManual, GL.UserPersID
            );

            if (crud == 0) row["CRUD"] = 2;

            if (crud == 4) row.Delete();
        }
    }

    private void panelControl1_Paint(object sender, PaintEventArgs e)
    {
        Control.TextEditLine(datPageDate, e);
        Control.TextEditLine(datPageAnsDate, e);
        Control.TextEditLine(lueDrApplicant, e);
        Control.TextEditLine(lueDrFunctor, e);
        Control.TextEditLine(timPageTime, e);
        Control.TextEditLine(timPageAnsTime, e);
        Control.TextEditLine(lueDrTechAssist, e);
        Control.TextEditLine(datPageDate2, e);
        Control.TextEditLine(timPageTime2, e);
    }

    private void btnServiceDel_Click(object sender, EventArgs e)
    {
        var rows = grvServiceReg.GetSelectedRows();
        foreach (var i in rows)
        {
            var NO = Convert.ToInt32(grvServiceReg.GetDataRow(i)["RecNo"].ToString());

            var row = _dtServiceReg.Select("RecNo=" + NO)[0];

            if (Convert.ToInt32(row["SRID"]) == 0)
                row.Delete();
            else
                row["CRUD"] = 4;
        }
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        var panUC = Parent as PanelControl;
        panUC.Controls.Clear();

        var ucEncCur = new UcEncCur
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom,
            Dock = DockStyle.Fill,
            _ModID = _ModID,
            _DepID = _DepID,
            _EncID = _EncID
        };
        panUC.Controls.Add(ucEncCur);
    }

    private void grvServiceReg_RowCellStyle(object sender, RowCellStyleEventArgs e)
    {
        var view = sender as GridView;

        var crud = Convert.ToInt32(view.GetRowCellValue(e.RowHandle, "CRUD"));
        if (crud == 4) e.Appearance.BackColor = Color.PaleVioletRed;

        // یارانه ارزی: رنگ‌آمیزی ستون یارانه
        if (e.Column.FieldName == "SubsidyAmount")
        {
            var subsidy = 0;
            int.TryParse(view.GetRowCellValue(e.RowHandle, "SubsidyAmount")?.ToString(), out subsidy);
            if (subsidy > 0)
            {
                var status = 0;
                int.TryParse(view.GetRowCellValue(e.RowHandle, "SubsidyPayStatus")?.ToString(), out status);
                e.Appearance.BackColor = status switch
                {
                    2 => Color.LightPink,       // رد کامل
                    3 => Color.LightYellow,     // تأیید بخشی
                    1 => Color.LightGreen,      // تأیید کامل
                    _ => Color.LightCyan        // در انتظار
                };
                e.Appearance.Options.UseBackColor = true;
            }
        }
        // پایان یارانه ارزی
    }

    private void lueService_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == 43 && _rowCurServie != null)
        {
            btnServiceAdd_Click(sender, e);
            //EncSearch(int.Parse(txtEncID.Text));
            lueService.EditValue = null;
            e.KeyChar = (char)0;
        }
    }

    private void lblPagePreRec_Click(object sender, EventArgs e)
    {
        PageNavigate(-1);
    }

    private void lblInsurance2_Click(object sender, EventArgs e)
    {
        var frmInsurance2Intro = new FrmInsurance2Intro
        {
            _ModID = _ModID,
            _DepID = _DepID,
            _EncID = _EncID,
            _PageID = _PageID
        };
        var result = frmInsurance2Intro.ShowDialog();
    }

    private void lblPageNextRec_Click(object sender, EventArgs e)
    {
        PageNavigate(1);
    }

    private void PageNavigate(int navigate)
    {
        if (_dtEncPage.Rows.Count == 0) return;

        bool pageWasClean = _savedPageFields != null && _PageID == _savedPageId &&
            SameFields(_savedPageFields, PageFields());
        _PageListRecNo = Convert.ToInt32(_dtEncPage.Select("PageID=" + _PageID)[0]["RecNo"]);
        _PageListRecNo = _PageListRecNo + navigate;
        if ((_PageListRecNo >= 1 && _PageListRecNo <= _dtEncPage.Rows.Count && _PageListRecNo > 0)
            || (_PageListRecNo <= _dtEncPage.Rows.Count && _PageListRecNo > 0 && _PageListRecNo > 0))
        {
            _PageID = Convert.ToInt32(_dtEncPage.Rows[_PageListRecNo - 1]["PageID"].ToString());

            if (_PageID > 0) PageDataLoad();
            if (pageWasClean) CapturePageBaseline();

            lblPageList.Text = "صفحه " + _PageListRecNo + " از " + _dtEncPage.Rows.Count;
        }
    }

    private void lblPageNew_Click(object sender, EventArgs e)
    {
        _PageID = 0;
        _dtServiceReg.Clear();
        grdServiceReg.DataSource = _dtServiceReg;

        lblPageID.Text = null;


        datPageDate.Text = "";
        timPageTime.Time = Convert.ToDateTime("00:00");

        datPageAnsDate.Text = "";
        timPageAnsTime.Time = Convert.ToDateTime("00:00");
    }

    private void btnServiceEdit_Click(object sender, EventArgs e)
    {
        _IsEditRow = true;
        var row = grvServiceReg.GetDataRow(grvServiceReg.FocusedRowHandle);

        _RecNoServiceReg = Convert.ToInt32(row["RecNo"]);
        lueService.EditValue = row["ServiceID"];
        txtServiceNum.Text = row["Num"].ToString();
        lueDrFunctor.Text = row["DrName"].ToString();
    }
}