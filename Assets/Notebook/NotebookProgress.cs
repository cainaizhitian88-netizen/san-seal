using System;
using System.Collections.Generic;

internal enum StickerKind { Heart, Ribbon, Bunny, Cat, Note }
internal enum StickerRarity { Normal, Rare, Special }

internal static class StickerCatalog
{
    public static readonly StickerKind[] Kinds =
    {
        StickerKind.Heart, StickerKind.Ribbon, StickerKind.Bunny,
        StickerKind.Cat, StickerKind.Note
    };

    public static readonly StickerRarity[] Rarities = { StickerRarity.Normal, StickerRarity.Rare, StickerRarity.Special };
    private static readonly string[] Names = { "パールハート", "水玉リボン", "うさぎ", "ねこ", "音符" };
    private static readonly string[] RarityNames = { "ノーマル", "レア", "スペシャル" };

    public static bool Contains(StickerKind kind) => (int)kind >= 0 && (int)kind < Kinds.Length;
    public static bool Contains(StickerRarity rarity) => (int)rarity >= 0 && (int)rarity < Rarities.Length;
    public static string Name(StickerKind kind) => Names[(int)kind];
    public static string Name(StickerRarity rarity) => RarityNames[(int)rarity];
    public static int Slot(StickerKind kind, StickerRarity rarity) => (int)rarity * Kinds.Length + (int)kind;
}

[Serializable]
internal sealed class StickerPlacement
{
    public StickerKind kind;
    public StickerRarity rarity;
    // 紙の左下を原点とする、0から1までの相対座標。
    public float x;
    public float y;
}

[Serializable]
internal sealed class NotebookSaveData
{
    public int[] inventory = new int[StickerCatalog.Kinds.Length * StickerCatalog.Rarities.Length];
    public int[] earned = new int[StickerCatalog.Rarities.Length];
    public List<StickerPlacement> stickers = new List<StickerPlacement>();
}

internal sealed class NotebookProgress
{
    public NotebookSaveData Data { get; }

    public NotebookProgress(NotebookSaveData saved)
    {
        Data = saved ?? new NotebookSaveData();
        Data.inventory = NormalizeCounts(Data.inventory, StickerCatalog.Kinds.Length * StickerCatalog.Rarities.Length);
        Data.earned = NormalizeCounts(Data.earned, StickerCatalog.Rarities.Length);
        Data.stickers ??= new List<StickerPlacement>();
        Data.stickers.RemoveAll(sticker => sticker == null || !StickerCatalog.Contains(sticker.kind) || !StickerCatalog.Contains(sticker.rarity));
        foreach (StickerPlacement sticker in Data.stickers)
            SetPosition(sticker, sticker.x, sticker.y);
    }

    public int Count(StickerKind kind, StickerRarity rarity) => Data.inventory[StickerCatalog.Slot(kind, rarity)];

    public StickerKind Earn(StickerRarity rarity)
    {
        // 同じレア度では、水玉リボンから順番に異なるシールを受け取れる。
        int index = (int)rarity;
        StickerKind kind = StickerCatalog.Kinds[(Data.earned[index] % StickerCatalog.Kinds.Length + 1) % StickerCatalog.Kinds.Length];
        if (Data.earned[index] < int.MaxValue)
            Data.earned[index]++;
        AddToInventory(kind, rarity);
        return kind;
    }

    public StickerPlacement Place(StickerKind kind, StickerRarity rarity, float x, float y)
    {
        int index = StickerCatalog.Slot(kind, rarity);
        if (Data.inventory[index] == 0)
            return null;

        Data.inventory[index]--;
        var sticker = new StickerPlacement { kind = kind, rarity = rarity };
        SetPosition(sticker, x, y);
        Data.stickers.Add(sticker);
        return sticker;
    }

    public bool ReturnToInventory(StickerPlacement sticker)
    {
        if (!Data.stickers.Remove(sticker))
            return false;
        AddToInventory(sticker.kind, sticker.rarity);
        return true;
    }

    private void AddToInventory(StickerKind kind, StickerRarity rarity)
    {
        int index = StickerCatalog.Slot(kind, rarity);
        if (Data.inventory[index] < int.MaxValue)
            Data.inventory[index]++;
    }

    private static int[] NormalizeCounts(int[] previous, int count)
    {
        var result = new int[count];
        if (previous != null)
            for (int i = 0; i < Math.Min(previous.Length, count); i++)
                result[i] = Math.Max(0, previous[i]);
        return result;
    }

    public static void SetPosition(StickerPlacement sticker, float x, float y)
    {
        sticker.x = float.IsNaN(x) ? 0.5f : Math.Clamp(x, 0f, 1f);
        sticker.y = float.IsNaN(y) ? 0.5f : Math.Clamp(y, 0f, 1f);
    }
}
