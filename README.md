<div dir="rtl" align="right">

<div align="center">
  <a href="#"><img src="media/banner.png" alt="گاه‌نما — تقویم شمسی، اوقات شرعی و رادیوی رسمی ایران" width="100%"></a>
</div>

<h1 align="center">گاه‌نما <sub><sup>GahNama</sup></sub></h1>

<p align="center">
  <strong>تاریخ ایران، همیشه پیش چشم</strong><br>
  ویجت سبک تقویم شمسی برای ویندوز ۱۰ و ۱۱ که کنار ساعت می‌نشیند، اوقات شرعی را محاسبه می‌کند و رادیوی رسمی ایران را پخش می‌کند.
</p>

<p align="center">
  <img alt="نسخه" src="https://img.shields.io/badge/version-3.10.0-6E56FF?style=flat-square">
  <img alt="پلتفرم" src="https://img.shields.io/badge/platform-Windows%2010%20%7C%2011%20x64-0078D6?style=flat-square&logo=windows&logoColor=white">
  <img alt=".NET" src="https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet&logoColor=white">
  <img alt="مجوز" src="https://img.shields.io/badge/license-MIT-22C55E?style=flat-square">
  <img alt="زبان" src="https://img.shields.io/badge/lang-%D9%81%D8%A7%D8%B1%D8%B3%DB%8C-FF4D5A?style=flat-square">
  <a href="../../actions/workflows/build.yml"><img alt="Build" src="../../actions/workflows/build.yml/badge.svg"></a>
  <a href="../../releases/latest"><img alt="دانلود" src="https://img.shields.io/badge/download-latest%20release-8B7BFF?style=flat-square&logo=github"></a>
</p>

---

## گاه‌نما چیست؟

گاه‌نما یک برنامهٔ رومیزی بومی برای ویندوز است که عدد روز شمسی را روی آیکن کنار ساعت (System Tray) نشان می‌دهد. با یک کلیک، ویجت جمع‌وجور تقویم باز می‌شود: مناسبت‌ها و تعطیلات رسمی، معادل میلادی و قمری، ساعت دقیق ایران، حکمت روز و اوقات شرعی بر پایهٔ مختصات شهر انتخابی.

نسخهٔ ۳.۱۰.۰ مرکز اطلاعات داخلی (معرفی محصول، راهنمای نصب، حریم خصوصی، شرایط استفاده و امنیت) را در پنجره‌های هماهنگ با تم روشن و تاریک ارائه می‌کند و انتخاب رادیو را به شکل «سراسری یا استانی ← استان ← شبکه» بازطراحی کرده است.

> تقویم، داده‌های محلی و محاسبهٔ اوقات شرعی **آفلاین** کار می‌کنند. تنها بخش رادیو به اینترنت نیاز دارد.

---

## دانلود

آخرین نسخهٔ رسمی: **[انتشارها (Releases)](../../releases/latest)**

| بسته | حجم تقریبی | پیش‌نیاز | توضیح |
|:--|--:|:--|:--|
| **GahNama-Setup-Full-3.10.0.exe** | ۵۱ مگابایت | هیچ | پیشنهادی؛ .NET Desktop Runtime 8 داخل نصب‌کننده است |
| **GahNama-Setup-3.10.0.exe** | ۳٫۲ مگابایت | .NET Desktop Runtime 8 x64 | نسخهٔ سبک برای سیستم‌هایی که Runtime دارند |
| **GahNama-Portable-3.10.0.zip** | ۶۲۰ کیلوبایت | .NET Desktop Runtime 8 x64 | پرتابل؛ ابتدا کامل استخراج کنید و سپس `GahNama.exe` را اجرا کنید |
| **GahNama-Portable-Full-3.10.0.zip** | ۶۲ مگابایت | هیچ | پرتابل کامل؛ .NET Desktop Runtime داخل بسته است؛ ابتدا کامل استخراج کنید |

**بررسی یکپارچگی:** مقدار `SHA256` فایل‌های رسمی نسخهٔ ۳.۱۰.۰ در [`release/v3.10.0/SHA256SUMS-3.10.0.txt`](release/v3.10.0/SHA256SUMS-3.10.0.txt) منتشر شده است.

```powershell
Get-FileHash .\GahNama-Setup-Full-3.10.0.exe -Algorithm SHA256
```

