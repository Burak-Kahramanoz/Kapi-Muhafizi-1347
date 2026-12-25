# Kapı Muhafızı 1347 (Piksel Ortaçağ Zombi Savunma Oyunu)

> Bu dosya, projeyi geliştirecek AI agent'ları için tek doğru kaynaktır (single source of truth).
> Her fazı sırayla uygula. Bir faz bitmeden sonrakine geçme. Her faz sonunda yalnızca doğruladığın maddeleri `[x]` olarak işaretle. Çalıştıramadığın testleri açık bırak.

---

## 0. Proje Özeti

**Ders:** Görsel Programlama (2026-2027 Güz) — Bireysel proje ödevi
**Oyun adı:** Kapı Muhafızı 1347
**Tür:** 2D, yukarıdan bakış, piksel tarzı, ortaçağ temalı zombi savunma oyunu

**Sisteme gönderilen oyun açıklaması:**
> 1347'de zombi salgınının yayıldığı bir dönemde geçen, piksel tarzında bir savunma oyunu. Oyuncu, bir kale kapısının muhafızını yönetir. Kılıç ve okuyla kapıya saldıran zombileri durdurmaya çalışır. Oyun üç seviyeden oluşur, seviyeler ilerledikçe zombiler hızlanır. Zombileri öldürdükçe puan kazanılır, kapıdan içeri geçen her zombi için puan kaybedilir.

**Oyun fikri:** Ekranın en altında bir kale kapısı vardır. Zombiler ekranın üstünden gelip kapıya doğru yürür. Oyuncu kapının muhafızını kontrol eder; **kılıç** (yakın dövüş) ve **ok** (uzak mesafe) ile zombileri kapıya ulaşmadan öldürmeye çalışır. Kapıya ulaşıp içeri geçen her zombi hem **puan kaybettirir** hem de **kapıya hasar verir**. Kapının canı biterse oyun kaybedilir.

**Amaç:** Sadece ödev gereksinimlerini karşılayan, küçük kapsamlı ama çalışan ve temiz bir oyun. Temel piksel çizimlerini teslim sürümüne dahil et. Animasyon ve ses için yalnızca zaman kalırsa çalış.

---

## 1. Teknik Kısıtlar (ZORUNLU)

| Konu | Karar |
|---|---|
| Platform | **Windows Forms App (.NET Framework 4.8)**, dil **C#** |
| IDE | Visual Studio 2022 (Windows). Proje `.sln` + `.csproj` olarak oluşturulmalı |
| Veritabanı | **SQLite** — NuGet: `System.Data.SQLite.Core` |
| Grafik (Chart) | `System.Windows.Forms.DataVisualization.Charting.Chart` (.NET Framework ile gelir) |
| Çizim | `Graphics` ile `Paint` olayında çizim, `Timer` ile oyun döngüsü |
| Harici oyun motoru | **YASAK** (Unity, MonoGame vb. kullanma). Sadece WinForms |
| Dış kütüphane | SQLite dışında NuGet paketi ekleme |

> Not: .NET Framework WinForms yalnızca Windows'ta derlenir/çalışır. Agent bir Windows ortamında çalışmıyorsa kodu yine de yaz, ama "derlendi" diye rapor verme; derleme doğrulamasını kullanıcı Visual Studio'da yapar.

---

## 2. Ödev Gereksinimleri → Karşılık Tablosu

| Ödev gereksinimi (puan) | Bu projedeki karşılığı |
|---|---|
| Kullanıcı kayıt ve giriş (20) | `LoginForm`: kayıt + giriş, şifre PBKDF2-HMAC-SHA256 + salt ile hash'li, SQLite `Users` tablosu |
| Seviye ve puan (20) | 3 level (Köy Girişi, Orman Yolu, Kale Kapısı), zombi öldürdükçe puan kazanma, içeri geçen zombi için puan kaybı |
| SQLite + Dosya yapısı (20) | `Users` ve `Scores` tabloları; `settings.json` okuma/yazma; skorları CSV'ye aktarma |
| Win Form yapısı (20) | 5 form, formlar arası veri aktarımı, `MenuStrip` |
| Sunum + Grafik (20) | `ScoreboardForm` içinde Chart (skor geçmişi + level başına öldürülen zombi) |

