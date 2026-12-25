using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using KapiMuhafizi.Game;

namespace KapiMuhafizi.Assets
{
    /// <summary>
    /// Oyun varlıklarının özgün piksel görsellerini yönetir.
    /// Assets klasöründe PNG dosyaları varsa oradan yükler; yoksa aynı piksel matrislerinden bellekte üretir.
    /// </summary>
    public static class PixelSprites
    {
        private static bool initialized;

        public static Bitmap GuardFrame0 { get; private set; }
        public static Bitmap GuardFrame1 { get; private set; }
        public static Bitmap NormalZombieFrame0 { get; private set; }
        public static Bitmap NormalZombieFrame1 { get; private set; }
        public static Bitmap FastZombieFrame0 { get; private set; }
        public static Bitmap FastZombieFrame1 { get; private set; }
        public static Bitmap SwordSprite { get; private set; }
        public static Bitmap BowSprite { get; private set; }
        public static Bitmap ArrowSprite { get; private set; }
        public static Bitmap GroundTile { get; private set; }
        public static Bitmap RoadTile { get; private set; }
        public static Bitmap WallTile { get; private set; }
        public static Bitmap GateIntact { get; private set; }
        public static Bitmap GateDamaged { get; private set; }
        public static Bitmap GateBroken { get; private set; }
        public static Bitmap ArenaBackdrop { get; private set; }

        public static string AssetsDirectory
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets"); }
        }

        /// <summary>Tüm piksel görsellerini bir kez yükler veya üretir.</summary>
        public static void EnsureInitialized()
        {
            if (initialized)
            {
                return;
            }

            GuardFrame0 = LoadOrCreate("guard_0.png", CreateGuardBitmap(0));
            GuardFrame1 = LoadOrCreate("guard_1.png", CreateGuardBitmap(1));
            NormalZombieFrame0 = LoadOrCreate("zombie_normal_0.png", CreateNormalZombieBitmap(0));
            NormalZombieFrame1 = LoadOrCreate("zombie_normal_1.png", CreateNormalZombieBitmap(1));
            FastZombieFrame0 = LoadOrCreate("zombie_fast_0.png", CreateFastZombieBitmap(0));
            FastZombieFrame1 = LoadOrCreate("zombie_fast_1.png", CreateFastZombieBitmap(1));
            SwordSprite = LoadOrCreate("sword.png", CreateSwordBitmap());
            BowSprite = LoadOrCreate("bow.png", CreateBowBitmap());
            ArrowSprite = LoadOrCreate("arrow.png", CreateArrowBitmap());
            GroundTile = LoadOrCreate("ground_tile.png", CreateGroundTileBitmap());
            RoadTile = LoadOrCreate("road_tile.png", CreateRoadTileBitmap());
            WallTile = LoadOrCreate("wall_tile.png", CreateWallTileBitmap());
            GateIntact = LoadOrCreate("gate_intact.png", CreateGateBitmap(0));
            GateDamaged = LoadOrCreate("gate_damaged.png", CreateGateBitmap(1));
            GateBroken = LoadOrCreate("gate_broken.png", CreateGateBitmap(2));

            ArenaBackdrop = BuildArenaBackdrop();
            initialized = true;
        }

        /// <summary>Üretilen özgün piksel görsellerini verilen klasöre PNG olarak kaydeder.</summary>
        public static void ExportPngAssets(string targetFolder)
        {
            Directory.CreateDirectory(targetFolder);

            SavePng(targetFolder, "guard_0.png", CreateGuardBitmap(0));
            SavePng(targetFolder, "guard_1.png", CreateGuardBitmap(1));
            SavePng(targetFolder, "zombie_normal_0.png", CreateNormalZombieBitmap(0));
            SavePng(targetFolder, "zombie_normal_1.png", CreateNormalZombieBitmap(1));
            SavePng(targetFolder, "zombie_fast_0.png", CreateFastZombieBitmap(0));
            SavePng(targetFolder, "zombie_fast_1.png", CreateFastZombieBitmap(1));
            SavePng(targetFolder, "sword.png", CreateSwordBitmap());
            SavePng(targetFolder, "bow.png", CreateBowBitmap());
            SavePng(targetFolder, "arrow.png", CreateArrowBitmap());
            SavePng(targetFolder, "ground_tile.png", CreateGroundTileBitmap());
            SavePng(targetFolder, "road_tile.png", CreateRoadTileBitmap());
            SavePng(targetFolder, "wall_tile.png", CreateWallTileBitmap());
            SavePng(targetFolder, "gate_intact.png", CreateGateBitmap(0));
            SavePng(targetFolder, "gate_damaged.png", CreateGateBitmap(1));
            SavePng(targetFolder, "gate_broken.png", CreateGateBitmap(2));
        }

