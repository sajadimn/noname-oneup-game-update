using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class GameUpdateConfigInstaller
{
    public const string ConfigsFolder = "Assets/Settings/GameUpdate/Resources";

    public static bool UsesPackagePopUp()
    {
        return AssetDatabase.FindAssets("t:" + nameof(UpdateConfigs))
            .Select(guid => AssetDatabase.LoadAssetAtPath<UpdateConfigs>(AssetDatabase.GUIDToAssetPath(guid)))
            .All(configs => configs == null || configs.UsePackagePopUp);
    }

    public static bool IsMissing()
    {
        return AssetDatabase.FindAssets("t:" + nameof(UpdateConfigs)).Length == 0;
    }

    public static bool Install()
    {
        if (!IsMissing())
            return false;

        Directory.CreateDirectory(ConfigsFolder);
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        UpdateConfigs configs = ScriptableObject.CreateInstance<UpdateConfigs>();
        AssetDatabase.CreateAsset(configs, ConfigsFolder + "/" + UpdateConfigs.ResourceName + ".asset");
        return true;
    }
}
