# Kabul testi — yerel uygulama

Testler gerçek uygulama ve PostgreSQL üzerinde yapılmalıdır. İşaretler henüz çalıştırılmamış testleri gösterir; sonuçları çalıştırdıktan sonra kaydedin. Mevcut veritabanını silmeyin; test amaçlı hayali hesap/hayvan bilgileri kullanın.

## Başlangıç
- [ ] `dotnet restore` ve `dotnet build` başarılı.
- [ ] `Add-Migration ClinicDomain` ve `Update-Database` başarılı. pgAdmin'de yeni tablolar ve seed hizmetleri var; eski Identity kullanıcıları korunmuş.
- [ ] Ana sayfa ve Hizmetler gerçek aktif kayıtları gösteriyor.
- [ ] Admin, Veteriner ve Üye oturumları; çıkış ve tekrar giriş çalışıyor.
- [ ] Üye Ol yeni hesap açıyor, rol yalnızca Üye; hatalı/tekrarlanan e-posta ve zayıf parola reddediliyor.

## Admin
- [ ] Klinik bilgisi değiştir; İletişim sayfasında görünür. Çalışma saatlerini ayarla.
- [ ] Yeni test hizmeti ekle (30 dk, 123,45 TL); listele, değiştir ve ilişkisi yoksa sil.
- [ ] Mevcut test veteriner hesabını hekim profiline bağla, uzmanlık/hizmet seç; uygun bir gün 09:00–18:00 aç. Yeni hesapla başka hekim ekle; düzenle; ilişkisiz test hekimini sil.
- [ ] Kullanıcı listesi rolleri gösteriyor. Rapor filtreleri çalışıyor.

## Üye ve Veteriner
- [ ] Üye A bir hayvan ekler, görüntüler, düzenler; ikinci ilişkisiz test hayvanını siler.
- [ ] Üye A aşı kaydı ekler, görüntüler, düzenler, siler; geçmiş ve sonraki doz tarihleri doğru.
- [ ] Randevu Al ekranında uygun saatleri getir; seçilen saat hekim ve saat alanına yazılır. Randevu Bekliyor olarak kaydedilir; hizmet ücreti ve süresi DB'den alınır.
- [ ] Aynı hekime 10:00–10:30 randevusu varsa 10:15–10:45 talebi reddedilir; 10:30 sonrası uygunsa kabul edilir. Çalışma saatleri dışı ve hizmeti sunmayan hekim de reddedilir.
- [ ] Üye B başka tarayıcı/özel pencere ile oturum açar. Üye A'nın `Uye/HayvanEkle?id=...`, `Uye/AsiKayitlari?id=...`, `Uye/RandevuAl?id=...` URL'leri 404 verir. POST'ta başka üyenin ID'si ile kayıt değiştirilemez. API'de A'nın hayvan/randevu ID'si B ile 404 verir.
- [ ] Üye A `/Admin` ve `/Veteriner` sayfalarını açamaz. Veteriner başka hekimin randevusunu onaylayamaz/notunu değiştiremez.
- [ ] Veteriner bekleyen kendi randevusunu onaylar veya reddeder. Üye durum değişikliğini görür. Bir gelecek randevuyu düzenle, yeniden Bekliyor olur. İptal et ve izin verilen kaydı sil.
- [ ] Gerçek randevu bitişi geçtikten sonra hekim tamamlar ve muayene notu kaydeder; üye kendi notunu görür. Tamamlanmamış randevuda not reddedilir. Hızlı deneme için kısa süreli test hizmeti oluşturup gerçek bitişini bekleyin; bilgisayar saatini/DB'yi değiştirmeyin.
- [ ] Admin randevu listele/ekle/düzenle/sil ve durum yönetimini test eder; raporda tamamlanan ücret doğru.
- [ ] Uygulamayı kapat/aç: gerçek kayıtlar kalıcı.

## REST API ve MCP
- [ ] Üye olarak `/api/klinik/hizmetler` ve `/api/klinik/uygun-saatler?hizmetId=1&tarih=YYYY-MM-DD` JSON çıktısı alınır; tarih gerçek, gelecek ve hekim açık olmalıdır.
- [ ] Oturum olmadan API 401; başka üyeye ait aşı/randevu 404.
- [ ] Üye panelinden kısa ömürlü MCP belirteci üret. Inspector'da Streamable HTTP, `https://localhost:7087/mcp`, Authorization başlığını kullan. Belirteç olmadan bağlantı reddedilir. Belirteci paylaşmayın.
- [ ] Inspector `tools/list`: üç araç görünür. `uygun_saatler`, `asi_takvimi`, `randevu_olustur` çağrıları gerçek DB verisi ile çalışır. Son araç bir Bekliyor randevu oluşturur ve UI'da görünür. İkinci çakışan çağrı reddedilir.
- [ ] API POST aynı kuralları kullanır; bearer ile 201 veya çakışmada 409, cookies-only POST yetkisiz.
- [ ] Gerçek ekran görüntülerini alın. Kişisel e-posta, parolalar, bağlantı dizesi ve tokenları gizleyin.

## Son teslim
- [ ] README öğrenci adı/numarası/ders grubu dolduruldu; gerçek ekran görüntüleri eklendi; ER diyagramı, API ve MCP örnekleri güncel.
- [ ] `git status --short`, `git diff --cached --name-only` ile dosyalar kontrol edildi; secret, .vs, bin, obj ve token yok.
- [ ] Son kod ve migration dahil GitHub'a yüklendi. Farklı 10 günde 10 gerçek commit koşulu kontrol edildi.
- [ ] SABİS'e yalnızca öğrenci numarası, ad soyad, GitHub adresi olmak üzere üç satırlık TXT. Son teslim saatinden sonra depoyu değiştirmeyin.