---

## 3. Klasör ve Dosya Yapısı

```
KapiMuhafizi/
├── KapiMuhafizi.sln
├── README.md
├── plan.md
├── .gitignore                  (Visual Studio için: bin/, obj/, .vs/, *.db hariç tut)
└── KapiMuhafizi/
    ├── Program.cs
    ├── Forms/
    │   ├── LoginForm.cs        (+ .Designer.cs)
    │   ├── MainMenuForm.cs
    │   ├── GameForm.cs
    │   ├── ScoreboardForm.cs
    │   └── SettingsForm.cs
    ├── Models/
    │   ├── User.cs
    │   ├── GameResult.cs
    │   └── AppSettings.cs
    ├── Data/
    │   ├── DatabaseHelper.cs   (bağlantı + tablo oluşturma)
    │   ├── UserRepository.cs
    │   └── ScoreRepository.cs
    ├── Game/
    │   ├── GameEngine.cs       (oyun durumu, update döngüsü)
    │   ├── Player.cs
    │   ├── Zombie.cs
    │   ├── Arrow.cs
    │   ├── Gate.cs
    │   ├── LevelConfig.cs
    │   └── WeaponType.cs       (enum: Sword, Bow)
    ├── Services/
    │   ├── PasswordHasher.cs
    │   ├── SettingsService.cs  (settings.json)
    │   └── CsvExporter.cs
    └── Assets/                 (piksel görselleri veya kodla çizim için desenler)
```

Her formu Visual Studio Designer ile düzenlenebilir tut. Form mantığı `.cs`, denetimler ve `InitializeComponent()` kodu `.Designer.cs`, form kaynakları `.resx` dosyasında yer alsın. Parametresiz kurucu yalnızca arayüzü hazırlasın. Veri alan kurucular `: this()` ile onu çağırsın. Veritabanını ve oyun döngüsünü tasarım sırasında başlatma.

Bu yapıdan gerekmedikçe sapma. Gereksiz katman/soyutlama ekleme (interface, DI, MVVM vb. yok).

---

## 4. Veritabanı Şeması (SQLite)

Dosya: uygulama klasöründe `kapimuhafizi.db`. İlk açılışta yoksa otomatik oluştur.

```sql
CREATE TABLE IF NOT EXISTS Users (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    Username     TEXT NOT NULL UNIQUE,
    PasswordHash TEXT NOT NULL,
    Salt         TEXT NOT NULL,
    CreatedAt    TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Scores (
    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId         INTEGER NOT NULL,
    Score          INTEGER NOT NULL,
    Level          INTEGER NOT NULL,      -- oyunun bittiği (ulaşılan) level: 1, 2 veya 3
    ZombiesKilled  INTEGER NOT NULL,
    Level1Kills    INTEGER NOT NULL DEFAULT 0 CHECK (Level1Kills >= 0),
    Level2Kills    INTEGER NOT NULL DEFAULT 0 CHECK (Level2Kills >= 0),
    Level3Kills    INTEGER NOT NULL DEFAULT 0 CHECK (Level3Kills >= 0),
    ZombiesPassed  INTEGER NOT NULL,      -- kapıdan içeri geçen zombi sayısı
    GateHpLeft     INTEGER NOT NULL,
    Won            INTEGER NOT NULL,      -- 0 / 1
    PlayedAt       TEXT NOT NULL,
    CHECK (ZombiesKilled = Level1Kills + Level2Kills + Level3Kills),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);
```

**Kayıt kuralları**