        private static void SavePng(string folder, string fileName, Bitmap bmp)
        {
            using (bmp)
            {
                bmp.Save(Path.Combine(folder, fileName), ImageFormat.Png);
            }
        }

        private static Bitmap LoadOrCreate(string fileName, Bitmap generatedFallback)
        {
            try
            {
                string fullPath = Path.Combine(AssetsDirectory, fileName);
                if (File.Exists(fullPath))
                {
                    byte[] bytes = File.ReadAllBytes(fullPath);
                    using (var ms = new MemoryStream(bytes))
                    using (var loaded = new Bitmap(ms))
                    {
                        generatedFallback.Dispose();
                        return new Bitmap(loaded);
                    }
                }
            }
            catch
            {
                // Dosya okunamazsa kodla üretilen yedeği kullan
            }

            return generatedFallback;
        }

        /// <summary>Harf tabanlı piksel matrisini (string dizisi) Bitmap nesnesine dönüştürür.</summary>
        private static Bitmap BuildFromGrid(string[] rows, Dictionary<char, Color> palette)
        {
            int height = rows.Length;
            int width = rows[0].Length;
            var bmp = new Bitmap(width, height, PixelFormat.Format32bppArgb);

            for (int y = 0; y < height; y++)
            {
                string row = rows[y];
                for (int x = 0; x < width && x < row.Length; x++)
                {
                    char key = row[x];
                    Color color;
                    if (key != '.' && palette.TryGetValue(key, out color))
                    {
                        bmp.SetPixel(x, y, color);
                    }
                    else
                    {
                        bmp.SetPixel(x, y, Color.Transparent);
                    }
                }
            }

            return bmp;
        }

        // 16x16 Ortaçağ Kale Muhafızı (miğfer, mavi tunik, altın arma, iki kare yürüyüş)
        private static Bitmap CreateGuardBitmap(int frame)
        {
            var palette = new Dictionary<char, Color>
            {
                { 'O', Color.FromArgb(24, 26, 32) },     // Koyu dış kontur
                { 'S', Color.FromArgb(196, 204, 214) },  // Çelik miğfer açık
                { 'M', Color.FromArgb(132, 142, 156) },  // Çelik gölge / zırh
                { 'F', Color.FromArgb(232, 192, 154) },  // Yüz ten rengi
                { 'B', Color.FromArgb(46, 108, 188) },   // Mavi muhafız tuniği
                { 'D', Color.FromArgb(30, 74, 134) },    // Koyu mavi gölge
                { 'G', Color.FromArgb(240, 198, 78) },   // Altın arma / kemer tokası
                { 'L', Color.FromArgb(98, 62, 34) }      // Deri kemer ve çizmeler
            };

            string[] rows = frame == 0
                ? new[]
                {
                    ".....OOOOOO.....",
                    "....OSSSSSSO....",
                    "...OSSGGGGSSO...",
                    "...OSMMMMMMSO...",
                    "...OMFOOOOFMO...",
                    "....OFFFFFFO....",
                    "...OOMBBBBMOO...",
                    "..OMMBBGGDBMMO..",
                    "..OMOBBGGDBOMO..",
                    "..OO.BBBBDB.OO..",
                    ".....LLLLLL.....",
                    "....OBBBBBBO....",
                    "....OBBOOBBO....",
                    "....OLLO.OLLO...",
                    "....OLLO..OLLO..",
                    "....OOO....OOO.."
                }
                : new[]
                {
                    ".....OOOOOO.....",
                    "....OSSSSSSO....",
                    "...OSSGGGGSSO...",
                    "...OSMMMMMMSO...",
                    "...OMFOOOOFMO...",
                    "....OFFFFFFO....",
                    "...OOMBBBBMOO...",
                    "..OMMBBGGDBMMO..",
                    "..OMOBBGGDBOMO..",
                    "..OO.BBBBDB.OO..",
                    ".....LLLLLL.....",
                    "....OBBBBBBO....",
                    "....OBBOOBBO....",
                    "...OLLO..OLLO...",
                    "..OLLO...OLLO...",
                    "..OOO.....OOO..."
                };

            return BuildFromGrid(rows, palette);
        }

