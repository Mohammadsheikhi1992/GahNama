# معماری کد

گاه‌نما یک برنامهٔ WPF روی .NET 8 است که دو حالت ظاهری دارد: یک آیکن در System Tray و چند پنجرهٔ کوچک بدون نوار عنوان استاندارد. همهٔ داده‌های تقویم، شهرها و شبکه‌های رادیویی همراه برنامه توزیع می‌شوند و از `AppContext.BaseDirectory` خوانده می‌شوند.

## نقشهٔ فایل‌ها

| فایل | مسئولیت |
|:--|:--|
| `App.xaml` / `App.xaml.cs` | نقطهٔ شروع، قالب‌ها و براش‌های تم، آیکن Tray، تک‌نمونه‌سازی، سوئیچ‌های خط فرمان، رندر PNG |
| `TrayCalendarWindow.xaml(.cs)` | ویجت اصلی: تقویم ماهانه، مناسبت‌ها، حکمت روز، اوقات شرعی، ساعت ایران |
| `RadioWidgetWindow.xaml(.cs)` | ویجت رادیو: انتخاب سراسری/استانی، استان، شبکه، موج، صدا و وضعیت پخش |
| `SettingsPopupWindow.xaml(.cs)` | تنظیمات (تم، اجرای خودکار) و ورود به مرکز اطلاعات |
| `ProductInfoWindow.xaml(.cs)` | نمایش اسناد `Docs/*.md` داخل برنامه با Markdown ساده |
| `CityPickerWindow.xaml(.cs)` | انتخاب استان و شهر برای اوقات شرعی |
| `MainWindow.xaml(.cs)` | نسخهٔ داشبورد قدیمی؛ از بیلد خارج است (`Remove` در csproj) و فقط برای مرجع نگه داشته شده |
| `CalendarService.cs` | تبدیل و ناوبری تاریخ شمسی، مناسبت‌ها و تعطیلات از `ImportantDates.json` / `Holidays.json` |
| `PrayerTimesService.cs` | محاسبهٔ نجومی اوقات شرعی با روش مؤسسهٔ ژئوفیزیک دانشگاه تهران و مختصات `IranCities.json` |
| `RadioServices.cs` | `RadioStationService` (دسته‌بندی شبکه‌ها از `IranRadioStations.json`) و `RadioPlayer` (بافر زنده، اتصال مجدد، پایش خروجی) |
| `DataService.cs` | خواندن/نوشتن اتمیک `state.json`، مهاجرت وضعیت نسخه‌های قدیمی |
| `HadithService.cs` | انتخاب حکمت روزانه از ۳۱ حکمت `ImamAliWisdom.json` |
| `DiagnosticsService.cs` | نوشتن گزارش خطا در `%LOCALAPPDATA%\GahNama\Logs\gahnama.log` |
| `ThemeService.cs` | اعمال تم روشن/تاریک با منابع WPF |
| `Models.cs` | `UserState`، `UserTaskItem`، `CalendarEventInfo` |

## چرخهٔ عمر

```
WinMain
  └─ App.OnStartup
       ├─ ThemeService.Apply(state.Theme)
       ├─ حالت ابزاری؟ (render/smoke/radio-test) → اجرا و خروج
       ├─ AcquireSingleInstance()  ← Mutex + EventWaitHandle
       ├─ CreateTrayIcon()         ← NotifyIcon + منوی راست‌کلیک + Timer روز
       └─ پنجره‌ها با نیاز (Lazy): TrayCalendar، RadioWidget، Settings، CityPicker
```

- اجرای دوم برنامه با `Local\GahNama.Application.Singleton.v1` تشخیص داده می‌شود و با Set کردن `ShowWidget` فقط ویجت نمونهٔ اول را باز می‌کند.
- پنجره‌ها مخفی می‌شوند و از بین نمی‌روند؛ بنابراین پخش رادیو با بستن ویجت قطع نمی‌شود.

## داده و وضعیت

| مسیر | محتوا |
|:--|:--|
| `assets/*.json` (کنار برنامه) | مناسبت‌ها، تعطیلات، شهرها، شبکه‌های رادیویی، حکمت‌ها |
| `%LOCALAPPDATA%\GahNama\state.json` | تم، شهر، شبکهٔ رادیو، صدا، یادداشت و کارها |
| `%LOCALAPPDATA%\GahNama\Logs\gahnama.log` | گزارش خطا برای عیب‌یابی |

نوشتن وضعیت اتمیک است (`state.json.tmp` سپس `File.Move` با بازنویسی) تا قطع ناگهانی فایل را خراب نکند.

## رادیو

`RadioPlayer` پخش را به قطعه‌های کوتاه تقسیم می‌کند: قطعهٔ بعدی پیش از پایان قطعهٔ جاری دانلود می‌شود، قطعه‌های معیوب رد می‌شوند و در صورت سکوت طولانی، اتصال دوباره برقرار می‌شود. نشانی شبکه‌ها از `IranRadioStations.json` خوانده می‌شود و هیچ محتوایی در برنامه میزبانی نمی‌شود.

## تصاویر مستندات

سوئیچ‌های `--render-*` همان پنجره‌های واقعی را می‌سازند، با `RenderTargetBitmap` به PNG تبدیل می‌کنند و سپس می‌بندند. به همین دلیل تصاویر README با نسخهٔ کد هم‌گام هستند و به ابزار بیرونی نیاز ندارند.

## قواعد توسعه

- منطق تقویم/اوقات شرعی نباید به UI وابسته شود.
- هر دادهٔ فارسی جدید در JSON، نه در کد.
- هر خطای قابل پیش‌بینی در `DiagnosticsService` ثبت شود، نه در `MessageBox`.
- استثناهای سراسری (`DispatcherUnhandledException` و `AppDomain.UnhandledException`) در `App.xaml.cs` مدیریت می‌شوند.
