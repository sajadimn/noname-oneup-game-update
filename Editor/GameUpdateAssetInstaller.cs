using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;

public static class GameUpdateAssetInstaller
{
    public const string ProjectFolder = "Assets/Settings";
    private const string PackageAssetsFolder = "Assets~";
    private const string GuidPrefix = "guid:";

    public static string PackageAssetsPath()
    {
        string packagePath = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(GameUpdateAssetInstaller).Assembly).resolvedPath;
        return System.IO.Path.Combine(packagePath, PackageAssetsFolder);
    }

    public static string ReadGuid(string metaPath)
    {
        string line = File.ReadAllLines(metaPath).FirstOrDefault(l => l.StartsWith(GuidPrefix));
        return line == null ? string.Empty : line.Substring(GuidPrefix.Length).Trim();
    }

    public static bool ShouldCopy(string targetPath, string guid)
    {
        if (File.Exists(targetPath) || Directory.Exists(targetPath))
            return false;

        string guidPath = AssetDatabase.GUIDToAssetPath(guid);
        return string.IsNullOrEmpty(guidPath) || !(File.Exists(guidPath) || Directory.Exists(guidPath));
    }

    public static List<string> PackageFiles()
    {
        string root = PackageAssetsPath();
        return Directory.GetFiles(root, "*", SearchOption.AllDirectories)
            .Where(f => !f.EndsWith(".meta") && !System.IO.Path.GetFileName(f).StartsWith("."))
            .Select(f => f.Substring(root.Length).TrimStart('/', '\\').Replace('\\', '/'))
            .OrderBy(f => f)
            .ToList();
    }

    public static List<string> Missing()
    {
        string root = PackageAssetsPath();
        return PackageFiles()
            .Where(f => ShouldCopy(ProjectFolder + "/" + f, ReadGuid(System.IO.Path.Combine(root, f) + ".meta")))
            .ToList();
    }

    public static bool Install()
    {
        string root = PackageAssetsPath();
        List<string> missing = Missing();
        foreach (string file in missing)
        {
            CreateFolders(root, file);
            string source = System.IO.Path.Combine(root, file);
            string target = ProjectFolder + "/" + file;
            File.Copy(source, target);
            File.Copy(source + ".meta", target + ".meta");
        }

        if (missing.Count > 0)
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        return missing.Count > 0;
    }

    private static void CreateFolders(string root, string file)
    {
        string[] parts = file.Split('/');
        string relative = string.Empty;
        for (int i = 0; i < parts.Length - 1; i++)
        {
            relative = relative.Length == 0 ? parts[i] : relative + "/" + parts[i];
            string target = ProjectFolder + "/" + relative;
            if (Directory.Exists(target))
                continue;

            Directory.CreateDirectory(target);
            string packageMeta = System.IO.Path.Combine(root, relative) + ".meta";
            if (File.Exists(packageMeta) && ShouldCopy(target + ".meta", ReadGuid(packageMeta)))
                File.Copy(packageMeta, target + ".meta");
        }
    }
}