> تا پیش از فعال‌شدن امضای عمومی کد، ویندوز ممکن است هشدار «ناشر ناشناس» نشان دهد. فایل را فقط از همین صفحهٔ انتشار یا وب‌سایت رسمی دریافت و Hash آن را بررسی کنید. [سیاست امضای کد](docs/CODE-SIGNING-POLICY.md)

---

## تصاویر

<table dir="rtl">
  <tr>
    <td align="center" width="50%"><img src="media/screenshots/widget-light.png" width="340" alt="ویجت تقویم — تم روشن"><br><sub><b>ویجت تقویم، اوقات شرعی و حکمت روز</b></sub></td>
    <td align="center" width="50%"><img src="media/screenshots/widget-dark.png" width="340" alt="ویجت تقویم — تم تاریک"><br><sub><b>تم تاریک</b></sub></td>
  </tr>
  <tr>
    <td align="center" width="50%"><img src="media/screenshots/radio-light.png" width="300" alt="ویجت رادیو — شبکه‌های سراسری"><br><sub><b>رادیو گاه‌نما — شبکه‌های رسمی ایران‌صدا</b></sub></td>
    <td align="center" width="50%"><img src="media/screenshots/settings-light.png" width="300" alt="تنظیمات"><br><sub><b>تنظیمات، مرکز اطلاعات و راهنمای داخلی</b></sub></td>
  </tr>
  <tr>
    <td align="center" width="50%"><img src="media/screenshots/city-picker-light.png" width="300" alt="انتخاب استان و شهر"><br><sub><b>انتخاب استان و شهر اوقات شرعی</b></sub></td>
    <td align="center" width="50%"><img src="media/screenshots/info-product.png" width="360" alt="معرفی محصول"><br><sub><b>معرفی محصول و اسناد داخلی</b></sub></td>
  </tr>
</table>

<p align="center">
  <img src="media/screenshots/tray-icon.png" width="48" alt="آیکن روز در System Tray"><br>
  <sub>عدد روز شمسی روی آیکن کنار ساعت</sub>
</p>

> تصاویر بالا با قابلیت رندر داخلی برنامه (`--render-widget`، `--render-radio`، `--render-settings`) از همان سورس نسخهٔ ۳.۱۰.۰ تولید شده‌اند.

---

## امکانات

### تقویم و تقویم‌نگاری
- تقویم شمسی با ناوبری صحیح ماه‌ها و نمایش مناسبت‌ها و تعطیلات رسمی
- معادل میلادی و قمری برای تاریخ انتخاب‌شده
- تمایز بصری تعطیلات با رنگ و نشان مستقل
- حکمت روزانه از امیرالمؤمنین (ع) با معنی و شمارهٔ حکمت

### اوقات شرعی
- محاسبهٔ آفلاین اذان صبح، طلوع، اذان ظهر، غروب و اذان مغرب
- انتخاب استان و شهر از میان ۱٬۱۳۷ شهر ایران با نگه‌داری انتخاب کاربر
- نمایش شفاف افق شهر، روش محاسبه و مختصات مورد استفاده

### رادیو
- ۱۹ شبکهٔ سراسری و ۳۷ شبکهٔ استانی رسمی ایران‌صدا
- انتخاب «سراسری یا استانی ← استان ← شبکه»
- بافر زنده، دریافت پیوستهٔ قطعه‌های جدید و اتصال مجدد خودکار
- عبور خودکار از قطعهٔ معیوب و پایش خروجی صدا
- تنظیم موج، تعویض قبلی/بعدی، صدای آنالوگ تعویض موج و ادامهٔ پخش هنگام مخفی‌شدن ویجت

### ظاهر و تجربهٔ کاربری
- رابط بومی WPF با فونت فارسی داخلی (Vazirmatn)
- تم روشن و تاریک با تغییر فوری و ذخیرهٔ انتخاب کاربر
- ویجت جمع‌وجور کنار ساعت و Tooltip شامل نام روز، تاریخ کامل و وضعیت تعطیلی
- پنجرهٔ کوچک تنظیمات و مرکز اطلاعات محصول

### فنی
- جلوگیری از اجرای هم‌زمان چند نسخه
- ذخیرهٔ اتمیک تنظیمات و گزارش خطای محلی برای عیب‌یابی
- اجرای اختیاری همراه با ویندوز
- نصاب سبک و نصاب کامل آفلاین؛ سازگار با ویندوز ۱۰/۱۱ نسخهٔ ۶۴ بیتی

---

## نصب و اجرا