        // 14x14 Normal Zombi (yeşil salgın derisi, yırtık kahverengi giysi, uzanmış kollar)
        private static Bitmap CreateNormalZombieBitmap(int frame)
        {
            var palette = new Dictionary<char, Color>
            {
                { 'O', Color.FromArgb(22, 30, 20) },
                { 'Z', Color.FromArgb(106, 174, 78) },
                { 'D', Color.FromArgb(68, 122, 50) },
                { 'E', Color.FromArgb(238, 220, 72) },
                { 'T', Color.FromArgb(102, 84, 62) },
                { 'R', Color.FromArgb(72, 58, 42) }
            };

            string[] rows = frame == 0
                ? new[]
                {
                    "....OOOOOO....",
                    "...OZZZZZZO...",
                    "..OZZDDDDZZO..",
                    "..OZEZDDZEZO..",
                    "...OZZOOZZO...",
                    ".OO.OZZZZO.OO.",
                    ".OZZOTTTTOZZO.",
                    ".OODOOTRTOODO.",
                    "..OO.TTTT.OO..",
                    "....OTRRTO....",
                    "....OTOO.O....",
                    "...ODZO.ODZO..",
                    "...OOO..OOO...",
                    ".............."
                }
                : new[]
                {
                    "....OOOOOO....",
                    "...OZZZZZZO...",
                    "..OZZDDDDZZO..",
                    "..OZEZDDZEZO..",
                    "...OZZOOZZO...",
                    ".OO.OZZZZO.OO.",
                    ".OZZOTTTTOZZO.",
                    ".OODOOTRTOODO.",
                    "..OO.TTTT.OO..",
                    "....OTRRTO....",
                    "....O.OOTO....",
                    "..ODZO.ODZO...",
                    "...OOO..OOO...",
                    ".............."
                };

            return BuildFromGrid(rows, palette);
        }

        // 14x14 Hızlı Zombi (koyu kızıl/bordo koşucu zombi, parlak gözler, kambur silüet)
        private static Bitmap CreateFastZombieBitmap(int frame)
        {
            var palette = new Dictionary<char, Color>
            {
                { 'O', Color.FromArgb(28, 14, 16) },
                { 'R', Color.FromArgb(204, 64, 58) },
                { 'D', Color.FromArgb(138, 34, 34) },
                { 'E', Color.FromArgb(255, 240, 110) },
                { 'C', Color.FromArgb(62, 36, 42) },
                { 'B', Color.FromArgb(94, 46, 52) }
            };

            string[] rows = frame == 0
                ? new[]
                {
                    "...OOOOOOOO...",
                    "..ORRRRRRRRO..",
                    "..ORRDDDDRRO..",
                    "..ORERDDRERO..",
                    "...ORROORRO...",
                    "OO.OCCCCCCCO..",
                    "ORROCCBBBCCOO.",
                    ".OO.CCCCCC.ORO",
                    "....OCBBCO.OO.",
                    "...OCC..CCO...",
                    "..ORDO...ORDO.",
                    "..OOO....OOO..",
                    "..............",
                    ".............."
                }
                : new[]
                {
                    "...OOOOOOOO...",
                    "..ORRRRRRRRO..",
                    "..ORRDDDDRRO..",
                    "..ORERDDRERO..",
                    "...ORROORRO...",
                    "..OCCCCCCCO.OO",
                    ".OOCCBBBCCORRO",
                    "ORO.CCCCCC.OO.",
                    ".OO.OCBBCO....",
                    "...OCC..CCO...",
                    ".ORDO...ORDO..",
                    "..OOO....OOO..",
                    "..............",
                    ".............."
                };

            return BuildFromGrid(rows, palette);
        }

