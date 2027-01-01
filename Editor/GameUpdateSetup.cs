using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class GameUpdateSetup
{
    public const string MenuPath = "OneUp/Game Update/Setup";

    static GameUpdateSetup()
    {
        if (Application.isBatchMode)
            return;

        EditorApplication.delayCall += AutoRun;
    }

    [MenuItem(MenuPath)]
    private static void RunFromMenu()
    {
        Debug.Log(Run() ? "OneUp Game Update: setup done" : "OneUp Game Update: already set up");
    }

    public static List<string> Missing()
    {
        List<string> missing = new List<string>();
        if (GameUpdateConfigInstaller.IsMissing())
            missing.Add("Config " + nameof(UpdateConfigs));

        if (!GameUpdateConfigInstaller.UsesPackagePopUp())
            return missing;

        foreach (string file in GameUpdateAssetInstaller.Missing())
            missing.Add("File " + file);

        missing.AddRange(GameUpdateTextInstaller.Missing());
        return missing;
    }

    public static bool Run()
    {
        bool changed = GameUpdateConfigInstaller.Install();
        if (GameUpdateConfigInstaller.UsesPackagePopUp())
        {
            changed |= GameUpdateAssetInstaller.Install();
            changed |= GameUpdateTextInstaller.Install();
        }

        if (changed)
            AssetDatabase.SaveAssets();

        return changed;
    }

    private static void AutoRun()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorApplication.delayCall += AutoRun;
            return;
        }

        if (Missing().Count == 0)
            return;

        if (Run())
            Debug.Log("OneUp Game Update: setup done");
    }
}
