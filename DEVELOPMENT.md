# راهنمای توسعه

## پیش‌نیازها

| ابزار | نسخه | کاربرد |
|:--|:--|:--|
| Visual Studio 2022 (یا `dotnet` CLI) | 17.x | ساخت و اشکال‌زدایی |
| .NET SDK | 8.0 | بیلد پروژه |
| Inno Setup | 6.3 یا جدیدتر | ساخت نصب‌کننده (اختیاری) |
| ویندوز | ۱۰/۱۱ x64 | اجرا و آزمون |

## ساخت پروژه

```powershell
dotnet build GahNama.sln -c Release
.\src\GahNama.Modern\bin\Release\net8.0-windows\win-x64\GahNama.exe
```

پروژه یک `RuntimeIdentifier` ثابت (`win-x64`) دارد، بنابراین خروجی در پوشهٔ `...\net8.0-windows\win-x64\` ساخته می‌شود.

## اجرا در حالت توسعه

| سوئیچ | کار |
|:--|:--|
| `--background` | اجرای بی‌پنجره (فقط آیکن Tray)؛ همان حالت اجرای خودکار با ویندوز |
| `--product-info <Product\|Install\|Privacy\|Terms\|Security>` | باز کردن مستقیم یکی از اسناد داخلی |
| `--smoke-test` | آزمون داده‌ها، تقویم، شهرها و شبکه‌های رادیویی (خروجی ۰ = موفق) |
| `--radio-test <id>[,<id>]` | آزمون پخش زندهٔ شبکه(ها)؛ کد خروج ۳ در صورت شکست |
| `--render-widget <file> [--theme light\|dark] [--date 1405/08/10]` | رندر ویجت تقویم به PNG |
| `--render-radio <file> [--theme ...] [--category سراسری\|استانی]` | رندر ویجت رادیو |
| `--render-settings <file> [--theme ...]` | رندر پنجرهٔ تنظیمات |
| `--render-city-picker <file> [--theme ...]` | رندر انتخاب شهر |
| `--render-info <file> [--topic ...] [--theme ...]` | رندر مرکز اطلاعات |
| `--render-tray-icon <file>` | رندر آیکن روز روی Tray |

این سوئیچ‌ها برای ساخت تصاویر مستندات و آزمون ظاهر بدون تعامل دستی طراحی شده‌اند. تصاویر پوشهٔ `media/screenshots` با همین روش تولید می‌شوند.

## تولید بسته‌های انتشار

```powershell
# سبک: نیازمند .NET Desktop Runtime 8
dotnet publish src\GahNama.Modern -c Release -r win-x64 --self-contained false `
  -p:PublishDir=bin\Release\publish-v310-lite

# کامل: مستقل
dotnet publish src\GahNama.Modern -c Release -r win-x64 --self-contained true `
  -p:PublishDir=bin\Release\publish-v310-full
```

### ساخت نصب‌کننده

1. Inno Setup را نصب کنید.
2. `installer\GahNama.iss` را برای نسخهٔ سبک و `installer\GahNama-Full.iss` را برای نسخهٔ کامل کامپایل کنید.
3. خروجی در `dist\` ساخته می‌شود:
   - `GahNama-Setup-<version>.exe`
   - `GahNama-Setup-Full-<version>.exe`

هر دو اسکریپت از `..\src\GahNama.Modern\bin\Release\publish-v<...>` به‌عنوان منبع استفاده می‌کنند. با تغییر نسخه، مقدار `MyAppVersion` و مسیر `MyAppSourceDir` را به‌روزرسانی کنید.

### نسخهٔ پرتابل

```powershell
Compress-Archive -Path .\src\GahNama.Modern\bin\Release\publish-v310-lite\* `
  -DestinationPath .\dist\GahNama-Portable-3.10.0.zip
```

## انتشار نسخه

1. `src/GahNama.Modern/GahNama.Modern.csproj` → `<Version>` را افزایش دهید.
2. `installer/GahNama.iss` و `installer/GahNama-Full.iss` → `MyAppVersion`، `MyAppSourceDir` و `MyAppOutputBaseFilename` را به‌روزرسانی کنید.
3. `CHANGELOG.md` را کامل کنید و `release/v<version>/RELEASE-NOTES-FA.md` را بنویسید.
4. بسته‌ها را بسازید، `--smoke-test` را اجرا و نصب را روی یک سیستم تمیز آزمون کنید.
5. `SHA256SUMS-<version>.txt` را تولید و در Release گیت‌هاب بارگذاری کنید.

```powershell
Get-FileHash .\dist\GahNama-Setup-Full-3.10.0.exe -Algorithm SHA256 |
  ForEach-Object { "$($_.Hash)  GahNama-Setup-Full-3.10.0.exe" }
```

## نکات کیفیت

- خروجی بیلد باید بدون Warning باشد.
- متن‌های فارسی راست‌به‌چپ و در هر دو تم روشن/تاریک بررسی شوند.
- منطق محاسبهٔ اوقات شرعی و تقویم مستقل از UI نگه داشته شود تا آزمون‌پذیر بماند.
- هیچ مسیر مطلق محلی، Token یا کلید در کد و اسکریپت‌ها قرار نگیرد.
