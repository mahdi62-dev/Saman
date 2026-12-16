# پاپ‌آپ «قواعد بیمه و مالیات اقلام حقوق» — راهنمای نصب

## چه چیزی ساخته شد؟
- در بالای صفحه **محاسبه حقوق** (`UcSalaryCalc`) یک دکمه آیکونی «قواعد» کنار دکمه گزارش‌ها اضافه شد.
- کلیک روی آن، پاپ‌آپ **`FrmSalaryItemRule`** را باز می‌کند:
  - انتخاب **نوع قرارداد حکم** (از `vADR` با `ADName='ContractType'`)
  - گرید DevExpress با گروه‌بندی **بیمه / مالیات** و **زیرمجموعه (جمع قلم‌های مشمول)** در ردیف گروه
  - خلاصه بالای گرید: «بیمه: X از Y قلم مشمول | مالیات: X از Y قلم مشمول»
  - ویرایش مستقیم: مشمول / فعال / از تاریخ / تا تاریخ / توضیحات + دکمه «ذخیره تغییرات»
  - دکمه «ایجاد ردیف‌های پایه» برای نوع قراردادی که هنوز ردیفی ندارد (همان مقادیر فرمول فعلی؛ تکراری ساخته نمی‌شود)
  - اعتبارسنجی فرمت تاریخ (مثل `1405/09/01` یا خالی) قبل از ذخیره

## اصلاحیه نسخه دوم (رفع ۲ خطای Build)
1. `CS0246 GridGroupSummaryItem`: کلاس در DevExpress 20.2 در namespace `DevExpress.XtraGrid` است و سازنده ۴ پارامتری دارد:
   `new DevExpress.XtraGrid.GridGroupSummaryItem(SummaryItemType.Sum, "IsIncludeInt", colIsIncludeInt, "قلم مشمول: {0}")`
   + `OptionsBehavior.AlignGroupSummaryInGroupRow = True` (نمایش زیرمجموعه داخل ردیف گروه، مثل گریدهای موجود پروژه).
2. `CS1061 SelectedIndexChanged`: رویداد `LookUpEdit`، `SelectedIndexChanged` ندارد → به `EditValueChanged` تغییر کرد (هندلر هم rename شد).

**فقط فایل `Form/Payroll/FrmSalaryItemRule.cs` عوض شده** — بقیه فایل‌ها همان نسخه قبلی هستند. اگر نسخه قبلی را نصب کرده‌اید، فقط همین یک فایل را جایگزین کنید.

> 🔎 **تشخیص نسخه:** اول فایل `Form/Payroll/FrmSalaryItemRule.cs` در پروژه باید با این دو خط شروع شود:
> `// نسخه 2 — اصلاحیه Build: GridGroupSummaryItem ...` و `// اگر این خط را در فایل پروژه نمی‌بینید، فایل قدیمی را کپی کرده‌اید.`
> اگر این دو خط را نمی‌بینید یعنی فایل قدیمی هنوز در پروژه است — فایل جدید را از ZIP روی مسیر `C:\@Source\@HIS\Form\Payroll\FrmSalaryItemRule.cs` کپی/جایگزین کنید و بعد Build بگیرید (اگر Visual Studio فایل را باز دارد، ببندیدش یا Revert کنید).

## اصلاحیه نسخه سوم — باگ ذخیره در گرید گروه‌بندی‌شده (مهم)

**علامت:** تیک «مشمول» را برمی‌دارید، «ذخیره تغییرات» می‌زنید، پیام موفقیت می‌آید ولی بعد از محاسبه اثری ندارد.

**علت:** در `btnSave_Click` حلقه روی `grvRule.GetDataRow(i)` با `i` از `0` تا `DataRowCount-1` می‌چرخید. در DevExpress وقتی گرید **گروه‌بندی‌شده** است (گروه بیمه/مالیات)، ردیف‌های گروه هم handle مستقل اشغال می‌کنند؛ بنابراین `GetDataRow(i)` برای بعضی handleها `null` می‌شود (ردیف میانی/آخرِ گرید جا می‌افتد) و بخشی از تغییرات اصلاً UPDATE نمی‌شود. یعنی ممکن بود تیک ردیف ۵ یا ۶ (مثل سنوات) ذخیره نشود.