        // 16x16 Kılıç (sağa bakan çelik kılıç, altın balçak)
        private static Bitmap CreateSwordBitmap()
        {
            var palette = new Dictionary<char, Color>
            {
                { 'O', Color.FromArgb(28, 30, 36) },
                { 'W', Color.FromArgb(238, 244, 250) },
                { 'S', Color.FromArgb(174, 186, 202) },
                { 'G', Color.FromArgb(238, 194, 72) },
                { 'L', Color.FromArgb(112, 68, 36) }
            };

            string[] rows =
            {
                "................",
                "................",
                "................",
                "....OO..........",
                "....OGOOOOOOOO..",
                ".OOOOOWWWWWWWWO.",
                "OGLLGSSSSSSSSWWO",
                ".OOOOOWWWWWWWWO.",
                "....OGOOOOOOOO..",
                "....OO..........",
                "................",
                "................",
                "................",
                "................",
                "................",
                "................"
            };

            return BuildFromGrid(rows, palette);
        }

        // 16x16 Yay (sağa bakan ahşap yay ve kiriş)
        private static Bitmap CreateBowBitmap()
        {
            var palette = new Dictionary<char, Color>
            {
                { 'O', Color.FromArgb(32, 22, 14) },
                { 'W', Color.FromArgb(156, 102, 52) },
                { 'D', Color.FromArgb(110, 68, 34) },
                { 'S', Color.FromArgb(228, 224, 212) }
            };

            string[] rows =
            {
                "................",
                ".....OOO........",
                ".....OSWOO......",
                ".....OS.DWO.....",
                ".....OS..DWO....",
                ".....OS...WWO...",
                ".....OS....WO...",
                ".....OS....WO...",
                ".....OS....WO...",
                ".....OS...WWO...",
                ".....OS..DWO....",
                ".....OS.DWO.....",
                ".....OSWOO......",
                ".....OOO........",
                "................",
                "................"
            };

            return BuildFromGrid(rows, palette);
        }

        // 16x7 Ok (sağa bakan piksel ok: tüy, ahşap gövde, çelik temren)
        private static Bitmap CreateArrowBitmap()
        {
            var palette = new Dictionary<char, Color>
            {
                { 'O', Color.FromArgb(28, 24, 20) },
                { 'F', Color.FromArgb(236, 236, 236) },
                { 'W', Color.FromArgb(168, 118, 62) },
                { 'S', Color.FromArgb(212, 222, 234) }
            };

            string[] rows =
            {
                ".FF........OO...",
                "..FF......OSSO..",
                ".OOOOOOOOOWWSSO.",
                "FWWWWWWWWWWWWSSO",
                ".OOOOOOOOOWWSSO.",
                "..FF......OSSO..",
                ".FF........OO..."
            };

            return BuildFromGrid(rows, palette);
        }

