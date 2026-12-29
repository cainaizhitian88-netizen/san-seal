using System;
using System.Collections.Generic;
using UnityEngine;

// 絵柄をシートから切り出し、パールなどの手帳の飾りを描く。
internal sealed class NotebookArt : IDisposable
{
    private readonly List<UnityEngine.Object> generated = new List<UnityEngine.Object>();
    private readonly Dictionary<StickerKind, Sprite> stickers = new Dictionary<StickerKind, Sprite>();
    private readonly Material[] stickerFinishes = new Material[StickerCatalog.Rarities.Length];

    public Sprite Round { get; }
    public Sprite TabGloss { get; }
    public Sprite Dots { get; }
    public Sprite Pearl { get; }
    public Sprite Sparkle { get; }
    public Sprite CelebrationHeart { get; }
    public Sprite Pencil { get; }
    public Sprite OutlineHeart { get; }
    public Texture2D Wallpaper { get; }
    public Sprite Hamster { get; }
    public Sprite Sticker(StickerKind kind) => stickers[kind];
    public Material StickerFinish(StickerRarity rarity) => stickerFinishes[(int)rarity];

    public NotebookArt()
    {
        Shader surfaceShader = Resources.Load<Shader>("NotebookStickers/StickerFinish");
        if (surfaceShader != null && surfaceShader.isSupported)
        {
            foreach (StickerRarity rarity in StickerCatalog.Rarities)
            {
                if (rarity == StickerRarity.Normal)
                    continue;

                var finish = new Material(surfaceShader) { name = StickerCatalog.Name(rarity) + "の質感" };
                finish.SetFloat("_Finish", (int)rarity);
                stickerFinishes[(int)rarity] = finish;
                generated.Add(finish);
            }
        }

        const int panelSize = 72;
        var panel = new Color[panelSize * panelSize];
        var gloss = new Color[panel.Length];
        for (int y = 0; y < panelSize; y++)
        for (int x = 0; x < panelSize; x++)
        {
            float dx = Mathf.Max(0, Mathf.Abs(x + 0.5f - 36) - 17);
            float dy = Mathf.Max(0, Mathf.Abs(y + 0.5f - 36) - 17);
            float edge = Mathf.Clamp01(19.5f - Mathf.Sqrt(dx * dx + dy * dy));
            panel[y * panelSize + x] = new Color(1f, 1f, 1f, edge);
            float reflection = Mathf.SmoothStep(0f, 0.79f, Mathf.InverseLerp(0.33f, 0.99f, y / (panelSize - 1f)));
            gloss[y * panelSize + x] = new Color(1f, 0.98f, 1f, reflection * edge);
        }
        Round = MakeSprite("Rounded panel", panel, panelSize, new Vector4(22, 22, 22, 22));
        TabGloss = MakeSprite("タブの光沢", gloss, panelSize, new Vector4(22, 22, 22, 22));

        var dots = new Color[24 * 24];
        for (int y = 0; y < 24; y++)
        for (int x = 0; x < 24; x++)
            dots[y * 24 + x] = new Color(1, 1, 1, Mathf.Clamp01(1.7f - Vector2.Distance(new Vector2(x, y), new Vector2(12, 12))));
        Dots = MakeSprite("Dot paper", dots, 24, Vector4.zero, TextureWrapMode.Repeat);
        Wallpaper = Resources.Load<Texture2D>("NotebookStickers/KirakiraWallpaper");

        Pearl = Draw("パール", p =>
        {
            p.Ellipse(50, 54, 45, 42, 0xcfa4b6);
            p.Ellipse(49, 48, 43, 41, 0xf3ccdc);
            p.Ellipse(47, 44, 38, 35, 0xffebe9);
            p.Ellipse(44, 40, 27, 24, 0xfff7ed);
            p.Ellipse(34, 29, 13, 8, 0xfffdfa);
            p.Ellipse(64, 67, 10, 6, 0xf8deea);
        });
        Sparkle = Draw("きらめき", p =>
        {
            p.Polygon(0xffeaf2, 50, 2, 63, 35, 98, 50, 63, 65, 50, 98, 37, 65, 2, 50, 37, 35);
            p.Polygon(0xfffffa, 50, 13, 59, 41, 88, 50, 59, 59, 50, 87, 41, 59, 12, 50, 41, 41);
        });
        CelebrationHeart = Draw("正解のハート", p =>
        {
            p.Heart(2.72f, 0xfffbf9, 48);
            p.Heart(2.43f, 0xd95d90, 48);
            p.Heart(2.22f, 0xf591b8, 47);
            p.Heart(1.81f, 0xffadc9, 45);
            p.Ellipse(28, 29, 9, 4.5f, 0xffe6f1);
            p.Ellipse(20, 37, 3, 3, 0xfff9fc);
        });
        OutlineHeart = Draw("ふちどりのハート", p =>
        {
            p.Heart(2.7f, 0xfffcfc, 48);
            p.Heart(2.48f, 0xef438e, 48);
            p.Heart(1.88f, 0xffeffa, 46);
        });
        Pencil = Draw("えんぴつ", p =>
        {
            p.Polygon(0xd19db9, 6, 94, 17, 63, 70, 10, 82, 7, 95, 19, 94, 30, 41, 84, 10, 96);
            p.Polygon(0xfffff8, 8, 91, 19, 61, 71, 9, 81, 6, 94, 18, 92, 28, 39, 81);
            p.Polygon(0xf9c7a2, 13, 87, 24, 61, 41, 76);
            p.Polygon(0x674053, 13, 87, 18, 75, 26, 82);
            p.Polygon(0xec779f, 23, 60, 66, 17, 83, 34, 41, 76);
            p.Polygon(0xffb9d3, 27, 60, 67, 20, 76, 29, 37, 68);
            p.Polygon(0xffe3ef, 31, 58, 66, 23, 69, 26, 34, 61);
            p.Polygon(0xf38fb8, 65, 18, 74, 10, 81, 11, 90, 20, 89, 25, 81, 34);
            p.Ellipse(77, 17, 5.8f, 3.2f, 0xffc9dc);
            p.Polygon(0xb999ca, 60, 24, 66, 18, 84, 33, 78, 39);
            p.Polygon(0xf4e0f8, 62, 23, 66, 19, 81, 32, 77, 36);
            p.Polygon(0xfffff8, 65, 23, 67, 21, 77, 29, 75, 31);
            p.Ellipse(18, 46, 3.6f, 3.6f, 0xfffff8);
            p.Polygon(0xffe5f3, 25, 23, 28, 29, 34, 32, 28, 35, 25, 41, 22, 35, 16, 32, 22, 29);
        });

        Texture2D sheet = Resources.Load<Texture2D>("NotebookStickers/HeiseiStickerSheet");
        if (sheet != null && sheet.width % 3 == 0 && sheet.width * 2 == sheet.height * 3)
        {
            stickers[StickerKind.Heart] = Slice(sheet, 0, 0, "パールハート");
            stickers[StickerKind.Ribbon] = Slice(sheet, 1, 0, "水玉リボン");
            stickers[StickerKind.Bunny] = Slice(sheet, 2, 0, "うさぎ");
            stickers[StickerKind.Cat] = Slice(sheet, 0, 1, "ねこ");
            stickers[StickerKind.Note] = Slice(sheet, 1, 1, "音符");
            Hamster = Slice(sheet, 2, 1, "ハムスター");
            return;
        }

        // シートを取り込む前も、仮素材でクイズとシール帳を試せる。
        Hamster = Draw("Hamster", DrawHamster);
        stickers[StickerKind.Heart] = Draw("Pearl heart", DrawHeart);
        stickers[StickerKind.Ribbon] = Draw("Dot ribbon", DrawRibbon);
        stickers[StickerKind.Bunny] = Draw("Bunny", DrawBunny);
        stickers[StickerKind.Cat] = Draw("Cat", DrawCat);
        stickers[StickerKind.Note] = Draw("Music note", DrawNote);
    }

