# Kapı Muhafızı 1347

**Görsel Programlama (2026-2027 Güz) — Bireysel Proje Ödevi**  
Piksel tarzında, 2D yukarıdan bakışlı, ortaçağ temalı zombi savunma oyunu (**C# Windows Forms — .NET Framework 4.8 + SQLite**).

---

## Oyun Hakkında

1347 yılında tüm diyarı saran salgında ölüler yeniden ayağa kalkmıştır. Oyuncu, kalenin giriş kapısını koruyan muhafızı yönetir. Ekranın üst kenarından doğup kapıya doğru yürüyen zombileri **kılıç** (yakın dövüş, alan hasarı) ve **ok** (uzak mesafe mermisi) ile kapıya ulaşmadan durdurmaya çalışır.

- Oyun **3 seviyeden** oluşur; seviyeler ilerledikçe zombi sayısı artar, zombiler hızlanır ve **Hızlı Zombi** türü devreye girer.
- Zombileri öldürdükçe puan kazanılır (`+10` / `+20`).
- Kapı açıklığından içeri geçen her zombi puan kaybettirir (`-10` / `-20`, toplam puan `0`'ın altına düşmez) ve kapıya hasar verir.
- Başarıyla tamamlanan her seviyenin sonunda `kalan kapı canı × 2` bonusu eklenir ve sonraki seviyede kapı canı `100`'e yenilenir.
- Kapının canı `0` olursa oyun kaybedilir (**"Kapı Düştü!"**); 3. seviye tamamlanırsa oyun kazanılır (**"Kale Kurtuldu!"**).

---

## Ekran Görüntüleri

### Oyun Sahnesi (`GameForm`)
![Oyun Sahnesi](docs/gameplay.png)

### Skor Tablosu ve Grafikler (`ScoreboardForm`)
![Skor Tablosu ve Grafikler](docs/scoreboard.png)

---

## Kontroller

| Tuş / Giriş | İşlev |
|---|---|
| `W A S D` veya `Yön Tuşları` | Muhafızı hareket ettirir (yalnızca alt yarıda, surların önünde) |
| `Fare Hareketi` | Nişan yönünü belirler |
| `Sol Tık` (veya basılı tutma) | Seçili silahla saldırır |
| `1` | Kılıç seçer |
| `2` | Ok seçer |
| `P` veya `Esc` | Oyunu duraklatır / devam ettirir |

---

## Silahlar, Zombiler ve Seviyeler

### Silahlar
| Silah | Davranış | Hasar | Bekleme Süresi |
|---|---|---|---|
| **Kılıç (`1`)** | Muhafızın baktığı yöndeki kısa menzilli alanda bulunan tüm zombilere vurur | 2 | 400 ms |
| **Ok (`2`)** | Fare yönüne sınırsız ok fırlatır; ilk çarptığı zombiye hasar verir | 1 | 600 ms |

### Zombi Türleri
| Tür | Can | Temel Hız | Öldürme Puanı | Kapıdan Geçince |
|---|---|---|---|---|
| **Normal Zombi** (Yeşil) | 3 | 45 piksel/sn | +10 | −10 puan, kapıya 10 hasar |
| **Hızlı Zombi** (Kızıl — Level 2 ve 3) | 2 | 70 piksel/sn | +20 | −20 puan, kapıya 15 hasar |

### Seviyeler
| Seviye | Ad | Toplam Zombi | Hızlı Zombi | Hız Çarpanı | Doğma Aralığı |
|---|---|---|---|---|---|
| **Level 1** | Köy Girişi | 15 | 0 | 1.0x | 1800 ms |
| **Level 2** | Orman Yolu | 25 | 5 | 1.3x | 1400 ms |
| **Level 3** | Kale Kapısı | 35 | 12 | 1.6x | 1000 ms |

*(Ayarlardan seçilen **Kolay** zorluk tüm zombi hızlarına `0,8x`, **Normal** zorluk `1,0x` çarpanı uygular.)*

---

## Kurulum ve Çalıştırma

### Gereksinimler
- Windows işletim sistemi
- **Visual Studio 2022** (`.NET masaüstü geliştirme` iş yükü ve **.NET Framework 4.8** geliştirici paketi)

### Adımlar (Visual Studio 2022)
1. Depoyu klonlayın veya ZIP arşivini temiz bir klasöre çıkarın.
2. `KapiMuhafizi.sln` dosyasını Visual Studio 2022 ile açın.
3. Çözüm Gezgini'nde çözüme sağ tıklayıp **"NuGet Paketlerini Geri Yükle" (Restore NuGet Packages)** seçeneğine tıklayın (`System.Data.SQLite.Core` paketi otomatik indirilir).
4. Üst araç çubuğundan `Debug` veya `Release` yapılandırmasını seçip **Başlat (`F5`)** tuşuna basın.

### Komut Satırından Derleme (MSBuild)
```powershell
msbuild KapiMuhafizi.sln /restore /p:Configuration=Release
```
Derlenen çalıştırılabilir dosya `KapiMuhafizi\bin\Release\KapiMuhafizi.exe` konumunda oluşur. İlk çalıştırmada `kapimuhafizi.db` SQLite veritabanı ve `settings.json` ayar dosyası uygulama klasöründe otomatik oluşturulur.

---

## Mimari ve Teknik Özellikler

- **5 WinForms Formu ve Veri Akışı:**
  - `LoginForm`: PBKDF2-HMAC-SHA256 (`100.000` yineleme + kullanıcıya özel rastgele `128-bit` salt) ile güvenli kayıt ve giriş; giriş yapan `User` nesnesini `MainMenuForm`'a aktarır.
  - `MainMenuForm`: `MenuStrip` menüsü (`Oyun`, `Skorlar`, `Ayarlar`, `Hesap`, `Yardım`), oturum yönetimi ve tamamlanan oyunların `ScoreRepository.Save` ile kaydedilmesi.
  - `GameForm`: `DoubleBuffered` çizim alanı (`800×600`), `Timer` (~60 FPS) + `Stopwatch` delta-time döngüsü, `NearestNeighbor` piksel ölçekleme ve `GameEngine` olay (`Action<T>`) abonelikleri.
  - `ScoreboardForm`: Kullanıcı ve genel en yüksek 10 skor `DataGridView` tabloları, `System.Windows.Forms.DataVisualization.Charting.Chart` ile **son 10 oyun çizgi grafiği** ve **seviye bazlı öldürme sütun grafiği**, ayrıca `SaveFileDialog` ile UTF-8 BOM'lu `.csv` dışa aktarma.
  - `SettingsForm`: Başlangıç silahı ve zorluk ayarlarının düzenlenip `DataContractJsonSerializer` ile `settings.json` dosyasına kaydedilmesi.
- **SQLite Veritabanı (`kapimuhafizi.db`):** `Users` ve `Scores` tabloları, `PRAGMA foreign_keys = ON`, tümüyle parametreli SQL sorguları ve `using` bloklarıyla bağlantı yönetimi.

---

## Görsel (Sprite) Kaynak ve Lisans Bilgisi

`KapiMuhafizi/Assets/` klasöründe yer alan tüm piksel görselleri (`guard_0.png`, `guard_1.png`, `zombie_normal_0.png`, `zombie_normal_1.png`, `zombie_fast_0.png`, `zombie_fast_1.png`, `sword.png`, `bow.png`, `arrow.png`, `ground_tile.png`, `road_tile.png`, `wall_tile.png`, `gate_intact.png`, `gate_damaged.png`, `gate_broken.png`) **bu proje için tamamen özgün olarak sıfırdan tasarlanmış** ve `Assets/PixelSprites.cs` içerisindeki piksel matrislerinden üretilmiştir. Dışarıdan üçüncü taraf görsel veya telifli varlık kullanılmamıştır.
