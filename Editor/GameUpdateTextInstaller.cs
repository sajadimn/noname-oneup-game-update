using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization.Tables;

public static class GameUpdateTextInstaller
{
    public const string TableName = "UI";
    public const string EnglishLocale = "en-US";
    public const string PersianLocale = "fa-IR";

    public static readonly GameUpdateText[] Texts =
    {
        new GameUpdateText("UPDATE_TITLE", "New Update Available", "بروزرسانی جدید"),
        new GameUpdateText("UPDATE_DESCRIPTION", "You can update your game \nnow to get newest levels, \nfeatures and bug fixes.", "برای دریافت مراحل جدید، \nویژگی های جدید و رفع اشکالات بازی، \nمی تونی همین حالا بازی رو آپدیت کنی."),
        new GameUpdateText("UPDATE_NOW", "Update Now", "بروزرسانی"),
        new GameUpdateText("CONTINUE", "Continue", "ادامه")
    };

    public static List<string> Missing()
    {
        List<string> missing = new List<string>();
        StringTableCollection collection = LocalizationEditorSettings.GetStringTableCollection(TableName);
        if (collection == null)
            return missing;

        foreach (GameUpdateText text in Texts)
        {
            foreach (string locale in new[] { EnglishLocale, PersianLocale })
            {
                StringTable table = collection.GetTable(locale) as StringTable;
                if (table != null && string.IsNullOrEmpty(table.GetEntry(text.Key)?.Value))
                    missing.Add(TableName + " " + locale + " " + text.Key);
            }
        }

        return missing;
    }

    public static bool Install()
    {
        StringTableCollection collection = LocalizationEditorSettings.GetStringTableCollection(TableName);
        if (collection == null)
        {
            Debug.LogWarning("OneUp Game Update: no " + TableName + " table, texts not added");
            return false;
        }

        bool changed = false;
        foreach (GameUpdateText text in Texts)
        {
            changed |= AddText(collection, EnglishLocale, text.Key, text.English);
            changed |= AddText(collection, PersianLocale, text.Key, text.Persian);
        }

        if (changed)
        {
            EditorUtility.SetDirty(collection.SharedData);
            AssetDatabase.SaveAssets();
        }

        return changed;
    }

    private static bool AddText(StringTableCollection collection, string locale, string key, string value)
    {
        StringTable table = collection.GetTable(locale) as StringTable;
        if (table == null || !string.IsNullOrEmpty(table.GetEntry(key)?.Value))
            return false;

        table.AddEntry(key, value);
        EditorUtility.SetDirty(table);
        return true;
    }
}
