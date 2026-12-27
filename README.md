# Kapı Muhafızı 1347

Görsel Programlama (2026-2027 Güz) dersi kapsamında C# Windows Forms (.NET Framework 4.8) ve SQLite kullanılarak geliştirilen 2D piksel savunma oyunu.

## Oyun Özeti

1347 yılındaki zombi salgınında bir kale kapısının muhafızını yönetiyoruz. Ekranın üstünden gelen zombileri kılıç (yakın mesafe) ve ok (uzak mesafe) ile kapıya ulaşmadan durdurmaya çalışıyoruz.

- Oyun 3 seviyeden oluşur: **Köy Girişi**, **Orman Yolu** ve **Kale Kapısı**.
- Seviyeler ilerledikçe zombi sayısı ve hızı artar; 2. seviyeden itibaren **Hızlı Zombi** türü gelir.
- Zombi öldürdükçe puan kazanılır (+10 / +20). Kapıdan içeri geçen her zombi hem puan düşürür (-10 / -20, puan 0'ın altına inmez) hem de kapıya hasar verir.
- Seviye tamamlandığında `kalan kapı canı * 2` kadar bonus puan eklenir ve sonraki seviyede kapı canı 100'e tamamlanır.
- Kapının canı biterse oyun kaybedilir, 3. seviye tamamlanırsa oyun kazanılır.

## Ekran Görüntüleri

![Oyun Ekranı](docs/gameplay.png)

![Skor Tablosu ve Grafikler](docs/scoreboard.png)

## Kontroller

| Tuş | İşlev |
|---|---|
| `W A S D` / Yön tuşları | Muhafız hareketi (alt yarıda, kapının önünde) |
| Fare | Nişan yönü |
| Sol tık | Seçili silahla saldırı |
| `1` | Kılıç seçimi (2 hasar, 400 ms bekleme) |
| `2` | Ok seçimi (1 hasar, 600 ms bekleme) |
| `P` veya `Esc` | Duraklat / Devam et |

## Kurulum ve Çalıştırma

1. `KapiMuhafizi.sln` dosyasını **Visual Studio 2022** ile açın.
2. Çözüme sağ tıklayıp **Restore NuGet Packages** (NuGet Paketlerini Geri Yükle) seçeneğiyle `System.Data.SQLite.Core` paketini yükleyin.
3. `Debug` veya `Release` modunda `F5` ile çalıştırın.

İlk açılışta `kapimuhafizi.db` veritabanı ve `settings.json` ayar dosyası çalıştırma klasöründe otomatik oluşturulur.

## Proje Yapısı

- `Forms/` : `LoginForm`, `MainMenuForm`, `GameForm`, `ScoreboardForm`, `SettingsForm`
- `Game/` : Oyun döngüsü (`GameEngine`), varlık sınıfları (`Player`, `Zombie`, `Arrow`, `Gate`) ve seviye ayarları (`LevelConfig`)
- `Data/` : SQLite bağlantısı ve parametreli sorgular (`DatabaseHelper`, `UserRepository`, `ScoreRepository`)
- `Services/` : PBKDF2-HMAC-SHA256 şifre hashleme (`PasswordHasher`), `settings.json` yönetimi (`SettingsService`) ve CSV dışa aktarma (`CsvExporter`)
- `Assets/` : Piksel görselleri (`*.png`) ve çizim yardımcısı (`PixelSprites`)

## Görsel Kaynakları

`KapiMuhafizi/Assets/` içindeki tüm piksel görselleri proje kapsamında kod üzerinde piksel matrisleriyle oluşturulup PNG olarak dışa aktarılmıştır. Dışarıdan hazır veya telifli görsel kullanılmamıştır.
