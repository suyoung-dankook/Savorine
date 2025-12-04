#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public static class RecipeGenerator
{
    private class RecipeInfo
    {
        public string name;
        public string[] ingredientNames;

        public RecipeInfo(string name, params string[] ingredientNames)
        {
            this.name = name;
            this.ingredientNames = ingredientNames;
        }
    }

    [MenuItem("Savorine/Generate/Generate Recipes")]
    public static void GenerateRecipes()
    {
        const string dataFolder = "Assets/Data";
        const string recipeFolder = "Assets/Data/Recipes";

        if (!AssetDatabase.IsValidFolder(dataFolder))
        {
            AssetDatabase.CreateFolder("Assets", "Data");
        }

        if (!AssetDatabase.IsValidFolder(recipeFolder))
        {
            AssetDatabase.CreateFolder(dataFolder, "Recipes");
        }

        Dictionary<string, IngredientData> ingredientByName = new Dictionary<string, IngredientData>();

        string[] ingredientGuids = AssetDatabase.FindAssets("t:IngredientData");
        foreach (var guid in ingredientGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var ing = AssetDatabase.LoadAssetAtPath<IngredientData>(path);
            if (ing != null && !string.IsNullOrEmpty(ing.displayName))
            {
                if (!ingredientByName.ContainsKey(ing.displayName))
                {
                    ingredientByName.Add(ing.displayName, ing);
                }
            }
        }

        if (ingredientByName.Count == 0)
        {
            return;
        }

        RecipeInfo[] recipeList = new RecipeInfo[]
        {
            new RecipeInfo("달걀프라이", "달걀"),
            new RecipeInfo("구운감자", "감자"),
            new RecipeInfo("허브잎차", "허브잎"),
            new RecipeInfo("트러플오일드레싱", "트러플오일"),
            new RecipeInfo("캐비아샷", "캐비아"),

            new RecipeInfo("버터빵반죽", "밀가루", "버터"),
            new RecipeInfo("스크램블에그", "달걀", "우유"),
            new RecipeInfo("레몬에이드", "레몬", "설탕"),
            new RecipeInfo("마늘버터", "마늘", "버터"),
            new RecipeInfo("토마토샐러드", "토마토", "양파"),
            new RecipeInfo("치즈감자구이", "감자", "치즈"),
            new RecipeInfo("치즈오믈렛", "달걀", "치즈"),
            new RecipeInfo("버터옥수수구이", "옥수수", "버터"),
            new RecipeInfo("꿀레몬차", "꿀", "레몬"),
            new RecipeInfo("초코우유", "초콜릿", "우유"),

            new RecipeInfo("팬케이크", "밀가루", "우유", "달걀"),
            new RecipeInfo("초코팬케이크", "밀가루", "우유", "초콜릿"),
            new RecipeInfo("허브구운치킨", "치킨살", "허브잎", "마늘"),
            new RecipeInfo("레몬버터연어구이", "연어살", "버터", "레몬"),
            new RecipeInfo("감자치즈그라탱", "감자", "치즈", "우유"),
            new RecipeInfo("브로콜리스프", "브로콜리", "우유", "버터"),
            new RecipeInfo("시금치크림파스타", "시금치", "우유", "치즈"),
            new RecipeInfo("토마토치즈샐러드", "토마토", "치즈", "양파"),
            new RecipeInfo("과일샐러드", "사과", "배", "바나나"),
            new RecipeInfo("베리믹스컵", "딸기", "블루베리", "라즈베리"),
            new RecipeInfo("감자베이컨볶음", "감자", "베이컨", "양파"),
            new RecipeInfo("버섯크림수프", "버섯", "우유", "버터"),
            new RecipeInfo("매운고추볶음밥", "고추", "양파", "식용유"),
            new RecipeInfo("옥수수버터구이플레이트", "옥수수", "버터", "소금"),
            new RecipeInfo("허브감자구이", "감자", "허브잎", "마늘"),
            new RecipeInfo("마늘버터새우", "새우", "마늘", "버터"),
            new RecipeInfo("소고기스테이크", "소고기", "버터", "소금"),
            new RecipeInfo("허브포크구이", "돼지고기", "허브잎", "마늘"),
            new RecipeInfo("치즈버섯오믈렛", "달걀", "치즈", "버섯"),
            new RecipeInfo("허니버터감자", "감자", "버터", "꿀"),

            new RecipeInfo("해산물크림파스타", "새우", "게살", "우유", "버터"),
            new RecipeInfo("해물토마토스튜", "새우", "문어", "토마토", "양파"),
            new RecipeInfo("소고기채소스튜", "소고기", "감자", "당근", "양파"),
            new RecipeInfo("치킨야채볶음", "치킨살", "브로콜리", "당근", "양파"),
            new RecipeInfo("연어스테이크플레이트", "연어살", "브로콜리", "레몬", "버터"),
            new RecipeInfo("베이컨감자치즈구이", "감자", "베이컨", "치즈", "양파"),
            new RecipeInfo("버섯크림리조토", "버섯", "양파", "우유", "치즈"),
            new RecipeInfo("초코베리파르페", "초콜릿", "딸기", "블루베리", "우유"),
            new RecipeInfo("허브소금구이야채", "브로콜리", "시금치", "허브잎", "바닷소금꽃(플뢰르드셀)"),
            new RecipeInfo("트러플버섯파스타", "송로버섯", "버섯", "버터", "우유"),

            new RecipeInfo("프리미엄스테이크플레이트", "소고기", "감자", "브로콜리", "버터", "바닷소금꽃(플뢰르드셀)"),
            new RecipeInfo("왕새우해물모둠", "새우", "문어", "게살", "레몬", "버터"),
            new RecipeInfo("럭셔리트러플리조토", "송로버섯", "버섯", "양파", "우유", "트러플오일"),
            new RecipeInfo("사프란해물리조토", "사프란", "새우", "게살", "양파", "버터"),
            new RecipeInfo("로열디저트플레이트", "사과", "바나나", "딸기", "초콜릿", "코코넛크림"),
        };

        int createdCount = 0;
        int updatedCount = 0;
        List<string> errorRecipes = new List<string>();

        foreach (var info in recipeList)
        {
            string id = $"R_{info.name}";

            string assetPath = $"{recipeFolder}/{id}.asset";

            List<IngredientData> ingList = new List<IngredientData>();
            bool missingIngredient = false;

            foreach (var ingName in info.ingredientNames)
            {
                if (!ingredientByName.TryGetValue(ingName, out var ing))
                {
                    missingIngredient = true;
                    break;
                }
                ingList.Add(ing);
            }

            if (missingIngredient)
            {
                errorRecipes.Add(info.name);
                continue;
            }

            int rarity = CalculateRecipeRarity(ingList);

            var existing = AssetDatabase.LoadAssetAtPath<RecipeData>(assetPath);
            RecipeData recipeAsset = existing;

            if (recipeAsset == null)
            {
                recipeAsset = ScriptableObject.CreateInstance<RecipeData>();
                AssetDatabase.CreateAsset(recipeAsset, assetPath);
                createdCount++;
            }
            else
            {
                updatedCount++;
            }

            recipeAsset.id = id;
            recipeAsset.displayName = info.name;
            recipeAsset.rarity = rarity;

            var reqList = new List<IngredientAmount>();
            foreach (var ing in ingList)
            {
                var ia = new IngredientAmount
                {
                    ingredient = ing,
                    amount = 1
                };
                reqList.Add(ia);
            }
            recipeAsset.requiredIngredients = reqList.ToArray();

            EditorUtility.SetDirty(recipeAsset);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();


        if (errorRecipes.Count > 0)
        {
        }
    }

    private static int CalculateRecipeRarity(List<IngredientData> ingredients)
    {
        if (ingredients == null || ingredients.Count == 0)
            return 1;

        float avgRarity = (float)ingredients.Average(i => Mathf.Clamp(i.rarity, 1, 5));
        int count = ingredients.Count;

        float countBonus = 0f;
        switch (count)
        {
            case 1: countBonus = 0.0f; break;
            case 2: countBonus = 0.2f; break;
            case 3: countBonus = 0.4f; break;
            case 4: countBonus = 0.6f; break;
            case 5: countBonus = 0.8f; break;
        }

        float raw = avgRarity + countBonus;
        int finalRarity = Mathf.Clamp(Mathf.RoundToInt(raw), 1, 5);
        return finalRarity;
    }
}
#endif
