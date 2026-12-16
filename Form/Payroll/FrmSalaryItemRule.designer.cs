namespace Saman.Form.Payroll
{
    partial class FrmSalaryItemRule
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panTop = new DevExpress.XtraEditors.PanelControl();
            this.lblTitle = new DevExpress.XtraEditors.LabelControl();
            this.lueContractType = new DevExpress.XtraEditors.LookUpEdit();
            this.lblSummary = new DevExpress.XtraEditors.LabelControl();
            this.lblHint = new DevExpress.XtraEditors.LabelControl();
            this.panBottom = new DevExpress.XtraEditors.PanelControl();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.btnCreateBaseline = new DevExpress.XtraEditors.SimpleButton();
            this.btnClose = new DevExpress.XtraEditors.SimpleButton();
            this.grdRule = new DevExpress.XtraGrid.GridControl();
            this.grvRule = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colRecNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colComponentName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colRuleSubjectName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIsInclude = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colStartDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEndDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIsActive = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colExplain = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIsIncludeInt = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.panTop)).BeginInit();
            this.panTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lueContractType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panBottom)).BeginInit();
            this.panBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdRule)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grvRule)).BeginInit();
            this.SuspendLayout();
            //
            // panTop
            //
            this.panTop.Controls.Add(this.lblHint);
            this.panTop.Controls.Add(this.lblSummary);
            this.panTop.Controls.Add(this.lueContractType);
            this.panTop.Controls.Add(this.lblTitle);
            this.panTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panTop.Location = new System.Drawing.Point(0, 0);
            this.panTop.Name = "panTop";
            this.panTop.Size = new System.Drawing.Size(984, 92);
            this.panTop.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitle.Appearance.Font = new System.Drawing.Font("IRANSansFaNum", 10F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Appearance.Options.UseFont = true;
            this.lblTitle.Location = new System.Drawing.Point(836, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(118, 22);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "نوع قرارداد حکم:";
            //
            // lueContractType
            //
            this.lueContractType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lueContractType.Location = new System.Drawing.Point(636, 10);
            this.lueContractType.Name = "lueContractType";
            this.lueContractType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lueContractType.Properties.NullText = "انتخاب نوع قرارداد...";
            this.lueContractType.Properties.PopupSizeable = false;
            this.lueContractType.Size = new System.Drawing.Size(190, 28);
            this.lueContractType.TabIndex = 1;
            //
            // lblSummary
            //
            this.lblSummary.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSummary.Appearance.Font = new System.Drawing.Font("IRANSansFaNum", 9F, System.Drawing.FontStyle.Bold);
            this.lblSummary.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(90)))), ((int)(((byte)(158)))));
            this.lblSummary.Appearance.Options.UseFont = true;
            this.lblSummary.Appearance.Options.UseForeColor = true;
            this.lblSummary.Location = new System.Drawing.Point(636, 48);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(318, 20);
            this.lblSummary.TabIndex = 2;
            //
            // lblHint
            //
            this.lblHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHint.Appearance.Font = new System.Drawing.Font("IRANSansFaNum", 8F);
            this.lblHint.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblHint.Appearance.Options.UseFont = true;
            this.lblHint.Appearance.Options.UseForeColor = true;
            this.lblHint.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblHint.Location = new System.Drawing.Point(12, 14);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(610, 60);
            this.lblHint.TabIndex = 3;
            this.lblHint.Text = "هر ردیف = یک تصمیم برای یک جزء، یک موضوع (بیمه/مالیات) و یک نوع قرارداد حکم.\r\nتاریخ‌ها مثل 1405/09/01؛ خالی = بدون محدودیت. تغییرات فقط روی محاسبه‌های بعدی اثر می‌گذارد.";
            //
            // panBottom
            //
            this.panBottom.Controls.Add(this.btnClose);
            this.panBottom.Controls.Add(this.btnCreateBaseline);
            this.panBottom.Controls.Add(this.btnSave);
            this.panBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panBottom.Location = new System.Drawing.Point(0, 560);
            this.panBottom.Name = "panBottom";
            this.panBottom.Size = new System.Drawing.Size(984, 52);
            this.panBottom.TabIndex = 2;
            //
            // btnSave
            //
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(90)))), ((int)(((byte)(158)))));
            this.btnSave.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnSave.Appearance.Options.UseBackColor = true;
            this.btnSave.Appearance.Options.UseForeColor = true;
            this.btnSave.AppearanceHovered.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnSave.AppearanceHovered.Font = new System.Drawing.Font("IRANSansFaNum", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.AppearanceHovered.Options.UseBackColor = true;
            this.btnSave.AppearanceHovered.Options.UseFont = true;
            this.btnSave.Location = new System.Drawing.Point(806, 10);
            this.btnSave.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.btnSave.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnSave.Name = "btnSave";
            this.btnSave.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            this.btnSave.Size = new System.Drawing.Size(160, 32);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "ذخیره تغییرات";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnCreateBaseline
            //
            this.btnCreateBaseline.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreateBaseline.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(83)))), ((int)(((byte)(83)))));
            this.btnCreateBaseline.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnCreateBaseline.Appearance.Options.UseBackColor = true;
            this.btnCreateBaseline.Appearance.Options.UseForeColor = true;
            this.btnCreateBaseline.AppearanceHovered.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.btnCreateBaseline.AppearanceHovered.Font = new System.Drawing.Font("IRANSansFaNum", 9F, System.Drawing.FontStyle.Bold);
            this.btnCreateBaseline.AppearanceHovered.Options.UseBackColor = true;
            this.btnCreateBaseline.AppearanceHovered.Options.UseFont = true;
            this.btnCreateBaseline.Location = new System.Drawing.Point(636, 10);
            this.btnCreateBaseline.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.btnCreateBaseline.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnCreateBaseline.Name = "btnCreateBaseline";
            this.btnCreateBaseline.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            this.btnCreateBaseline.Size = new System.Drawing.Size(160, 32);
            this.btnCreateBaseline.TabIndex = 1;
            this.btnCreateBaseline.Text = "ایجاد ردیف‌های پایه";
            this.btnCreateBaseline.Click += new System.EventHandler(this.btnCreateBaseline_Click);
            //
            // btnClose
            //
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnClose.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnClose.Appearance.Options.UseBackColor = true;
            this.btnClose.AppearanceHovered.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btnClose.AppearanceHovered.Font = new System.Drawing.Font("IRANSansFaNum", 9F, System.Drawing.FontStyle.Bold);
            this.btnClose.AppearanceHovered.Options.UseBackColor = true;
            this.btnClose.AppearanceHovered.Options.UseFont = true;
            this.btnClose.Location = new System.Drawing.Point(12, 10);
            this.btnClose.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.btnClose.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnClose.Name = "btnClose";
            this.btnClose.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            this.btnClose.Size = new System.Drawing.Size(90, 32);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "بستن";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // grdRule
            //
            this.grdRule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdRule.Location = new System.Drawing.Point(0, 92);
            this.grdRule.MainView = this.grvRule;
            this.grdRule.Name = "grdRule";
            this.grdRule.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grdRule.Size = new System.Drawing.Size(984, 468);
            this.grdRule.TabIndex = 1;
            this.grdRule.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.grvRule});
            //
            // grvRule
            //
            this.grvRule.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colRecNo,
            this.colComponentName,
            this.colRuleSubjectName,
            this.colIsInclude,
            this.colStartDate,
            this.colEndDate,
            this.colIsActive,
            this.colExplain,
            this.colIsIncludeInt});
            this.grvRule.GridControl = this.grdRule;
            this.grvRule.Name = "grvRule";
            this.grvRule.OptionsBehavior.Editable = true;
            this.grvRule.OptionsSelection.MultiSelect = false;
            this.grvRule.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None;
            this.grvRule.OptionsView.ShowGroupPanel = false;
            //
            // colRecNo
            //
            this.colRecNo.Caption = "ردیف";
            this.colRecNo.FieldName = "RecNo";
            this.colRecNo.Name = "colRecNo";
            this.colRecNo.OptionsColumn.AllowEdit = false;
            this.colRecNo.Visible = true;
            this.colRecNo.VisibleIndex = 0;
            this.colRecNo.Width = 45;
            //
            // colComponentName
            //
            this.colComponentName.Caption = "جزء";
            this.colComponentName.FieldName = "ComponentName";
            this.colComponentName.Name = "colComponentName";
            this.colComponentName.OptionsColumn.AllowEdit = false;
            this.colComponentName.Visible = true;
            this.colComponentName.VisibleIndex = 1;
            this.colComponentName.Width = 170;
            //
            // colRuleSubjectName
            //
            this.colRuleSubjectName.Caption = "موضوع";
            this.colRuleSubjectName.FieldName = "RuleSubjectName";
            this.colRuleSubjectName.Name = "colRuleSubjectName";
            this.colRuleSubjectName.OptionsColumn.AllowEdit = false;
            this.colRuleSubjectName.Visible = true;
            this.colRuleSubjectName.VisibleIndex = 2;
            this.colRuleSubjectName.Width = 80;
            //
            // colIsInclude
            //
            this.colIsInclude.Caption = "مشمول";
            this.colIsInclude.FieldName = "IsInclude";
            this.colIsInclude.Name = "colIsInclude";
            this.colIsInclude.Visible = true;
            this.colIsInclude.VisibleIndex = 3;
            this.colIsInclude.Width = 65;
            //
            // colStartDate
            //
            this.colStartDate.Caption = "از تاریخ";
            this.colStartDate.FieldName = "StartDate";
            this.colStartDate.Name = "colStartDate";
            this.colStartDate.Visible = true;
            this.colStartDate.VisibleIndex = 4;
            this.colStartDate.Width = 100;
            //
            // colEndDate
            //
            this.colEndDate.Caption = "تا تاریخ";
            this.colEndDate.FieldName = "EndDate";
            this.colEndDate.Name = "colEndDate";
            this.colEndDate.Visible = true;
            this.colEndDate.VisibleIndex = 5;
            this.colEndDate.Width = 100;
            //
            // colIsActive
            //
            this.colIsActive.Caption = "فعال";
            this.colIsActive.FieldName = "IsActive";
            this.colIsActive.Name = "colIsActive";
            this.colIsActive.Visible = true;
            this.colIsActive.VisibleIndex = 6;
            this.colIsActive.Width = 55;
            //
            // colExplain
            //
            this.colExplain.Caption = "توضیحات";
            this.colExplain.FieldName = "Explain";
            this.colExplain.Name = "colExplain";
            this.colExplain.Visible = true;
            this.colExplain.VisibleIndex = 7;
            this.colExplain.Width = 320;
            //
            // colIsIncludeInt
            //
            this.colIsIncludeInt.Caption = "IsIncludeInt";
            this.colIsIncludeInt.FieldName = "IsIncludeInt";
            this.colIsIncludeInt.Name = "colIsIncludeInt";
            this.colIsIncludeInt.OptionsColumn.AllowEdit = false;
            this.colIsIncludeInt.Visible = false;
            //
            // FrmSalaryItemRule
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 612);
            this.Controls.Add(this.grdRule);
            this.Controls.Add(this.panBottom);
            this.Controls.Add(this.panTop);
            this.Font = new System.Drawing.Font("IRANSansFaNum", 9F);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmSalaryItemRule";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "قواعد بیمه و مالیات اقلام حقوق";
            this.Load += new System.EventHandler(this.FrmSalaryItemRule_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panTop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lueContractType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panBottom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdRule)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grvRule)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panTop;
        private DevExpress.XtraEditors.LabelControl lblTitle;
        private DevExpress.XtraEditors.LookUpEdit lueContractType;
        private DevExpress.XtraEditors.LabelControl lblSummary;
        private DevExpress.XtraEditors.LabelControl lblHint;
        private DevExpress.XtraEditors.PanelControl panBottom;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnCreateBaseline;
        private DevExpress.XtraEditors.SimpleButton btnClose;
        private DevExpress.XtraGrid.GridControl grdRule;
        private DevExpress.XtraGrid.Views.Grid.GridView grvRule;
        private DevExpress.XtraGrid.Columns.GridColumn colRecNo;
        private DevExpress.XtraGrid.Columns.GridColumn colComponentName;
        private DevExpress.XtraGrid.Columns.GridColumn colRuleSubjectName;
        private DevExpress.XtraGrid.Columns.GridColumn colIsInclude;
        private DevExpress.XtraGrid.Columns.GridColumn colStartDate;
        private DevExpress.XtraGrid.Columns.GridColumn colEndDate;
        private DevExpress.XtraGrid.Columns.GridColumn colIsActive;
        private DevExpress.XtraGrid.Columns.GridColumn colExplain;
        private DevExpress.XtraGrid.Columns.GridColumn colIsIncludeInt;
    }
}
