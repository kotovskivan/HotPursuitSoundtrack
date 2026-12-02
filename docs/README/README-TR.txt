HOT PURSUIT SOUNDTRACK  v1.0
Need for Speed Hot Pursuit (2010) ve Hot Pursuit Remastered'da kendi şarkıların — iki oyun için tek program.
Hayranların yaptığı ücretsiz araç: Kitivski + Claude. Electronic Arts, Criterion Games veya Stellar Entertainment ile BAĞLANTISI YOKTUR.
Site: https://kotovskivan.github.io/HotPursuitSoundtrack/
Çeviri yapay zekâ ile yapıldı (Claude).

=====================================================================
NE YAPAR
  - Oyunun parçalarını açıp kapatır: 27 yarış parçası ve 6 takip parçası.
  - Kendi şarkılarını (mp3, flac, wav, ogg, m4a) YENİ parça olarak ekler. Oyundaki parça bildirimi
    senin başlığını ve sanatçını gösterir.
  - Beş yer, her birinin kendi şarkıları: YARIŞ (düellolar ve online dahil), ZAMANA KARŞI, RAPID RESPONSE,
    SERBEST SÜRÜŞ, TAKİP (Hot Pursuit ve Interceptor etkinlikleri ve takipler).
  - "Takip: yumuşak başlangıç" — takipte şarkın 0–10 saniyede sessizlikten yükselir,
    birden tam sesle girmez.
  - YouTube / YT Music'ten şarkılar: bir şarkının, çalma listesinin veya albümün linki.
    Link bir klipse, program aynı şarkıyı YT Music'ten alır — klibin girişleri ve sahneleri olmadan.
  - Spotify ve Deezer: bir şarkının, albümün veya çalma listesinin linki (Spotify — link başına en fazla 100 şarkı; daha büyük liste —
    exportify.app'ten .csv dosyası olarak). Oradan yalnızca liste gelir — şarkıların kendisi YT Music'ten indirilir.
  - Her şarkının sesi: %0–300, "Otomatik" ve aşırı yük koruması.
  - Arama, filtre, birkaç şarkıyı "Seç" → "Seçilenlerle işlemler": nerede çalar, her yerde aç / kapat, ses, sil.
  - Profiller: farklı parça setleri, tek tıkla değişir.
  - 2010 ve Remastered: "Oyun ve profiller"deki seçici. Her oyun orijinal dosyaların kendi kopyasını tutar.
  - Pencere 14 dil konuşur ve oyunun menüsüne benzer. Animasyonlar kapatılabilir (⚙ Ayarlar).
  - Steam Deck / SteamOS: ayrı bir zip — HotPursuitSoundtrack-1.0-SteamOS.zip (kendi README'si var).

GEREKENLER
  - Windows 10 veya 11 (Microsoft Edge yerleşik — pencere onu kullanır).
  - Need for Speed Hot Pursuit Remastered (Steam veya EA app) ve / veya Need for Speed Hot Pursuit 2010 (Steam).
  - Başka bir şey yok: Frosty, mod yöneticisi, Python veya .NET gerekmez.

NASIL KULLANILIR
  1. Zip'in TAMAMINI normal bir klasöre çıkar (Masaüstü, Belgeler, D:\Mods…),
     Program Files'a değil.
  2. "Hot Pursuit Soundtrack.exe"yi başlat.
  3. Dili seç, koşulları kabul et. Program oyunu kendisi bulur
     (önce Remastered). Yanlışsa — "Oyun ve profiller" → Oyun: 2010 / Remastered,
     veya ⚙ Ayarlar (altta) → Oyun klasörü.
  4. + Şarkı ekle → bir dosya seç → nerede çalacağını işaretle → Kaydet.
     Veya ▶ YT MUSIC'ten / ♫ SPOTIFY'dan / ♫ DEEZER'dan → linki yapıştır.
     Tüm şarkılar programın yanındaki "Music" klasöründe durur, her şarkıya numaralı bir klasör:
     Music\1\, Music\2\… — penceredeki sıra budur. "+ Şarkı ekle" sonraki klasörü kendisi oluşturur.
     Elle: şarkı dosyası + kapak için bir resim (jpg, png) içeren yeni numaralı bir klasör.
     Klasörü sildin — şarkı programdan kaybolur.
     Kapak yalnızca program penceresi içindir — oyunda parça kapakları yok.
  5. Her yerde en az bir şarkı olmalı (oyunun orada çalacak bir şeyi olmalı).
  6. OYUNU KAPAT, sonra "Oyuna kur"a bas. Program şarkıları doğrudan oyun klasörüne yazar;
     ilk seferde orijinal dosyaların bir kopyasını saklar (data\backup klasörü).
  7. Oyunu başlat. Yarışta — senin şarkıların, parça bildirimi adlarını gösterir.
  Her değişiklikten sonra (işaretler, şarkılar, başka profil) — yine "Oyuna kur".
  2010 ve Remastered ayrı ayrı kurulur: oyunu değiştir ve bir kez daha "Oyuna kur"a bas.

ORİJİNALİ GERİ YÜKLE
  "Orijinali geri yükle" oyunun kendi müzik dosyalarını data\backup'tan bayt bayt geri koyar.
  Steam'deki "Oyun dosyalarının bütünlüğünü doğrula" da orijinalleri geri getirir (şarkıların oyundan çıkar —
  yine "Oyuna kur"a bas). Oyun güncellendikten sonra program bunu fark eder ve yeni dosyaları
  orijinal kabul eder.

ÇEVRİMDIŞI
  Program oyunun müzik dosyalarını değiştirir. Online (başka oyuncularla yarışlar, Autolog) — riski sana ait:
  emin olmak için online oynamadan önce "Orijinali geri yükle"ye bas.

PROGRAM FILES'TAKİ OYUN (EA app)
  Oyun Program Files'taysa Windows programın oraya yazmasına izin vermez — pencere
  "Oyun klasörüne erişim yok" der. Programı kapat ve yönetici olarak çalıştır
  (exe'ye sağ tık → "Yönetici olarak çalıştır").

"WINDOWS BİLGİSAYARINIZI KORUDU" / "BİLİNMEYEN YAYIMCI"
  Program ücretli bir sertifikayla imzalanmadığı için Windows SmartScreen uyarı verir.
  "Daha fazla bilgi" → "Yine de çalıştır" seçeneğine tıkla. Kaynak kodu "source" klasöründe.

KLASÖRDE NE VAR
  Hot Pursuit Soundtrack.exe   program
  app\web                      pencere (sayfalar, 14 dilde metinler)
  app\encoder                  Frosty Editor'ün Sound Editor eklentisinden EA ses kodlayıcısı — şarkıyı oyunun biçimine çevirir
  app\yt-dlp.exe               YouTube / YT Music'ten şarkı indirir (Unlicense)
  source\                      programın kaynak kodu (GPL v3)
  README\                      bu metin diğer dillerde
  data\                        ilk başlatmada oluşur: ayarların, oyunun orijinal dosyalarının kopyaları, oyun biçiminde şarkılar, log
  Music\                       şarkıların, her biri numaralı bir klasörde: dosya, kapak, song.json (sanatçı, başlık)
  THIRD-PARTY.txt              ne kullanıyoruz, yazarlar, lisanslar, linkler
  Oyunun veya EA'nın hiçbir dosyası dahil değildir.

BİR ŞEY ÇALIŞMAZSA
  - Log: data\log.txt ("Oyun ve profiller"de "Log").
  - "Oyunu kapat ve tekrar dene" — oyun açıktı ve dosyalarını kilitliyordu.
  - Müzik değişmedi — kurarken oyun kapalı mıydı? Doğru oyun seçili mi (2010 / Remastered)?
  - Sıfırdan başlamak: "Orijinali geri yükle", programı kapat ve "data" klasörünü sil (Music'teki şarkılar kalır).
  - "Hata bildir" (pencerenin altında) — ne yaptığını anlat ve logun sonunu yapıştır.

KALDIRMA
  Her oyunda (2010 ve Remastered) "Orijinali geri yükle"ye bas, sonra bu klasörü sil.
  Klasörü zaten sildin mi? Steam'deki "Oyun dosyalarının bütünlüğünü doğrula" orijinal müziği geri getirir.

---------------------------------------------------------------------
Need for Speed ve Hot Pursuit, Electronic Arts Inc.'in ticari markalarıdır.
Bu araç Electronic Arts, Criterion Games veya Stellar Entertainment tarafından yapılmamış, onaylanmamış ve desteklenmemektedir.
Yapımcılar ve lisanslar: THIRD-PARTY.txt ve ⚙ Ayarlar'daki "Yapımcılar".