**پیش‌نیازها:** ویندوز ۱۰ نسخهٔ 1607 یا جدیدتر، یا ویندوز ۱۱ — ۶۴ بیتی.

1. بستهٔ مناسب را از [انتشارها](../../releases/latest) دریافت کنید.
2. اگر نسخهٔ قبلی باز است، از منوی کنار ساعت «خروج» را بزنید.
3. نصب‌کننده را اجرا کنید؛ مسیر پیش‌فرض در پوشهٔ کاربر است و به دسترسی Administrator نیاز ندارد.
4. در پایان، گاه‌نما در System Tray ظاهر می‌شود؛ اگر آیکن دیده نشد، بخش Hidden icons را باز کنید.

**راهنمای کامل:** [docs/INSTALL-FA.md](docs/INSTALL-FA.md) — **حذف و رفع اشکال:** همان سند، بخش‌های پایانی.

---

## ساخت از سورس

**پیش‌نیازها:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) و ویندوز ۱۰/۱۱.

```powershell
git clone <repository-url>
cd GahNama

# بیلد
dotnet build GahNama.sln -c Release

# اجرا
.\src\GahNama.Modern\bin\Release\net8.0-windows\win-x64\GahNama.exe
```

### خودآزمایی‌های داخلی

```powershell
# آزمون داده‌ها، تقویم، شهرها و شبکه‌های رادیویی
.\src\GahNama.Modern\bin\Release\net8.0-windows\win-x64\GahNama.exe --smoke-test

# آزمون پخش زندهٔ شبکه (شناسهٔ شبکه)
.\src\GahNama.Modern\bin\Release\net8.0-windows\win-x64\GahNama.exe --radio-test 11
```

### تولید بسته‌های انتشار

```powershell
$proj = "src\GahNama.Modern"

# نسخهٔ سبک (نیازمند .NET Desktop Runtime 8)
dotnet publish $proj -c Release -r win-x64 --self-contained false -p:PublishDir=bin\Release\publish-v310-lite

# نسخهٔ کامل (مستقل، بدون پیش‌نیاز)
dotnet publish $proj -c Release -r win-x64 --self-contained true -p:PublishDir=bin\Release\publish-v310-full
```

