#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class IngredientGenerator
{
    private class IngredientInfo
    {
        public string name;
        public int rarity;

        public IngredientInfo(string name, int rarity)
        {
            this.name = name;
            this.rarity = rarity;
        }
    }

    [MenuItem("Savorine/Generate/Generate Ingredients")]
    public static void GenerateIngredients()
    {
        const string dataFolder = "Assets/Data";
        const string ingredientFolder = "Assets/Data/Ingredients";

        if (!AssetDatabase.IsValidFolder(dataFolder))
        {
            AssetDatabase.CreateFolder("Assets", "Data");
        }

        if (!AssetDatabase.IsValidFolder(ingredientFolder))
        {
            AssetDatabase.CreateFolder(dataFolder, "Ingredients");
        }

        IngredientInfo[] ingredientList = new IngredientInfo[]
        {
            new IngredientInfo("밀가루", 1),
            new IngredientInfo("설탕", 1),
            new IngredientInfo("소금", 1),
            new IngredientInfo("버터", 1),
            new IngredientInfo("우유", 1),
            new IngredientInfo("달걀", 1),
            new IngredientInfo("식용유", 1),
            new IngredientInfo("마늘", 1),
            new IngredientInfo("양파", 1),
            new IngredientInfo("토마토", 1),
            new IngredientInfo("감자", 1),
            new IngredientInfo("당근", 1),
            new IngredientInfo("파", 1),
            new IngredientInfo("버섯", 1),

            new IngredientInfo("치즈", 2),
            new IngredientInfo("레몬", 2),
            new IngredientInfo("라임", 2),
            new IngredientInfo("사과", 2),
            new IngredientInfo("배", 2),
            new IngredientInfo("바나나", 2),
            new IngredientInfo("딸기", 2),
            new IngredientInfo("블루베리", 2),
            new IngredientInfo("시금치", 2),
            new IngredientInfo("브로콜리", 2),
            new IngredientInfo("옥수수", 2),
            new IngredientInfo("고추", 2),
            new IngredientInfo("콩", 2),

            new IngredientInfo("꿀", 3),
            new IngredientInfo("초콜릿", 3),
            new IngredientInfo("바닐라빈", 3),
            new IngredientInfo("계피", 3),
            new IngredientInfo("허브잎", 3),
            new IngredientInfo("아몬드", 3),
            new IngredientInfo("호두", 3),
            new IngredientInfo("베이컨", 3),
            new IngredientInfo("연어살", 3),
            new IngredientInfo("치킨살", 3),
            new IngredientInfo("돼지고기", 3),

            new IngredientInfo("소고기", 4),
            new IngredientInfo("새우", 4),
            new IngredientInfo("문어", 4),
            new IngredientInfo("게살", 4),
            new IngredientInfo("바닷소금꽃(플뢰르드셀)", 4),

            new IngredientInfo("트러플오일", 5),
            new IngredientInfo("캐비아", 5),
            new IngredientInfo("송로버섯", 5),
            new IngredientInfo("사프란", 5),

            new IngredientInfo("라즈베리", 2),
            new IngredientInfo("파인애플", 2),
            new IngredientInfo("코코넛크림", 3),
        };

        int createdCount = 0;
        int updatedCount = 0;

        foreach (var info in ingredientList)
        {
            string id = $"I_{info.name}";

            string assetPath = $"{ingredientFolder}/{id}.asset";

            var existing = AssetDatabase.LoadAssetAtPath<IngredientData>(assetPath);

            if (existing != null)
            {
                existing.id = id;
                existing.displayName = info.name;
                existing.rarity = info.rarity;

                EditorUtility.SetDirty(existing);
                updatedCount++;
            }
            else
            {
                var ingredient = ScriptableObject.CreateInstance<IngredientData>();
                ingredient.id = id;
                ingredient.displayName = info.name;
                ingredient.rarity = info.rarity;

                AssetDatabase.CreateAsset(ingredient, assetPath);
                createdCount++;
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

    }
}
#endif
