Iyde.Attendance.Admin.WinForms.Variant3.v2

- Iyde.Attendance.Variant3 backend API üçün WinForms admin panel.
- DTO-lar TimeOnly deyil, DateTime və string-dir ki, JSON problemi olmasın.
- CheckIn / CheckOut / PlannedRange property-ləri var (backend göndərməsə belə app işləyəcək).

İstifadə:
1. Qovluğu Visual Studio ilə aç.
2. MainForm.cs-də `_client = new AnalyticsClient("https://localhost:59345");` sətrini öz API ünvanına uyğun dəyiş.
3. Build + Run.

Formda:
- Axtarış (işçi adi)
- Tarix aralığı
- Mağaza filteri
- Status filteri
- Grid: İşçi, Mağaza, Günlük qrafik, Giriş vaxtı, Çıxış vaxtı, Gecikmə, İcazə, Status, Tarix.