**اصلاح:** حلقهٔ ذخیره و اعتبارسنجی مستقیم از `DataTable` مقید به گرید (`grdRule.DataSource as DataTable`) می‌خواند — همه ردیف‌ها بدون استثنا ذخیره می‌شوند:

```csharp
var dt = grdRule.DataSource as DataTable;
foreach (DataRow row in dt.Rows) { ... SalaryItemRuleSave(row["RuleID"], ...); }
```

**فقط فایل `Form/Payroll/FrmSalaryItemRule.cs` عوض شده** — همان یک فایل را جایگزین کنید.


## نصب (دو روش)

### روش ۱ — جایگزینی مستقیم فایل‌ها
فایل‌های داخل ZIP را با همان مسیر روی پروژه کپی کنید (جایگزین کنید):
- `BLL/Payroll/SalaryItemRule.cs` ← جدید
- `Form/Payroll/FrmSalaryItemRule.cs` ← جدید (نسخه اصلاح‌شده)
- `Form/Payroll/FrmSalaryItemRule.designer.cs` ← جدید
- `Icons/sliders.svg` ← جدید
- `UC/Payroll/UcSalaryCalc.cs` ← جایگزین (فقط ۳ تغییر: using، لود آیکون در Load، هندلر دکمه)
- `UC/Payroll/UcSalaryCalc.Designer.cs` ← جایگزین (فقط دکمه `btnSalaryItemRule`)
- `Saman.csproj` ← جایگزین (فقط ۴ ورودی جدید)

> ⚠️ اگر روی فایل‌های `UcSalaryCalc` یا `Saman.csproj` تغییر محلی دیگری هم داده‌اید، روش ۲ را استفاده کنید.

### روش ۲ — اعمال دستی تغییرات
1. سه فایل جدید و `sliders.svg` را با همان مسیر اضافه کنید.
2. در `Saman.csproj`: ورودی‌های `BLL\Payroll\SalaryItemRule.cs`، دو فایل `Form\Payroll\FrmSalaryItemRule` و `Content Icons\sliders.svg` را اضافه کنید (نمونه در فایل ZIP).
3. در `UcSalaryCalc.Designer.cs` دکمه `btnSalaryItemRule` را اضافه کنید (محل: کنار `dropDownButton2`، مختصات ~`(100, 73)`، اندازه `95×33`).
4. در `UcSalaryCalc.cs`: `using Saman.Form.Payroll;` + لود آیکون SVG در `UcSalaryCalc_Load` + هندلر `btnSalaryItemRule_Click` که `FrmSalaryItemRule` را `ShowDialog` می‌کند.

## پیش‌نیاز دیتابیسی
جدول `dbo.SalaryItemRule` و ویو `dbo.vSalaryItemRule` باید در دیتابیس SamanERP موجود باشند
(اسکریپت‌های `Alfa_SamanERP_SalaryItemRule_v2b_RuleRows.sql` + `..._Fix1.sql` + Seedها که قبلاً اجرا شده‌اند).
بدون ردیف فعال برای یک نوع قرارداد، رفتار دقیقاً مثل فرمول فعلی می‌ماند.

## تست
1. پروژه را Build کنید.
2. صفحه محاسبه حقوق → دکمه «قواعد» → انتخاب نوع قرارداد → گرید باید ردیف‌های همان نوع را با گروه بیمه/مالیات و زیرمجموعه نشان دهد.
3. یک «مشمول» را بردارید → «ذخیره تغییرات» → محاسبه ماه جاری → فقط همان قلم برای همان نوع قرارداد تغییر می‌کند.
