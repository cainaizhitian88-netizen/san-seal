using System;
using System.Collections.Generic;
using UnityEngine;

internal static class NotebookSave
{
    internal const string Key = "gemugemu.notebook.v2";
    private const string LegacyKey = "gemugemu.notebook.v1";

    [Serializable]
    private sealed class LegacySaveData
    {
        public List<StickerKind> unlocked = new List<StickerKind>();
        public List<StickerPlacement> stickers = new List<StickerPlacement>();
    }

    public static NotebookSaveData Read()
    {
        try
        {
            string json = PlayerPrefs.GetString(Key, "");
            if (!string.IsNullOrEmpty(json))
                return JsonUtility.FromJson<NotebookSaveData>(json);

            string legacyJson = PlayerPrefs.GetString(LegacyKey, "");
            return string.IsNullOrEmpty(legacyJson) ? new NotebookSaveData() : ImportLegacy(legacyJson);
        }
        catch (ArgumentException exception)
        {
            Debug.LogWarning($"手帳の保存データを読み込めませんでした：{exception.Message}");
            return new NotebookSaveData();
        }
    }

    private static NotebookSaveData ImportLegacy(string json)
    {
        // 以前の手帳の配置を引き継ぎ、購入済みの種類は各1枚をトレーに入れる。
        LegacySaveData legacy = JsonUtility.FromJson<LegacySaveData>(json);
        var data = new NotebookSaveData();
        if (legacy == null)
            return data;

        if (legacy.stickers != null)
            data.stickers = legacy.stickers;
        if (legacy.unlocked != null)
        {
            foreach (StickerKind kind in legacy.unlocked)
                if (StickerCatalog.Contains(kind))
                    data.inventory[StickerCatalog.Slot(kind, StickerRarity.Normal)] = 1;
        }
        return data;
    }

    public static bool Write(NotebookSaveData data)
    {
        try
        {
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
            return true;
        }
        catch (PlayerPrefsException exception)
        {
            Debug.LogWarning($"手帳のデータを保存できませんでした：{exception.Message}");
            return false;
        }
    }
}