- Her tamamlanmış oyun için tek satır yaz. `Level` ulaşılan son seviyedir. Her öldürmede yalnızca etkin seviyenin sayacını artır. Ulaşılmayan seviyelerin sayacı sıfır kalır.
- `GameResult` üç sayacı da taşısın. `ZombiesKilled` değerini bu sayaçların toplamından hesapla. Seviye geçişinde puanı ve sayaçları koru.
- Her SQLite bağlantısında `PRAGMA foreign_keys = ON` çalıştır.
- Tüm sorgular **parametreli** olmalı (`@username` gibi). String birleştirme ile SQL yazma.
- Bağlantılar `using` bloğu ile açılıp kapanmalı.
- Şifreyi asla düz metin saklama.

---

## 5. Formlar ve Veri Akışı

Toplam **5 form**. Akış:

```
LoginForm ──(User)──► MainMenuForm ──(User, AppSettings)──► GameForm
                           │                                    │
                           │◄────────────(GameResult)───────────┘
                           ├──(User)──► ScoreboardForm
                           └──(AppSettings)──► SettingsForm
```

| Form | Görev | Aldığı veri | Döndürdüğü veri |
|---|---|---|---|
| `LoginForm` | Giriş yap / Kayıt ol (iki sekme veya iki buton) | — | Başarılı girişte `User` nesnesi (MainMenu'ye constructor ile geçilir) |
| `MainMenuForm` | Ana menü, `MenuStrip`, hoş geldin yazısı | `User` | — |
| `GameForm` | Oyunun oynandığı form | `User`, `AppSettings` | `GameResult` (public property) |
| `ScoreboardForm` | Skor tablosu (DataGridView) + Chart + CSV dışa aktar | `User` | — |
| `SettingsForm` | Başlangıç silahı, zorluk ve varsa ses aç/kapat | `AppSettings` | Güncellenmiş `AppSettings` (`DialogResult.OK` ile) |

**Formlar arası veri aktarımı (ödev şartı) şu şekilde sağlanacak:**
- `new MainMenuForm(user)` — constructor ile
- `new GameForm(user, settings)` ve oyun bitince `gameForm.Result` property'si ile `GameResult` okunur
- `SettingsForm.ShowDialog()` sonrası güncel ayarlar okunur

### Oyun olayları ve veri aktarımı

`GameEngine` içinde aşağıdaki olayları tanımla. `Action<T>` bir delegate türüdür.

```csharp
public event Action<int> ScoreChanged;
public event Action<int> LevelChanged;
public event Action<int> GateHealthChanged;
public event Action<GameResult> GameEnded;
```

- `GameForm` oyun başlamadan önce olaylara bir kez abone olsun. Örneğin `engine.ScoreChanged += UpdateScore;` satırıyla bağlanan metot puan etiketini günceller. Motor, puan değişince `ScoreChanged?.Invoke(score);` çağırır.
- `GameEnded` yalnızca bir kez tetiklenir. Form zamanlayıcıyı durdurur, sonucu `Result` özelliğine atar ve sonuç ekranı kapatılınca `DialogResult.OK` döndürür. Form kapanırken abonelikleri kaldır.
- **Skoru yalnızca `MainMenuForm` kaydeder.** `ShowDialog()` dönüşü `OK` ve `Result` doluysa aktif kullanıcının kimliğiyle `ScoreRepository.Save` çağrılır. Yarım kalan oyunda `Cancel` döndür ve kayıt oluşturma.

**MenuStrip (MainMenuForm içinde):**
- `Oyun` → Yeni Oyun, Çıkış
- `Skorlar` → Skor Tablosu, CSV'ye Aktar
- `Ayarlar` → Ayarlar
- `Hesap` → Çıkış Yap (LoginForm'a dön)
- `Yardım` → Nasıl Oynanır (MessageBox), Hakkında

---

## 6. Oyun Tasarımı

### 6.1 Ekran düzeni
- Oyun alanı sabit boyut: **800 x 600** piksel (form boyutu sabit, yeniden boyutlandırılamaz).
- Üstte zombilerin doğduğu bölge, altta **kale kapısı** (alt kenarda, tam genişlikte duvar + ortada kapı).
- Üstte HUD: Kullanıcı adı, Level, Puan, Kapı Canı (bar), Seçili Silah, Kalan Zombi.

### 6.2 Kontroller
| Tuş | İşlev |
|---|---|
| `W A S D` / Yön tuşları | Muhafız hareketi (sadece alt yarıda, kapının önünde hareket eder) |
| Fare | Nişan yönü |
| Sol tık | Saldır (seçili silahla) |
| `1` | Kılıç seç |
| `2` | Ok seç |
| `P` veya `Esc` | Duraklat / Devam |

### 6.3 Silahlar
| Silah | Davranış | Hasar | Bekleme (cooldown) |
|---|---|---|---|
| Kılıç | Oyuncunun önünde kısa menzilli alan (yarım daire ya da dikdörtgen); alandaki tüm zombilere vurur | 2 | 400 ms |
| Ok | Fare yönüne ok (projectile) fırlatır; ilk çarptığı zombiyi vurur, ekran dışına çıkınca silinir | 1 | 600 ms |

Ok sayısı sınırsız. (Basit tut, cephane sistemi yok.)

### 6.4 Zombi tipleri
| Tip | Can | Temel hız | Öldürme puanı | Kapıdan geçince | Görünüm |
|---|---|---|---|---|---|
| Normal Zombi | 3 | yavaş | +10 | −10 puan, kapıya 10 hasar | yeşil |
| Hızlı Zombi (Level 2 ve 3) | 2 | hızlı | +20 | −20 puan, kapıya 15 hasar | kırmızı/koyu |

- Zombiler üst kenardan rastgele X konumunda doğar, kapının giriş alanı içinden seçilen sabit bir hedefe doğru yürür. Her güncellemede hedefe kalan mesafeyi hesapla. Mesafe sıfırsa geçişi işle. Aksi halde yön vektörünü normalize et ve adımı `min(hız × dt, kalan mesafe)` ile sınırla. Böylece çapraz yürüyen zombiler de aynı hızda ilerler.
- Zombinin çarpışma kutusu kapı açıklığıyla kesişirse "içeri geçti" sayılır: puan kaybı + kapı hasarı uygulanır ve zombi yok olur.
- Oyuncuya doğrudan zombi saldırısı **yok** (kapsam küçük kalsın). Oyuncu sadece kapıyı korur.

### 6.5 Level sistemi (3 level)
Seviyeler ilerledikçe zombiler **hızlanır** (hız çarpanı artar).

| | Level 1 — "Köy Girişi" | Level 2 — "Orman Yolu" | Level 3 — "Kale Kapısı" |
|---|---|---|---|
| Toplam zombi | 15 | 25 | 35 |
| Zombi tipleri | Sadece Normal | Normal + Hızlı | Normal + Hızlı (daha çok hızlı) |
| Hız çarpanı | 1.0x | 1.3x | 1.6x |
| Doğma aralığı | 1800 ms | 1400 ms | 1000 ms |
| Kapı canı | 100 | 100'e sıfırlanır | 100'e sıfırlanır |
| Geçme koşulu | Tüm zombiler öldürülür/içeri geçer ve kapı hayatta | Aynı | Aynı → **oyun kazanılır** |

Başlangıç ayarı olarak normal zombi 45, hızlı zombi 70 piksel/sn hızla yürüsün. İkinci seviyede 5, üçüncüde 12 hızlı zombi olsun. Etkin hız = temel hız × seviye çarpanı × zorluk çarpanı. Kolay için 0,8 ve normal için 1,0 kullan.

Değerler `LevelConfig` sınıfında tutulsun (sihirli sayıları kod içine dağıtma). Sayılar başlangıç önerisidir, oynanabilirlik için ince ayar yapılabilir.

### 6.6 Puan sistemi
- Zombi öldürme: tipine göre **+10 / +20** puan
- Kapıdan içeri geçen zombi: tipine göre **−10 / −20** puan
- **Toplam puan 0'ın altına düşemez** (`Math.Max(0, score)`).
- Her başarıyla biten seviyede kapı canını sıfırlamadan önce bir kez `kalan kapı canı × 2` bonusu ekle. Son zombi kapıyı yıkarsa önce yenilgiyi işle ve bonus verme.
- Oyun sonunda toplam puan `GameResult` içinde döner ve veritabanına yazılır.

### 6.7 Oyun bitişi
- **Kaybetme:** Kapı canı ≤ 0 → "Kapı Düştü!" ekranı
- **Kazanma:** Level 3 de tamamlanınca → "Kale Kurtuldu!" ekranı
- Her iki durumda da kapı canını en az 0 olacak şekilde sınırla ve Bölüm 5’teki `GameEnded` akışını uygula.

### 6.8 Oyun döngüsü (teknik)
- `System.Windows.Forms.Timer`, `Interval = 16` (~60 FPS)
- Form/panel `DoubleBuffered = true` (titremeyi önler)
- Zamanı sabit adım yerine `Stopwatch` ile delta-time kullan, hareketler `hız * dt`
- Çizim sadece `Paint` olayında; `Tick` içinde `Update()` sonra `Invalidate()`
- Piksel görünüm için: `g.InterpolationMode = NearestNeighbor`, `g.PixelOffsetMode = Half`
- Çarpışma: `Rectangle.IntersectsWith`
- Sprite dosyası yoksa **kodla çizilen renkli dikdörtgen placeholder** kullan. Oyun sprite olmadan da tam çalışmalı. Bu geçici çizimler teslim sürümünde Faz 8’deki piksel çizimleriyle değiştirilir.

---

## 7. Dosyalama İşlemleri

1. **`settings.json`** (uygulama klasöründe): `SoundOn`, `StartWeapon`, `Difficulty`, `LastUsername`. Açılışta oku, yoksa varsayılanlarla oluştur. `System.Text.Json` .NET Framework'te yoktur; **`DataContractJsonSerializer`** kullan (ek paket gerekmez).
2. **CSV dışa aktarma:** `ScoreboardForm` ve menüdeki "CSV'ye Aktar" → `SaveFileDialog` ile kullanıcının skorlarını `.csv` olarak kaydet (`Tarih;Level;Puan;Öldürülen;İçeri Geçen;Kapı Canı;Sonuç`). Türkçe karakterler için UTF-8 (BOM'lu) yaz.
3. (İsteğe bağlı, kolay) `game_log.txt`: her oyun bitişinde tek satır log ekle.

---

## 8. Grafik (Chart) Gereksinimi

`ScoreboardForm` içinde **iki chart** (ya da tek chart + `ComboBox` ile tür seçimi):
1. **Çizgi grafik:** Giriş yapan kullanıcının son 10 oyunundaki puanı (X: oyun sırası/tarih, Y: puan)
2. **Sütun grafik:** Level bazında (1, 2, 3) toplam öldürülen zombi sayısı

Sütun grafiği için kullanıcının tüm oyunlarını aşağıdaki sorguyla topla. Son ulaşılan seviyeye göre gruplama, önceki seviyelerdeki öldürmeleri yanlış sütuna taşır.

```sql
SELECT COALESCE(SUM(Level1Kills), 0) AS L1,
       COALESCE(SUM(Level2Kills), 0) AS L2,
       COALESCE(SUM(Level3Kills), 0) AS L3
FROM Scores
WHERE UserId = @userId;
```

Çizgi grafik için `PlayedAt` değerlerini aynı biçimde (UTC ISO 8601) sakla. Kullanıcının kayıtlarını `ORDER BY PlayedAt DESC, Id DESC LIMIT 10` ile al ve grafikte eskiden yeniye sırala.

Veriler `ScoreRepository` üzerinden SQLite'tan çekilir. Veri yoksa grafik boş ve "Henüz oyun yok" etiketi gösterilir (çökmemeli).

---

## 9. Geliştirme Fazları (Sırayla Uygula)

### Faz 1 — İskelet ve Proje Kurulumu
- [x] `KapiMuhafizi` adıyla WinForms (.NET Framework 4.8) çözümü oluştur
- [x] Bölüm 3'teki klasör yapısını kur
- [x] `System.Data.SQLite.Core` NuGet paketini ekle
- [x] `.gitignore` ekle ve ilk commit'i at

**Kabul:** Proje boş formla derlenip açılıyor.

### Faz 2 — Veritabanı ve Kayıt/Giriş
- [x] `DatabaseHelper`: DB ve tabloları otomatik oluştur
- [x] `PasswordHasher`: kullanıcı başına rastgele salt üret, PBKDF2-HMAC-SHA256 ile parola özeti oluştur ve girişte doğrula. Yineleme sayısını özetle birlikte sakla
- [x] `UserRepository`: `Register`, `Login`, `UsernameExists` (parametreli sorgular)
- [x] `LoginForm`: kullanıcı adı/şifre alanları, Giriş + Kayıt butonları, doğrulama mesajları (boş alan, kısa şifre, kullanıcı adı alınmış, yanlış şifre)

**Kabul:** Yeni kullanıcı kaydolup giriş yapabiliyor; yanlış şifre reddediliyor; DB dosyasında şifre düz metin görünmüyor.

### Faz 3 — Ana Menü ve Form Akışı
- [x] `MainMenuForm` + `MenuStrip` (Bölüm 5'teki menü yapısı)
- [x] `User` nesnesi LoginForm → MainMenuForm'a constructor ile geçiyor
- [x] Boş `GameForm`, `ScoreboardForm`, `SettingsForm` iskeletleri oluştur ve menüden aç
- [x] "Çıkış Yap" LoginForm'a geri dönüyor

**Kabul:** 5 formun hepsi Designer’da açılıyor, çalışırken açılıp kapanıyor, kullanıcı adı ana menüde görünüyor.

### Faz 4 — Oyun Çekirdeği (Level 1)
- [ ] `GameEngine`, `Player`, `Zombie`, `Gate`, `LevelConfig`
- [ ] Timer döngüsü, DoubleBuffered, delta-time ve Bölüm 5’teki olay abonelikleri
- [ ] Oyuncu hareketi (WASD) ve fare ile nişan
- [ ] Zombi doğma ve kapıya yürüme
- [ ] Zombi kapıya ulaşınca: kapı hasarı + puan kaybı (0'ın altına inmez); HUD'da kapı can barı
- [ ] Kazanma / kaybetme tespiti (Level 1 için)

**Kabul:** Saldırı olmadan zombiler kapıya ulaşıyor ve kapı yıkılınca oyun duruyor. Kazanma testi silahlar eklendikten sonra yapılır.

### Faz 5 — Silahlar
- [ ] Kılıç saldırısı (alan hasarı, cooldown, kısa görsel efekt)
- [ ] Ok (projectile, fareye doğru, çarpışma, ekran dışı temizleme)
- [ ] `1` / `2` ile silah değişimi, HUD'da seçili silah

**Kabul:** İki silah da zombileri öldürüyor, bekleme süreleri çalışıyor ve ilk seviye kazanılabiliyor.

### Faz 6 — Level 2, Level 3, Puan ve Sonuç Kaydı
- [ ] Level geçişi: her level sonunda ara ekran ("Level 2: Orman Yolu" gibi), kapı canı 100'e sıfırlanır
- [ ] Hızlı zombi tipi (Level 2'den itibaren)
- [ ] Hız çarpanı level'a göre artıyor (1.0x → 1.3x → 1.6x)
- [ ] Puan sistemi: kazanma, kaybetme, level bonusu
- [ ] Duraklatma (`P`/`Esc`)
- [ ] Oyun bitince `GameResult` oluştur, `GameForm.Result` ile geri döndür
- [ ] `ScoreRepository.Save` ile skoru DB'ye yaz; MainMenu sonucu MessageBox/etiketle gösterir

**Kabul:** 3 level da oynanıyor, skor DB'ye yazılıyor, kullanıcıya ait kayıtlar doğru UserId ile duruyor.

### Faz 7 — Skor Tablosu, Chart, Dosyalama ve Ayarlar
- [ ] `ScoreboardForm`: `DataGridView` (kullanıcının skorları + genel en yüksek 10)
- [ ] Çizgi ve sütun Chart (Bölüm 8)
- [ ] CSV dışa aktarma (`SaveFileDialog`)
- [ ] `SettingsService` + `SettingsForm` + `settings.json`
- [ ] Ayarlar oyuna yansıyor (örn. başlangıç silahı, zorluk çarpanı)

**Kabul:** Grafikler gerçek verilerle çiziliyor, CSV Excel'de düzgün açılıyor, ayarlar uygulama yeniden açılınca korunuyor.

### Faz 8 — Zorunlu piksel çizimleri ve isteğe bağlı efektler
- [ ] Muhafız, iki zombi türü, kale kapısı, surlar, zemin, kılıç ve ok için piksel görsellerini tamamla.
- [ ] Özgün çizimler için küçük piksel desenlerini kodla çiz veya PNG kullan. Dışarıdan alınan görsellerin kaynak ve lisanslarını README’ye ekle.
- [ ] Görsellerin Release çıktısında bulunduğunu ve büyütüldüğünde net kaldığını kontrol et.

**Kabul:** Oyuncu, düşmanlar ve silahlar ayırt ediliyor. Kapı açıklığı gerçek çarpışma alanıyla örtüşüyor. Geçici kutular kaldırılmış.

**İsteğe bağlı:** İki veya üç karelik yürüyüş animasyonu, temaya uygun yazı tipi ve `SoundPlayer` ile ses efektleri. Ses eklenmezse ayarlarda ses seçeneğini gizle. Bu ekler için teslim testlerini geciktirme.

### Faz 9 — Test, Temizlik ve Teslim
- [ ] Aşağıdaki test listesini uygula
- [ ] Kullanılmayan kod/using'leri temizle, tutarlı isimlendirme
- [ ] `README.md`: oyun anlatımı, kontroller, kurulum (NuGet restore), ekran görüntüleri, sprite lisansları
- [ ] Temiz bir klasörde projeyi aç, NuGet paketlerini geri yükle ve Release sürümünde kayıt → oyun → grafik → CSV akışını dene.
- [ ] Son çalışan sürümü GitHub’a yükle ve depodaki dosyaları kontrol et.
- [ ] Aynı sürümün proje kodlarını **27.12.2026 tarihine kadar okul sistemine ayrıca yükle**. İlanda saat belirtilmediği için sistemdeki kapanış saatini kontrol et.
- [ ] GitHub’daki sürümü ve okul sistemindeki teslim kaydını ayrı ayrı doğrula. Yalnızca doğrulanan işlemleri tamamlandı olarak işaretle.

---

## 10. Test Kontrol Listesi

- [ ] Aynı kullanıcı adıyla ikinci kayıt reddediliyor
- [ ] Boş alanla kayıt/giriş denemesi çökmeden uyarı veriyor
- [ ] Veritabanı dosyası silinirse uygulama yeniden oluşturuyor
- [ ] Oyun sırasında form kapatılırsa Timer duruyor, uygulama çökmüyor
- [ ] Skor, doğru kullanıcıya kaydediliyor (iki farklı kullanıcıyla dene)
- [ ] Hiç oyun oynamamış kullanıcı için ScoreboardForm çökmüyor
- [ ] `settings.json` bozuk/eksikse varsayılanlara dönülüyor
- [ ] Level 1 → 2 → 3 geçişleri ve kazanma/kaybetme ekranları çalışıyor
- [ ] İçeri geçen zombi puanı düşürüyor, puan hiçbir zaman negatif olmuyor
- [ ] Seviyeler ilerledikçe zombiler gözle görülür şekilde hızlanıyor
- [ ] Sol ve sağ uçtan doğan zombiler kapı açıklığına ulaşıyor. Her geçişin cezası yalnızca bir kez uygulanıyor.
- [ ] İlk seviyede 14 normal zombi öldürülüp sonuncusu geçerse puan 140 → 130 → 310 oluyor. Kapı canı bonus öncesinde 90, ikinci seviyenin başında 100 oluyor.
- [ ] Aynı kullanıcı için (15, 10, 0) ve (14, 25, 6) öldürme sayıları grafikte (29, 35, 6) veriyor. Başka kullanıcının verileri bu toplama girmiyor.
- [ ] Oyun bitince tek kayıt oluşuyor. Oyun yarıda kapatılırsa kayıt oluşmuyor.
- [ ] Duraklatma sırasında düşmanlar ve oklar hareket etmiyor. Devam edildiğinde zaman sayacı sıfırlanıyor ve konumlar sıçramıyor.
- [ ] Debug ve Release modunda çalışıyor

---

## 11. Agent Çalışma Kuralları

1. **Kapsamı büyütme.** Çok oyunculu, envanter, boss, silah yükseltme, harita editörü vb. **ekleme.**
2. Bir seferde tek faz yap; her faz sonunda çalışır durumda bırak ve kısa özet ver.
3. Hata durumlarında uygulamanın çökmesine izin verme; `try/catch` ile kullanıcıya anlaşılır mesaj göster.
4. Kodun anlaşılır olması önemli: öğrenci sunumda açıklayacak. Kısa Türkçe yorumlar yaz, aşırı karmaşık kalıplardan kaçın.
5. Sınıf, değişken ve metot isimleri İngilizce; kullanıcıya gösterilen tüm metinler **Türkçe**.
6. Her faz sonunda ayrı Git commit at (`feat: faz 2 - kayıt/giriş` gibi).
7. Emin olmadığın bir tasarım kararında planı değiştirme; varsayımı yaz ve en basit seçeneği uygula.
8. Gizli bilgi / API anahtarı yok; DB dosyasını ve `bin/obj` klasörlerini repoya ekleme.

---

## 12. Sunum Hazırlığı (29.12.2026)

Ders saatinde sınıfta canlı gösterim yap. Ek sunum dosyası gerekmiyor. Kendi kodunu ve tasarım kararlarını açıklayabilmelisin. Büyük ölçüde benzer projeler değerlendirmeye alınmayacak.

Gösterimden önce birkaç oyun tamamlamış bir hesap hazırla. Yeni hesapta kayıt ve girişi gösterdikten sonra geçmiş verileri olan hesaba geç. Aşağıdaki 3–5 dakika önerilen prova süresidir.

1. Kayıt ol → giriş yap
2. Menü yapısını göster
3. Level 1'i kısaca oyna, iki silahı göster; içeri geçen zombinin puan düşürdüğünü göster
4. Seviye 2 ve 3’e geç ve zombilerin hızlandığını göster
5. Skor tablosu + grafikler + CSV dışa aktarma
6. Ayarlar → `settings.json` değişimi
7. Kodda: formlar arası veri aktarımı, SQLite sorguları, oyun döngüsü

---

## 13. Başlık Önerisi (Son tarih: 23.12.2026 23:59)

Öneri 18.12.2026 saat 22.13’te gönderilmiş. Paylaşılan ekran görüntüsünde durum **Onay bekliyor**. Güncel durumu okul sisteminden kontrol et.

**Başlık:**
> Kapı Muhafızı 1347: Piksel Tarzı Ortaçağ Zombi Savunma Oyunu

**Açıklama:**
> 1347'de zombi salgınının yayıldığı bir dönemde geçen, piksel tarzında bir savunma oyunu. Oyuncu, bir kale kapısının muhafızını yönetir. Kılıç ve okuyla kapıya saldıran zombileri durdurmaya çalışır. Oyun üç seviyeden oluşur, seviyeler ilerledikçe zombiler hızlanır. Zombileri öldürdükçe puan kazanılır, kapıdan içeri geçen her zombi için puan kaybedilir.
