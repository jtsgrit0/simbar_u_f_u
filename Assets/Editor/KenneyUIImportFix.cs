using UnityEngine;
using UnityEditor;
using System.IO;

public static class KenneyUIImportFix
{
    [MenuItem("GameObject/SimBar UI/Reimport Kenney UI Sprites", false, 19)]
    private static void ReimportSprites()
    {
        string folder = "Assets/Resources/UI/Kenney/Yellow/Default";
        if (!Directory.Exists(folder))
        {
            Debug.LogWarning("Folder not found: " + folder);
            return;
        }

        string[] files = Directory.GetFiles(folder, "*.png");
        int count = 0;
        foreach (string file in files)
        {
            string assetPath = file.Replace("\\", "/");
            if (assetPath.StartsWith("Assets/"))
            {
                var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (importer != null && importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.SaveAndReimport();
                    count++;
                }
            }
        }

        Debug.Log($"Fixed {count} sprites in {folder}");
    }
}
