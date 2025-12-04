#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public static class AnimalAppearAutoSetup
{
    [MenuItem("Savorine/Generate/Setup Animal Appear UIs")]
    public static void SetupAnimalAppearUIs()
    {
        var allAnimals = LoadAllAssets<AnimalData>();

        if (allAnimals.Count == 0)
        {
            return;
        }

        var uis = Object.FindObjectsOfType<AnimalAppearUI>(true);
        if (uis.Length == 0)
        {
        }

        int appliedCount = 0;

        foreach (var ui in uis)
        {
            ui.possibleAnimals = allAnimals.ToArray();
            EditorUtility.SetDirty(ui);
            appliedCount++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

    }

    private static List<T> LoadAllAssets<T>() where T : ScriptableObject
    {
        var list = new List<T>();
        string filter = $"t:{typeof(T).Name}";
        string[] guids = AssetDatabase.FindAssets(filter);

        foreach (var guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
                list.Add(asset);
        }

        return list;
    }
}
#endif
