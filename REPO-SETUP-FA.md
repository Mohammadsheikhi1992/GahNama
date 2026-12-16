# راهنمای انتشار در گیت‌هاب

این پوشه (`githubfinal`) نسخهٔ آمادهٔ انتشار مخزن است. هر چیزی که لازم است داخل آن قرار دارد و ساخت پروژه از همین پوشه آزمون شده است.

## ۱. محتوای پوشه

```
githubfinal/
├── README.md                  ← صفحهٔ اصلی (فارسی، RTL، بنر، نشان‌ها، تصاویر)
├── README.en.md               ← معرفی انگلیسی برای مخاطب بین‌المللی
├── ARCHITECTURE.md            ← نقشهٔ کد و چرخهٔ عمر برنامه
├── DEVELOPMENT.md             ← ساخت، publish، ساخت نصاب و انتشار نسخه
├── CONTRIBUTING.md            ← قواعد مشارکت
├── CODE_OF_CONDUCT.md         ← آیین‌نامهٔ رفتار
├── SECURITY.md                ← گزارش آسیب‌پذیری
├── SUPPORT.md                 ← پشتیبانی و پرسش‌های پرتکرار
├── CHANGELOG.md               ← تاریخچهٔ تغییرات
├── LICENSE                    ← مجوز MIT
├── GahNama.sln                ← Solution
├── src/GahNama.Modern/        ← سورس کامل برنامه (WPF / .NET 8)
├── assets/                    ← داده‌های JSON، فونت، لوگو
├── docs/                      ← اسناد محصول، نصب، حریم خصوصی، شرایط، امنیت
├── installer/                 ← اسکریپت‌های Inno Setup + زبان فارسی
├── media/
│   ├── banner.png             ← بنر README (۱۲۸۰×۴۰۰)
│   ├── banner-large.png       ← بنر بزرگ (۱۶۰۰×۵۰۰) برای وب/ارائه
│   ├── social-preview.png     ← تصویر Social Preview گیت‌هاب (۱۲۸۰×۶۴۰)
│   └── screenshots/           ← ۹ تصویر واقعی نسخهٔ ۳.۱۰.۰
├── release/v3.10.0/           ← یادداشت انتشار فارسی/انگلیسی + SHA256
└── .github/                   ← Workflow بیلد و انتشار، قالب Issue، Dependabot
```

تصاویر با سوئیچ‌های رندر خود برنامه از همین سورس ساخته شده‌اند: `--render-widget`، `--render-radio`، `--render-settings`، `--render-city-picker`، `--render-info`، `--render-tray-icon`.

پوشه‌های `bin`، `obj`، `dist`، `artifacts` و نسخهٔ قدیمی WinForms (`GahNama/`) عمداً حذف شده‌اند: اولی‌ها خروجی بیلد هستند و دومی فقط برای آیکون استفاده می‌شد که اکنون در `src/GahNama.Modern/Assets/GahNama.ico` قرار دارد.

## ۲. ساخت مخزن

پوشه را از مسیر پروژهٔ قبلی بیرون ببرید تا مخزن تازه و مستقل باشد، سپس:

```powershell
cd <مسیر>\githubfinal
git init
git branch -M main
git add .
git commit -m "release: GahNama 3.10.0"
git remote add origin https://github.com/<USERNAME>/<REPO>.git
git push -u origin main
```

میانگین حجم مخزن حدود ۲ مگابایت است (بدون بیلد و بدون نصاب). فایل‌های حجیم را در Release بگذارید، نه در Git.

## ۳. تنظیمات صفحهٔ مخزن (About)

روی صفحهٔ مخزن، دکمهٔ ⚙️ کنار About:

| فیلد | مقدار پیشنهادی |
|:--|:--|
| **Description** | `تقویم شمسی، اوقات شرعی و رادیوی رسمی ایران برای ویندوز ۱۰ و ۱۱` |
| **Website** | `https://quqnoos.ir` |
| **Topics** | `persian-calendar` `jalali` `shamsi` `wpf` `dotnet` `windows` `tray-app` `prayer-times` `iran` `radio` `csharp` `rtl` |

اگر توضیح انگلیسی می‌خواهید:

> Persian (Jalali) calendar widget for Windows 10/11 with offline prayer times and official Iranian radio.

### تصویر Social Preview

`Settings → General → Social preview → Edit` و فایل `media/social-preview.png` را بارگذاری کنید (۱۲۸۰×۶۴۰). همین تصویر در توییتر/تلگرام/لینکدین نمایش داده می‌شود.

## ۴. ساخت اولین Release

1. به `Releases → Draft a new release` بروید.
2. **Tag:** `v3.10.0` (ساخت تگ جدید روی `main`).
3. **Release title:** `گاه‌نما ۳.۱۰.۰`
4. **Describe this release:** محتوای `release/v3.10.0/RELEASE-NOTES-FA.md` را کپی کنید (یا از حالت «Attach binaries» و متن همان فایل).
5. فایل‌ها را از پوشهٔ `dist` پروژهٔ اصلی بارگذاری کنید:
   - `GahNama-Setup-Full-3.10.0.exe`
   - `GahNama-Setup-3.10.0.exe`
   - `GahNama-Portable-3.10.0.zip`
   - `SHA256SUMS-3.10.0.txt`
6. تیک `Set as the latest release` را بزنید و منتشر کنید.

پس از انتشار، لینک `../../releases/latest` در README به همین نسخه می‌رسد.

> اگر Workflow `Release` را فعال می‌کنید، با push تگ `v3.10.0` بستهٔ پرتابل و (در صورت موفقیت Inno Setup) نصاب‌ها خودکار ساخته و منتشر می‌شوند. بارگذاری دستی نصاب‌های ساخته‌شده روی ویندوز هم مشکلی ندارد.

## ۵. تنظیمات پیشنهادی مخزن

| بخش | مقدار |
|:--|:--|
| Issues | فعال |
| Discussions | اختیاری (برای پرسش کاربران) |
| Wiki | غیرفعال (مستندات در `docs/`) |
| Projects | غیرفعال |
| Actions | فعال (بیلد خودکار) |
| Dependabot alerts | فعال |
| Private vulnerability reporting | فعال (اگر در دسترس است) |

## ۶. چک‌لیست پیش از انتشار

- [ ] `dotnet build GahNama.sln -c Release` بدون خطا و Warning
- [ ] `GahNama.exe --smoke-test` با کد خروج ۰
- [ ] بررسی README در حالت پیش‌نمایش گیت‌هاب (تصاویر و جدول‌ها)
- [ ] Description، Website و Topics تنظیم شده
- [ ] Social preview بارگذاری شده
- [ ] Tag و Release با سه فایل و SHA256
- [ ] بررسی اینکه `bin/`، `obj/` و فایل نصاب در Git نیستند (`git status` تمیز)
- [ ] نام و ایمیل Commit عمومی و مناسب است

## ۷. نگه‌داری نسخه‌های بعدی

1. `<Version>` در `src/GahNama.Modern/GahNama.Modern.csproj` را افزایش دهید.
2. `installer/GahNama.iss` → `MyAppVersion` و `MyAppSourceDir` را به‌روزرسانی کنید (نسخهٔ کامل در `GahNama-Full.iss`).
3. `CHANGELOG.md` و `release/v<نسخه>/RELEASE-NOTES-FA.md` را بنویسید.
4. تصاویر README را با سوئیچ‌های `--render-*` دوباره بسازید اگر ظاهر تغییر کرده است.
5. تگ بزنید: `git tag -a v3.10.0 -m "GahNama 3.10.0"` و `git push origin v3.10.0`.