    public static Color Ink(uint hex) => new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255);

    private Sprite Slice(Texture2D sheet, int column, int rowFromTop, string name)
    {
        // PNGは上から並ぶが、Unityのスプライト座標は下が原点。
        int edge = sheet.width / 3;
        var area = new Rect(column * edge, (1 - rowFromTop) * edge, edge, edge);
        Sprite sprite = Sprite.Create(sheet, area, new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect);
        sprite.name = name;
        generated.Add(sprite);
        return sprite;
    }

    private Sprite Draw(string name, Action<Painting> draw)
    {
        var painting = new Painting();
        draw(painting);
        return MakeSprite(name, painting.Pixels, Painting.Size, Vector4.zero);
    }

    private Sprite MakeSprite(string name, Color[] pixels, int size, Vector4 border, TextureWrapMode wrap = TextureWrapMode.Clamp)
    {
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = name + " pixels",
            wrapMode = wrap,
            filterMode = FilterMode.Bilinear
        };
        texture.SetPixels(pixels);
        texture.Apply(false, true);
        var sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f),
            100, 0, SpriteMeshType.FullRect, border);
        sprite.name = name;
        generated.Add(sprite);
        generated.Add(texture);
        return sprite;
    }

    public void Dispose()
    {
        foreach (UnityEngine.Object asset in generated)
            UnityEngine.Object.Destroy(asset);
    }

    private static void DrawHamster(Painting p)
    {
        p.Ellipse(50, 86, 37, 7, 0xe1b0be);
        p.Ellipse(27, 30, 17, 18, 0xfff6ee);
        p.Ellipse(73, 30, 17, 18, 0xfff6ee);
        p.Ellipse(50, 56, 43, 34, 0xfff6ee);
        p.Ellipse(28, 31, 12, 13, 0xe987a8);
        p.Ellipse(72, 31, 12, 13, 0xe987a8);
        p.Ellipse(28, 31, 7, 9, 0xffbbcb);
        p.Ellipse(72, 31, 7, 9, 0xffbbcb);
        p.Ellipse(50, 57, 38, 29, 0xf3a2bd);
        p.Ellipse(50, 66, 31, 19, 0xffe3da);
        p.Ellipse(37, 53, 3.4f, 4.2f, 0x633b4d);
        p.Ellipse(63, 53, 3.4f, 4.2f, 0x633b4d);
        p.Ellipse(50, 61, 4, 2.6f, 0xae5272);
        p.Ellipse(26, 64, 6, 3.5f, 0xe98ba5);
        p.Ellipse(74, 64, 6, 3.5f, 0xe98ba5);
        p.Ellipse(36, 82, 8, 4, 0xf4a8ba);
        p.Ellipse(64, 82, 8, 4, 0xf4a8ba);
        p.Ellipse(45, 39, 9, 2.5f, 0xffc8d5);
    }

    private static void DrawHeart(Painting p)
    {
        p.Heart(2.48f, 0xe1b4bf, 53);
        p.Heart(2.48f, 0xfffbf2, 50);
        p.Heart(2.09f, 0xe887a6, 50);
        p.Heart(1.88f, 0xf8b3c9, 47);
        p.Ellipse(28, 36, 7, 3.7f, 0xffeefa);
        p.Ellipse(20, 43, 2.4f, 2.4f, 0xfff8f9);
        p.Ellipse(62, 63, 2.9f, 2.9f, 0xfff9ed);
        p.Ellipse(68, 56, 2.0f, 2.0f, 0xfff9ed);
    }

    private static void DrawRibbon(Painting p)
    {
        p.Polygon(0xfffaf1, 7, 20, 21, 15, 50, 32, 79, 15, 93, 20, 95, 66, 85, 74, 76, 89,
            65, 81, 57, 94, 35, 93, 33, 82, 22, 88, 14, 73, 5, 66);
        p.Polygon(0xda789b, 40, 53, 62, 54, 76, 81, 64, 76, 56, 88, 49, 67, 42, 87, 37, 76, 24, 81);
        p.Polygon(0xeb8cad, 12, 24, 22, 21, 49, 39, 79, 21, 88, 24, 90, 63, 80, 68, 50, 55, 20, 68, 10, 63);
        p.Polygon(0xf8acc4, 15, 27, 22, 24, 49, 42, 78, 24, 85, 27, 85, 58, 78, 61, 50, 51, 22, 62, 15, 58);
        p.Ellipse(50, 48, 12, 13, 0xe17f9f);
        p.Ellipse(48, 44, 7, 7, 0xf6a9c2);
        p.Ellipse(23, 34, 3, 3, 0xfff8f1);
        p.Ellipse(30, 49, 3.4f, 3.4f, 0xfff8f1);
        p.Ellipse(20, 55, 2.2f, 2.2f, 0xfff8f1);
        p.Ellipse(76, 34, 3, 3, 0xfff8f1);
        p.Ellipse(69, 49, 3.4f, 3.4f, 0xfff8f1);
        p.Ellipse(81, 55, 2.2f, 2.2f, 0xfff8f1);
    }

    private static void DrawBunny(Painting p)
    {
        p.Ellipse(34, 31, 13, 24, 0xe0bfca);
        p.Ellipse(66, 31, 13, 24, 0xe0bfca);
        p.Ellipse(50, 66, 36, 27, 0xe0bfca);
        p.Ellipse(34, 29, 11, 23, 0xfff9ef);
        p.Ellipse(66, 29, 11, 23, 0xfff9ef);
        p.Ellipse(34, 29, 5, 15, 0xf7c2d1);
        p.Ellipse(66, 29, 5, 15, 0xf7c2d1);
        p.Ellipse(50, 65, 34, 25, 0xfff8ed);
        p.Ellipse(38, 62, 2.8f, 3.7f, 0x604357);
        p.Ellipse(62, 62, 2.8f, 3.7f, 0x604357);
        p.Ellipse(50, 70, 3.5f, 2.3f, 0xb0617d);
        p.Ellipse(29, 70, 5.6f, 3, 0xf4bbc7);
        p.Ellipse(71, 70, 5.6f, 3, 0xf4bbc7);
        p.Ellipse(47, 81, 10, 4, 0xfce4e6);
    }

    private static void DrawCat(Painting p)
    {
        p.Polygon(0xfff9ed, 11, 54, 14, 14, 39, 31, 61, 31, 86, 14, 89, 54);
        p.Ellipse(50, 61, 42, 32, 0xfff9ed);
        p.Polygon(0xc4afd9, 17, 55, 19, 22, 42, 36, 58, 36, 81, 22, 83, 55);
        p.Ellipse(50, 61, 36, 27, 0xc4afd9);
        p.Polygon(0xf2c1d4, 22, 43, 23, 29, 34, 39);
        p.Polygon(0xf2c1d4, 78, 43, 77, 29, 66, 39);
        p.Ellipse(50, 69, 26, 17, 0xe7daed);
        p.Ellipse(38, 59, 2.8f, 3.8f, 0x57435f);
        p.Ellipse(62, 59, 2.8f, 3.8f, 0x57435f);
        p.Ellipse(50, 67, 3.5f, 2.4f, 0xa76582);
        p.Ellipse(26, 67, 5, 2.6f, 0xedaec5);
        p.Ellipse(74, 67, 5, 2.6f, 0xedaec5);
        p.Ellipse(52, 44, 7, 2.6f, 0xe9d9f5);
    }

    private static void DrawNote(Painting p)
    {
        p.Polygon(0xfff9ef, 43, 20, 88, 9, 88, 68, 67, 74, 67, 39, 58, 41, 58, 80, 38, 91, 39, 34);
        p.Ellipse(35, 77, 23, 16, 0xfff9ef);
        p.Ellipse(66, 65, 22, 16, 0xfff9ef);
        p.Polygon(0x819fbc, 47, 24, 82, 15, 82, 66, 73, 69, 73, 32, 54, 37, 54, 76, 45, 79);
        p.Ellipse(35, 77, 18, 11, 0x94b7d0);
        p.Ellipse(65, 65, 17, 11, 0x94b7d0);
        p.Ellipse(29, 74, 5, 2.5f, 0xdbeef5);
        p.Ellipse(60, 62, 5, 2.5f, 0xdbeef5);
        p.Polygon(0xeaa6bc, 21, 23, 24, 31, 32, 34, 24, 37, 21, 45, 18, 37, 10, 34, 18, 31);
    }

    private sealed class Painting
    {
        public const int Size = 100;
        public readonly Color[] Pixels = new Color[Size * Size];

        public void Ellipse(float x, float y, float rx, float ry, uint hex)
        {
            Color color = Ink(hex);
            for (int row = Mathf.Max(0, (int)(y - ry - 1)); row < Mathf.Min(Size, y + ry + 1); row++)
            for (int col = Mathf.Max(0, (int)(x - rx - 1)); col < Mathf.Min(Size, x + rx + 1); col++)
            {
                float dx = (col + 0.5f - x) / rx;
                float dy = (row + 0.5f - y) / ry;
                Paint(col, row, color, Mathf.Clamp01(0.5f + (1 - Mathf.Sqrt(dx * dx + dy * dy)) * Mathf.Min(rx, ry)));
            }
        }

        public void Heart(float scale, uint hex, float yOffset)
        {
            var points = new float[96];
            for (int i = 0; i < points.Length / 2; i++)
            {
                float angle = i * 2 * Mathf.PI / (points.Length / 2);
                float sine = Mathf.Sin(angle);
                points[2 * i] = 50 + scale * 16 * sine * sine * sine;
                points[2 * i + 1] = yOffset - scale * (13 * Mathf.Cos(angle) - 5 * Mathf.Cos(2 * angle)
                    - 2 * Mathf.Cos(3 * angle) - Mathf.Cos(4 * angle));
            }
            Polygon(hex, points);
        }

        public void Polygon(uint hex, params float[] points)
        {
            Color color = Ink(hex);
            for (int row = 0; row < Size; row++)
            for (int col = 0; col < Size; col++)
            {
                // 1ピクセルの中を4点調べると、斜めの輪郭がなめらかになる。
                float coverage = (Inside(col + 0.25f, row + 0.25f, points)
                    + Inside(col + 0.75f, row + 0.25f, points)
                    + Inside(col + 0.25f, row + 0.75f, points)
                    + Inside(col + 0.75f, row + 0.75f, points)) * 0.25f;
                Paint(col, row, color, coverage);
            }
        }

        private static int Inside(float x, float y, float[] points)
        {
            bool inside = false;
            for (int i = 0, previous = points.Length - 2; i < points.Length; previous = i, i += 2)
            {
                float yi = points[i + 1];
                float yp = points[previous + 1];
                if ((yi > y) != (yp > y) && x < (points[previous] - points[i]) * (y - yi) / (yp - yi) + points[i])
                    inside = !inside;
            }
            return inside ? 1 : 0;
        }

        private void Paint(int x, int y, Color color, float alpha)
        {
            if (alpha <= 0)
                return;
            int index = (Size - 1 - y) * Size + x;
            Color before = Pixels[index];
            float remaining = before.a * (1 - alpha);
            Color mixed = (color * alpha + before * remaining) / (alpha + remaining);
            mixed.a = alpha + remaining;
            Pixels[index] = mixed;
        }
    }
}
