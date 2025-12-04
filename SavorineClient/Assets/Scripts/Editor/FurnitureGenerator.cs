#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class FurnitureGenerator
{
    private class FurnitureInfo
    {
        public string name;
        public FurnitureType type;
        public int rarity;
        public int price;

        public FurnitureInfo(string name, FurnitureType type, int rarity, int price)
        {
            this.name = name;
            this.type = type;
            this.rarity = rarity;
            this.price = price;
        }
    }

    [MenuItem("Savorine/Generate/Generate Furniture")]
    public static void GenerateFurniture()
    {
        const string dataFolder = "Assets/Data";
        const string furnitureFolder = "Assets/Data/Furnitures";

        if (!AssetDatabase.IsValidFolder(dataFolder))
        {
            AssetDatabase.CreateFolder("Assets", "Data");
        }
        if (!AssetDatabase.IsValidFolder(furnitureFolder))
        {
            AssetDatabase.CreateFolder(dataFolder, "Furniture");
        }

        FurnitureInfo[] list = new FurnitureInfo[]
        {
            new FurnitureInfo("기본 벽지",              FurnitureType.Wall, 1, 100),
            new FurnitureInfo("파스텔 벽지",            FurnitureType.Wall, 1, 150),
            new FurnitureInfo("체크무늬 벽지",          FurnitureType.Wall, 2, 200),
            new FurnitureInfo("벽돌 벽지",              FurnitureType.Wall, 2, 250),
            new FurnitureInfo("우든 벽패널",            FurnitureType.Wall, 2, 300),
            new FurnitureInfo("다크 우드 벽패널",      FurnitureType.Wall, 3, 400),
            new FurnitureInfo("플라워 패턴 벽지",      FurnitureType.Wall, 3, 350),
            new FurnitureInfo("골드 라인 벽지",        FurnitureType.Wall, 4, 500),
            new FurnitureInfo("별빛 밤하늘 벽지",      FurnitureType.Wall, 4, 600),
            new FurnitureInfo("루비 마블 벽지",        FurnitureType.Wall, 5, 800),

            new FurnitureInfo("기본 마룻바닥",          FurnitureType.Floor, 1, 100),
            new FurnitureInfo("라이트 우드 바닥",      FurnitureType.Floor, 1, 150),
            new FurnitureInfo("다크 우드 바닥",        FurnitureType.Floor, 2, 250),
            new FurnitureInfo("체크 타일 바닥",        FurnitureType.Floor, 2, 250),
            new FurnitureInfo("대리석 바닥",            FurnitureType.Floor, 3, 400),
            new FurnitureInfo("패턴 러그 바닥",        FurnitureType.Floor, 3, 350),
            new FurnitureInfo("모노톤 타일 바닥",      FurnitureType.Floor, 3, 350),
            new FurnitureInfo("골드라인 대리석 바닥",  FurnitureType.Floor, 4, 600),
            new FurnitureInfo("별빛 유리 바닥",        FurnitureType.Floor, 4, 650),
            new FurnitureInfo("크리스탈 플로어",        FurnitureType.Floor, 5, 900),

            new FurnitureInfo("기본 나무 테이블",        FurnitureType.Table, 1, 120),
            new FurnitureInfo("라운드 티 테이블",        FurnitureType.Table, 1, 150),
            new FurnitureInfo("화이트 식탁",            FurnitureType.Table, 2, 220),
            new FurnitureInfo("블랙 식탁",              FurnitureType.Table, 2, 230),
            new FurnitureInfo("유리 티 테이블",          FurnitureType.Table, 3, 320),
            new FurnitureInfo("빈티지 카페 테이블",      FurnitureType.Table, 3, 330),
            new FurnitureInfo("대형 파티 테이블",        FurnitureType.Table, 3, 380),
            new FurnitureInfo("골드 프레임 테이블",      FurnitureType.Table, 4, 520),
            new FurnitureInfo("마블 탑 다이닝테이블",    FurnitureType.Table, 4, 580),
            new FurnitureInfo("로열 뱅큇 테이블",        FurnitureType.Table, 5, 850),

            new FurnitureInfo("화분 세트",              FurnitureType.Decoration, 1, 100),
            new FurnitureInfo("벽걸이 시계",            FurnitureType.Decoration, 1, 120),
            new FurnitureInfo("액자 세트",              FurnitureType.Decoration, 2, 200),
            new FurnitureInfo("책 더미 데코",          FurnitureType.Decoration, 2, 180),
            new FurnitureInfo("촛불 스탠드",            FurnitureType.Decoration, 3, 260),
            new FurnitureInfo("러그 세트",              FurnitureType.Decoration, 3, 280),
            new FurnitureInfo("실내 조명 스탠드",        FurnitureType.Decoration, 3, 300),
            new FurnitureInfo("샹들리에",               FurnitureType.Decoration, 4, 550),
            new FurnitureInfo("수족관 데코",            FurnitureType.Decoration, 4, 600),
            new FurnitureInfo("크리스털 조각상",        FurnitureType.Decoration, 5, 900),
        };

        int createdCount = 0;
        int updatedCount = 0;

        foreach (var info in list)
        {
            string prefix = GetPrefix(info.type);
            string id = $"{prefix}{info.name}";

            string assetPath = $"{furnitureFolder}/{id}.asset";

            var existing = AssetDatabase.LoadAssetAtPath<FurnitureData>(assetPath);
            FurnitureData asset = existing;

            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<FurnitureData>();
                AssetDatabase.CreateAsset(asset, assetPath);
                createdCount++;
            }
            else
            {
                updatedCount++;
            }

            asset.id = id;
            asset.displayName = info.name;
            asset.type = info.type;
            asset.rarity = info.rarity;
            asset.price = info.price;

            EditorUtility.SetDirty(asset);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

    }

    private static string GetPrefix(FurnitureType type)
    {
        switch (type)
        {
            case FurnitureType.Wall:
                return "W_";
            case FurnitureType.Floor:
                return "F_";
            case FurnitureType.Table:
                return "T_";
            case FurnitureType.Decoration:
                return "D_";
            default:
                return "X_";
        }
    }
}
#endif
