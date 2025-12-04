#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public static class SeasonRewardAutoSetup
{
    [MenuItem("Savorine/Generate/Setup Season Reward Tables")]
    public static void SetupSeasonRewards()
    {
        var allIngredients = LoadAllAssets<IngredientData>();
        var allRecipes = LoadAllAssets<RecipeData>();

        if (allIngredients.Count == 0 || allRecipes.Count == 0)
        {
            return;
        }

        var springIngredients = allIngredients.Where(i => IsForSeason(i.rarity, SeasonType.Spring)).ToArray();
        var summerIngredients = allIngredients.Where(i => IsForSeason(i.rarity, SeasonType.Summer)).ToArray();
        var autumnIngredients = allIngredients.Where(i => IsForSeason(i.rarity, SeasonType.Autumn)).ToArray();
        var winterIngredients = allIngredients.Where(i => IsForSeason(i.rarity, SeasonType.Winter)).ToArray();

        var springRecipes = allRecipes.Where(r => IsForSeason(r.rarity, SeasonType.Spring)).ToArray();
        var summerRecipes = allRecipes.Where(r => IsForSeason(r.rarity, SeasonType.Summer)).ToArray();
        var autumnRecipes = allRecipes.Where(r => IsForSeason(r.rarity, SeasonType.Autumn)).ToArray();
        var winterRecipes = allRecipes.Where(r => IsForSeason(r.rarity, SeasonType.Winter)).ToArray();

        int totalManagers = 0;

        totalManagers += ApplyToManagers<SpringPuzzleManager>(
            (mgr) =>
            {
                mgr.possibleIngredients = springIngredients;
                mgr.possibleRecipes = springRecipes;
            });

        totalManagers += ApplyToManagers<SummerPuzzleManager>(
            (mgr) =>
            {
                mgr.possibleIngredients = summerIngredients;
                mgr.possibleRecipes = summerRecipes;
            });

        totalManagers += ApplyToManagers<AutumnPuzzleManager>(
            (mgr) =>
            {
                mgr.possibleIngredients = autumnIngredients;
                mgr.possibleRecipes = autumnRecipes;
            });

        totalManagers += ApplyToManagers<WinterPuzzleManager>(
            (mgr) =>
            {
                mgr.possibleIngredients = winterIngredients;
                mgr.possibleRecipes = winterRecipes;
            });

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

    }

    private static bool IsForSeason(int rarity, SeasonType season)
    {
        rarity = Mathf.Clamp(rarity, 1, 5);

        switch (season)
        {
            case SeasonType.Spring:
                return rarity <= 2;
            case SeasonType.Summer:
                return rarity <= 3;
            case SeasonType.Autumn:
                return rarity >= 2 && rarity <= 4;
            case SeasonType.Winter:
                return rarity >= 3;
            default:
                return false;
        }
    }

    private static int ApplyToManagers<T>(System.Action<T> apply) where T : MonoBehaviour
    {
        var managers = Object.FindObjectsOfType<T>(true);
        foreach (var mgr in managers)
        {
            apply(mgr);
            EditorUtility.SetDirty(mgr);
        }
        return managers.Length;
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