سپس با [Inno Setup](https://jrsoftware.org/isinfo.php) اسکریپت‌های `installer\GahNama.iss` (سبک) و `installer\GahNama-Full.iss` (کامل) را کامپایل کنید. خروجی در `dist\` ساخته می‌شود.

راهنمای کامل توسعه: [DEVELOPMENT.md](DEVELOPMENT.md) — معماری کد: [ARCHITECTURE.md](ARCHITECTURE.md)

---

## ساختار مخزن

```
GahNama/
├── src/GahNama.Modern/        # کد اصلی برنامه (WPF / .NET 8)
│   ├── App.xaml(.cs)          # چرخهٔ عمر، Tray، رندر تصاویر، خودآزمایی
│   ├── TrayCalendarWindow.*   # ویجت تقویم و اوقات شرعی
│   ├── RadioWidgetWindow.*    # ویجت رادیو
│   ├── SettingsPopupWindow.*  # تنظیمات و مرکز اطلاعات
│   ├── CityPickerWindow.*     # انتخاب استان و شهر
│   ├── *Service.cs            # تقویم، اوقات شرعی، داده، حکمت، رادیو، دیاگنوستیک
│   └── Assets/                # فونت Vazirmatn و آیکن برنامه
├── assets/                    # داده‌های همراه برنامه (JSON) و هویت بصری
├── docs/                      # اسناد محصول، نصب، حریم خصوصی، شرایط، امنیت
├── installer/                 # اسکریپت‌های Inno Setup و زبان فارسی
├── media/                     # بنر، Social preview و تصاویر مستندات
├── release/v3.10.0/           # یادداشت انتشار و SHA256 نسخهٔ ۳.۱۰.۰
├── .github/                   # Workflowها، قالب Issue و Pull Request
├── GahNama.sln
├── CHANGELOG.md · CONTRIBUTING.md · SECURITY.md
└── LICENSE
```

---

## فناوری‌ها و منابع

| مورد | جزئیات |
|:--|:--|
| زبان و فریم‌ورک | C# 12، WPF، .NET 8 |
| پخش صدا | [NAudio](https://github.com/naudio/NAudio) 2.4.0 (MIT) |
| فونت | [Vazirmatn](https://github.com/rastikerdar/vazirmatn) (SIL OFL 1.1) |
| مختصات شهرها | [Iran City Coordinates](https://github.com/arnpacc/iran-city-coordinates) (MIT) |
| اوقات شرعی | محاسبهٔ نجومی آفلاین بر پایهٔ روش مؤسسهٔ ژئوفیزیک دانشگاه تهران (فجر ۱۷٫۷°، مغرب ۴٫۵°) |
| رادیو | شبکه‌های عمومی [سامانهٔ رسمی ایران‌صدا](https://radio.iranseda.ir/radiolist/?VALID=TRUE) |
| حکمت‌ها | [نهج‌البلاغه — حکمت‌ها و کلمات قصار](https://al-islam.org/nahjul-balagha-part-2-letters-and-sayings/selections-sayings-and-preaching-amir-al-muminin-ali) |

فهرست کامل مجوزهای شخص ثالث: [THIRD-PARTY-NOTICES.md](src/GahNama.Modern/THIRD-PARTY-NOTICES.md)

---

## مستندات

| سند | موضوع |
|:--|:--|
| [docs/PRODUCT-FA.md](docs/PRODUCT-FA.md) | معرفی رسمی محصول و هویت برند |
| [docs/INSTALL-FA.md](docs/INSTALL-FA.md) | راهنمای نصب، حذف و رفع اشکال |
| [docs/PRIVACY-FA.md](docs/PRIVACY-FA.md) | سیاست حریم خصوصی |
| [docs/TERMS-FA.md](docs/TERMS-FA.md) | شرایط استفاده و مجوز |
| [docs/SECURITY-FA.md](docs/SECURITY-FA.md) | سیاست امنیت و گزارش آسیب‌پذیری |
| [docs/CODE-SIGNING-POLICY.md](docs/CODE-SIGNING-POLICY.md) | سیاست امضای کد |
| [CHANGELOG.md](CHANGELOG.md) | تاریخچهٔ تغییرات |
| [CONTRIBUTING.md](CONTRIBUTING.md) | راهنمای مشارکت |
| [SECURITY.md](SECURITY.md) | گزارش آسیب‌پذیری (نسخهٔ انگلیسی/خلاصه) |

---

## امنیت و حریم خصوصی

- برنامه هیچ پورت ورودی باز نمی‌کند، سرویس سیستمی نصب نمی‌کند و Defender یا Firewall را تغییر نمی‌دهد.
- گزارش‌های فنی به‌صورت محلی در `%LOCALAPPDATA%\GahNama\Logs\gahnama.log` ذخیره می‌شوند و بدون اقدام کاربر ارسال نمی‌شوند.
- تنظیمات در `%LOCALAPPDATA%\GahNama\state.json` نگه‌داری می‌شود و با حذف آن پاک می‌شود.
- برای گزارش آسیب‌پذیری، پیش از انتشار عمومی با ما تماس بگیرید: **09359006837** — [SECURITY.md](SECURITY.md)

---

## مشارکت

از گزارش باگ، پیشنهاد ویژگی و Pull Request استقبال می‌شود. لطفاً پیش از ارسال تغییر بزرگ، یک Issue باز کنید تا دربارهٔ رویکرد هماهنگ شویم. قواعد در [CONTRIBUTING.md](CONTRIBUTING.md) آمده است. برای پرسش و گفت‌وگوی عمومی از [Discussions](../../discussions) استفاده کنید.

---

## مجوز و مالکیت

کد منبع تحت **مجوز MIT** منتشر می‌شود؛ متن کامل در [LICENSE](LICENSE).

نام، نشان و هویت تجاری «گاه‌نما» و «ققنوس» متعلق به صاحبان برند است و مجوز MIT شامل انتساب نسخه‌های تغییریافته به تیم رسمی نمی‌شود.

© ۲۰۲۶ محمد شیخی و تیم ققنوس

---

## تماس

| | |
|:--|:--|
| سازنده | محمد شیخی |
| برند و تیم توسعه | تیم ققنوس (Quqnoos Team) |
| وب‌سایت | [quqnoos.ir](https://quqnoos.ir) |
| پشتیبانی | 09359006837 |

<p align="center"><sub>گاه‌نما وابسته یا نمایندهٔ سازمان صداوسیمای جمهوری اسلامی ایران و سامانهٔ ایران‌صدا نیست. مالکیت محتوای صوتی متعلق به پخش‌کنندگان مربوط است.</sub></p>

</div>
