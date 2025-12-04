#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public static class RoomShopAutoSetup
{
    [MenuItem("Savorine/Generate/Setup Room Shops")]
    public static void SetupRoomShops()
    {
        var allFurniture = LoadAllAssets<FurnitureData>();
        if (allFurniture.Count == 0)
        {
            return;
        }

        allFurniture.Sort((a, b) =>
        {
            int typeCompare = a.type.CompareTo(b.type);
            if (typeCompare != 0) return typeCompare;

            int rarityCompare = a.rarity.CompareTo(b.rarity);
            if (rarityCompare != 0) return rarityCompare;

            return string.Compare(a.displayName, b.displayName, System.StringComparison.Ordinal);
        });

        var shops = Object.FindObjectsOfType<RoomShopUI>(true);
        if (shops.Length == 0)
        {
            return;
        }

        int appliedCount = 0;

        foreach (var shop in shops)
        {
            shop.shopFurnitureItems = allFurniture.ToArray();
            EditorUtility.SetDirty(shop);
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