        // 32x32 Piksel çim/yosun zemin karosu (16x16 desenin 2x piksel ölçeği)
        private static Bitmap CreateGroundTileBitmap()
        {
            var bmp = new Bitmap(32, 32, PixelFormat.Format32bppArgb);
            Color baseGrass = Color.FromArgb(56, 74, 46);
            Color darkGrass = Color.FromArgb(48, 64, 38);
            Color lightGrass = Color.FromArgb(70, 90, 56);
            Color pebble = Color.FromArgb(82, 86, 74);

            using (Graphics g = Graphics.FromImage(bmp))
            using (var baseBrush = new SolidBrush(baseGrass))
            using (var darkBrush = new SolidBrush(darkGrass))
            using (var lightBrush = new SolidBrush(lightGrass))
            using (var pebbleBrush = new SolidBrush(pebble))
            {
                g.FillRectangle(baseBrush, 0, 0, 32, 32);

                // 2x2 piksel çim tutamları
                g.FillRectangle(darkBrush, 4, 6, 4, 2);
                g.FillRectangle(lightBrush, 6, 4, 2, 2);
                g.FillRectangle(darkBrush, 20, 14, 4, 2);
                g.FillRectangle(lightBrush, 22, 12, 2, 2);
                g.FillRectangle(darkBrush, 10, 24, 6, 2);
                g.FillRectangle(lightBrush, 12, 22, 2, 2);
                g.FillRectangle(pebbleBrush, 26, 26, 2, 2);
                g.FillRectangle(lightBrush, 26, 4, 2, 2);
            }

            return bmp;
        }

