# مشارکت در گاه‌نما

از مشارکت‌های فنی، اصلاح داده‌ها، ترجمه و گزارش مشکلات استقبال می‌شود.

## پیش از شروع

- برای تغییرهای بزرگ یا تغییر در رفتار کاربر، ابتدا یک Issue باز کنید و رویکرد را هماهنگ کنید.
- برای گزارش باگ از قالب Issue استفاده کنید و نسخهٔ برنامه، نسخهٔ ویندوز و مراحل بازتولید را بنویسید.
- مشکلات امنیتی را عمومی منتشر نکنید؛ مسیر گزارش در [SECURITY.md](SECURITY.md) آمده است.
- برای پرسش‌های عمومی و هماهنگی ایده‌ها از [Discussions](../../discussions) استفاده کنید.

## جریان کار

1. مخزن را Fork و یک Branch با نام معنادار بسازید (`fix/radio-reconnect`، `feat/city-search`).
2. تغییر را در کوچک‌ترین دامنهٔ ممکن انجام دهید و از تغییرهای بی‌ربط پرهیز کنید.
3. بیلد بدون Warning و اجرای خودآزمایی‌ها را بررسی کنید.
4. Pull Request را با توضیح مسئله، راه‌حل و روش آزمون ارسال کنید.

## اصول کد و رابط کاربری

- رابط فارسی باید راست‌به‌چپ، خوانا و سازگار با تم روشن و تاریک باقی بماند.
- کد جدید باید بدون Warning ساخته شود و خودآزمایی‌های `--smoke-test` و `--radio-test` را خراب نکند.
- دادهٔ فارسی (مناسبت‌ها، شهرها، شبکه‌ها) باید در فایل‌های JSON موجود به‌روزرسانی شود، نه به‌صورت سخت‌کدشده در منطق برنامه.
- اطلاعات شخصی، کلید امضا، Token یا فایل محرمانه Commit نشود.
- وابستگی جدید باید مجوز متن‌باز سازگار داشته باشد و در [THIRD-PARTY-NOTICES](src/GahNama.Modern/THIRD-PARTY-NOTICES.md) ثبت شود.

## ساخت و آزمون محلی

```powershell
dotnet build GahNama.sln -c Release

.\src\GahNama.Modern\bin\Release\net8.0-windows\win-x64\GahNama.exe --smoke-test
.\src\GahNama.Modern\bin\Release\net8.0-windows\win-x64\GahNama.exe --radio-test 11
```

برای بازبینی ظاهر بدون اجرای دستی برنامه، از سوئیچ‌های رندر استفاده کنید:

```powershell
$exe = ".\src\GahNama.Modern\bin\Release\net8.0-windows\win-x64\GahNama.exe"
& $exe --render-widget  .\artifacts\widget-light.png --theme light --date 1405/08/10
& $exe --render-widget  .\artifacts\widget-dark.png  --theme dark
& $exe --render-radio   .\artifacts\radio-dark.png   --theme dark
& $exe --render-settings .\artifacts\settings-light.png --theme light
```

## پیام Commit

از پیام‌های کوتاه و توصیفی استفاده کنید:

```
feat: انتخاب استان و شبکه در ویجت رادیو
fix: جلوگیری از قطع پخش در تغییر شبکه
docs: به‌روزرسانی راهنمای نصب
```

## مالکیت

با ارسال مشارکت، مشارکت‌کننده تأیید می‌کند حق ارائهٔ تغییرات تحت مجوز MIT پروژه را دارد. نام و برند «گاه‌نما» و «تیم ققنوس» نباید برای معرفی نسخهٔ غیررسمی به‌عنوان نسخهٔ رسمی استفاده شود.
