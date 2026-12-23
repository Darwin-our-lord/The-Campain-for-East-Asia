
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class FolderIcons
{
    // Folder path -> Icon path
    private static readonly Dictionary<string, string> icons = new()
    {
        { "Assets/data/Japan", "Assets/Editor/Icons/JapanFLAG.png" },
        { "Assets/data/USA", "Assets/Editor/Icons/USAFLAG.png" }
    }; 

    private static readonly Dictionary<string, Texture2D> cache = new();

    static FolderIcons()
    {
        EditorApplication.projectWindowItemOnGUI -= DrawIcon;
        EditorApplication.projectWindowItemOnGUI += DrawIcon;
    }

    private static void DrawIcon(string guid, Rect rect)
    {
        if (Event.current.type != EventType.Repaint)
            return;

        string folderPath = AssetDatabase.GUIDToAssetPath(guid);

        if (!AssetDatabase.IsValidFolder(folderPath))
            return;

        if (!icons.TryGetValue(folderPath, out string iconPath))
            return;

        if (!cache.TryGetValue(iconPath, out Texture2D icon))
        {
            icon = AssetDatabase.LoadAssetAtPath<Texture2D>(iconPath);
            cache[iconPath] = icon;
        }

        if (icon == null)
            return;

        // Detect grid view or list view
        bool gridView = rect.height > 20f;

        Rect iconRect;

        if (gridView)
        {
            float size = Mathf.Min(rect.width, rect.height - 14f);

            iconRect = new Rect(
                rect.x + (rect.width - size) * 0.5f,
                rect.y,
                size,
                size
            );
        }
        else
        {
            iconRect = new Rect(rect.x, rect.y, 16f, 16f);
        }

        GUI.DrawTexture(iconRect, icon, ScaleMode.ScaleToFit);
    }
}