        // 32x32 Toprak ve taş döşeli kale yolu karosu
        private static Bitmap CreateRoadTileBitmap()
        {
            var bmp = new Bitmap(32, 32, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            using (var dirtBrush = new SolidBrush(Color.FromArgb(96, 82, 62)))
            using (var darkDirt = new SolidBrush(Color.FromArgb(82, 68, 50)))
            using (var stoneLight = new SolidBrush(Color.FromArgb(116, 106, 90)))
            using (var stoneDark = new SolidBrush(Color.FromArgb(74, 64, 48)))
            {
                g.FillRectangle(dirtBrush, 0, 0, 32, 32);
                g.FillRectangle(stoneLight, 4, 4, 10, 6);
                g.FillRectangle(stoneDark, 4, 10, 10, 2);
                g.FillRectangle(stoneLight, 18, 12, 10, 6);
                g.FillRectangle(stoneDark, 18, 18, 10, 2);
                g.FillRectangle(darkDirt, 8, 22, 8, 6);
                g.FillRectangle(stoneLight, 20, 24, 6, 4);
            }

            return bmp;
        }

        // 32x52 Kale suru karosu (mazgallı taş duvar)
        private static Bitmap CreateWallTileBitmap()
        {
            var bmp = new Bitmap(32, 52, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            using (var mortarBrush = new SolidBrush(Color.FromArgb(52, 50, 48)))
            using (var stoneMain = new SolidBrush(Color.FromArgb(116, 114, 110)))
            using (var stoneLight = new SolidBrush(Color.FromArgb(142, 140, 134)))
            using (var stoneShade = new SolidBrush(Color.FromArgb(86, 84, 80)))
            using (var merlonBack = new SolidBrush(Color.FromArgb(44, 56, 36)))
            {
                g.FillRectangle(mortarBrush, 0, 0, 32, 52);

                // Üst mazgal boşluğu (crenellation)
                g.FillRectangle(merlonBack, 20, 0, 12, 8);
                g.FillRectangle(stoneMain, 2, 2, 16, 8);
                g.FillRectangle(stoneLight, 2, 2, 16, 2);

                // Taş blok sıraları
                int[] rowYs = { 12, 24, 36 };
                for (int r = 0; r < rowYs.Length; r++)
                {
                    int y = rowYs[r];
                    int offset = (r % 2 == 0) ? 0 : 8;
                    for (int bx = -16; bx < 32; bx += 16)
                    {
                        int x = bx + offset;
                        var rect = new Rectangle(x + 1, y, 14, 10);
                        g.FillRectangle(stoneMain, rect);
                        g.FillRectangle(stoneLight, rect.X, rect.Y, rect.Width, 2);
                        g.FillRectangle(stoneShade, rect.X, rect.Bottom - 2, rect.Width, 2);
                    }
                }

                g.FillRectangle(stoneShade, 0, 48, 32, 4);
            }

            return bmp;
        }

        // 140x52 Kale Kapısı (Gate.OpeningBounds = 140x52 ile birebir örtüşür; state: 0=sağlam, 1=hasarlı, 2=yıkık)
        private static Bitmap CreateGateBitmap(int damageState)
        {
            var bmp = new Bitmap(Gate.OpeningWidth, Gate.WallHeight, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            using (var archBrush = new SolidBrush(Color.FromArgb(82, 80, 76)))
            using (var archLight = new SolidBrush(Color.FromArgb(128, 124, 118)))
            using (var woodMain = new SolidBrush(Color.FromArgb(128, 82, 42)))
            using (var woodDark = new SolidBrush(Color.FromArgb(92, 56, 28)))
            using (var woodLight = new SolidBrush(Color.FromArgb(152, 102, 56)))
            using (var ironBrush = new SolidBrush(Color.FromArgb(66, 70, 76)))
            using (var rivetBrush = new SolidBrush(Color.FromArgb(182, 188, 196)))
            using (var breachBrush = new SolidBrush(Color.FromArgb(26, 20, 18)))
            using (var goldRingPen = new Pen(Color.FromArgb(214, 174, 72), 2f))
            {
                // Yan taş söveler (her iki yanda 10 piksel taş kemer direği)
                g.FillRectangle(archBrush, 0, 0, Gate.OpeningWidth, Gate.WallHeight);
                g.FillRectangle(archLight, 0, 0, 10, 4);
                g.FillRectangle(archLight, Gate.OpeningWidth - 10, 0, 10, 4);

                if (damageState == 2)
                {
                    // Yıkılmış kapı: ortası karanlık gedik ve kırık kalas uçları
                    g.FillRectangle(breachBrush, 10, 4, Gate.OpeningWidth - 20, Gate.WallHeight - 4);
                    g.FillRectangle(woodDark, 10, 6, 18, 44);
                    g.FillRectangle(woodDark, Gate.OpeningWidth - 28, 10, 18, 40);
                    g.FillRectangle(woodMain, 32, 36, 22, 10);
                    g.FillRectangle(woodMain, 84, 34, 24, 12);
                    return bmp;
                }

                // Çift kanatlı meşe kale kapısı
                int doorX = 10;
                int doorW = Gate.OpeningWidth - 20;
                g.FillRectangle(woodMain, doorX, 4, doorW, Gate.WallHeight - 4);

                // Dikey kalas çizgileri
                for (int px = doorX; px < doorX + doorW; px += 12)
                {
                    g.FillRectangle(woodLight, px + 1, 4, 2, Gate.WallHeight - 4);
                    g.FillRectangle(woodDark, px + 10, 4, 2, Gate.WallHeight - 4);
                }

                // Orta kapı birleşim çizgisi
                int midX = Gate.OpeningWidth / 2;
                g.FillRectangle(breachBrush, midX - 2, 4, 4, Gate.WallHeight - 4);

                // Yatay perçinli demir kuşaklar
                int[] bandYs = { 12, 36 };
                foreach (int by in bandYs)
                {
                    g.FillRectangle(ironBrush, doorX, by, doorW, 6);
                    for (int rx = doorX + 6; rx < doorX + doorW - 4; rx += 16)
                    {
                        g.FillRectangle(rivetBrush, rx, by + 2, 2, 2);
                    }
                }

                // Kapı tokmak halkaları
                g.DrawRectangle(goldRingPen, midX - 16, 22, 8, 8);
                g.DrawRectangle(goldRingPen, midX + 8, 22, 8, 8);

                if (damageState == 1)
                {
                    // Hasarlı kapı çatlakları
                    g.FillRectangle(breachBrush, midX - 24, 8, 4, 22);
                    g.FillRectangle(breachBrush, midX - 20, 26, 6, 16);
                    g.FillRectangle(breachBrush, midX + 18, 14, 4, 26);
                }
            }

            return bmp;
        }

        // Her karede tekrar döşememek için zemin + yol + surları 800x600 tek arka plan olarak hazırlar
        private static Bitmap BuildArenaBackdrop()
        {
            var backdrop = new Bitmap(LevelConfig.ArenaWidth, LevelConfig.ArenaHeight, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(backdrop))
            {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;

                // Zemin karoları
                for (int y = 0; y < Gate.WallY; y += GroundTile.Height)
                {
                    for (int x = 0; x < LevelConfig.ArenaWidth; x += GroundTile.Width)
                    {
                        g.DrawImage(GroundTile, x, y, GroundTile.Width, GroundTile.Height);
                    }
                }

                // Kapı açıklığına inen piksel taş/toprak yol
                int roadLeft = Gate.OpeningX + 6;
                int roadRight = Gate.OpeningX + Gate.OpeningWidth - 6;
                using (var borderBrush = new SolidBrush(Color.FromArgb(68, 60, 46)))
                {
                    g.FillRectangle(borderBrush, roadLeft - 4, 0, (roadRight - roadLeft) + 8, Gate.WallY);
                }
                for (int y = 0; y < Gate.WallY; y += RoadTile.Height)
                {
                    for (int x = roadLeft; x < roadRight; x += RoadTile.Width)
                    {
                        int drawW = Math.Min(RoadTile.Width, roadRight - x);
                        g.DrawImage(RoadTile, new Rectangle(x, y, drawW, RoadTile.Height),
                            new Rectangle(0, 0, drawW, RoadTile.Height), GraphicsUnit.Pixel);
                    }
                }

                // Alt yarı savunma sınırı taş işaretçileri (Y = 300)
                int patrolLineY = LevelConfig.ArenaHeight / 2;
                using (var markerDark = new SolidBrush(Color.FromArgb(70, 74, 66)))
                using (var markerLight = new SolidBrush(Color.FromArgb(118, 120, 110)))
                {
                    for (int x = 12; x < LevelConfig.ArenaWidth; x += 32)
                    {
                        g.FillRectangle(markerDark, x, patrolLineY - 2, 10, 4);
                        g.FillRectangle(markerLight, x + 2, patrolLineY - 2, 6, 2);
                    }
                }

                // Sol ve sağ kale surları (Gate.LeftWallBounds ve Gate.RightWallBounds ile tam örtüşür)
                DrawTiledWall(g, new Rectangle(0, Gate.WallY, Gate.OpeningX, Gate.WallHeight));
                int rightX = Gate.OpeningX + Gate.OpeningWidth;
                DrawTiledWall(g, new Rectangle(rightX, Gate.WallY, LevelConfig.ArenaWidth - rightX, Gate.WallHeight));

                // Kapının iki yanındaki burç kule çıkıntıları (açıklığın içine taşmaz)
                DrawTowerPillar(g, Gate.OpeningX - 24, Gate.WallY - 4);
                DrawTowerPillar(g, rightX, Gate.WallY - 4);
            }

            return backdrop;
        }

        private static void DrawTiledWall(Graphics g, Rectangle wallRect)
        {
            for (int x = wallRect.Left; x < wallRect.Right; x += WallTile.Width)
            {
                int drawW = Math.Min(WallTile.Width, wallRect.Right - x);
                g.DrawImage(WallTile,
                    new Rectangle(x, wallRect.Y, drawW, wallRect.Height),
                    new Rectangle(0, 0, drawW, WallTile.Height),
                    GraphicsUnit.Pixel);
            }
        }

        private static void DrawTowerPillar(Graphics g, int x, int y)
        {
            using (var darkBrush = new SolidBrush(Color.FromArgb(52, 50, 48)))
            using (var mainBrush = new SolidBrush(Color.FromArgb(126, 124, 118)))
            using (var lightBrush = new SolidBrush(Color.FromArgb(156, 154, 146)))
            {
                g.FillRectangle(darkBrush, x, y, 24, 56);
                g.FillRectangle(mainBrush, x + 2, y + 2, 20, 52);
                g.FillRectangle(lightBrush, x + 2, y + 2, 20, 4);
                g.FillRectangle(darkBrush, x + 8, y + 16, 8, 12);
            }
        }
    }
}
