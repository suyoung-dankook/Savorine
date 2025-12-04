#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class AnimalGenerator
{
    private class AnimalInfo
    {
        public string name;
        public string description;
        public int rarity;

        public AnimalInfo(string name, string description, int rarity)
        {
            this.name = name;
            this.description = description;
            this.rarity = rarity;
        }
    }

    [MenuItem("Savorine/Generate/Generate Animals")]
    public static void GenerateAnimals()
    {
        const string dataFolder = "Assets/Data";
        const string animalFolder = "Assets/Data/Animals";

        if (!AssetDatabase.IsValidFolder(dataFolder))
        {
            AssetDatabase.CreateFolder("Assets", "Data");
        }
        if (!AssetDatabase.IsValidFolder(animalFolder))
        {
            AssetDatabase.CreateFolder(dataFolder, "Animals");
        }

        AnimalInfo[] animals = new AnimalInfo[]
        {
            new AnimalInfo("고양이",
                "부드러운 발소리와 함께 조용히 다가와 요리 냄새를 맡는 고양이. 햇빛 드는 창가를 가장 좋아한다.",
                1),
            new AnimalInfo("강아지",
                "꼬리를 세차게 흔들며 주위를 맴도는 강아지. 맛있는 냄새가 나면 귀가 쫑긋 선다.",
                1),
            new AnimalInfo("토끼",
                "아삭아삭한 채소 소리에 금방 뛰어오는 토끼. 당근을 보면 눈이 반짝인다.",
                1),
            new AnimalInfo("다람쥐",
                "작은 손으로 재료를 꼭 쥐고 이리저리 숨기는 다람쥐. 견과류 요리에 관심이 많다.",
                1),
            new AnimalInfo("참새",
                "창틀에 살짝 내려앉아 요리 과정을 지켜보는 참새. 빵 부스러기에는 특히 약하다.",
                1),

            new AnimalInfo("오리",
                "꾸덕한 소스를 유심히 바라보는 오리. 물가에서 놀다가도 맛있는 냄새가 나면 슬쩍 다가온다.",
                2),
            new AnimalInfo("너구리",
                "밤이 되면 조용히 나타나는 너구리. 남은 재료가 있는지 부엌 주변을 살피는 버릇이 있다.",
                2),
            new AnimalInfo("여우",
                "살짝 거리를 두고 지켜보는 여우. 향이 진한 요리가 완성되면 슬며시 다가와 눈을 마주친다.",
                2),
            new AnimalInfo("수달",
                "물가에서 재료를 씻는 모습을 흥미롭게 바라보는 수달. 해산물 요리가 나오면 기분이 좋아진다.",
                2),
            new AnimalInfo("고슴도치",
                "잔뜩 웅크린 채 냄새만 맡다가, 안전하다고 느끼면 조금씩 다가오는 고슴도치.",
                2),

            new AnimalInfo("사슴",
                "조용한 발걸음으로 정원 가장자리에 서 있는 사슴. 따뜻한 수프 냄새를 맡으면 한 걸음 더 가까이 온다.",
                3),
            new AnimalInfo("부엉이",
                "늦은 밤, 부엌 불빛을 따라 날아오는 부엉이. 요리사가 쉬지 않고 노력하는지 지켜본다.",
                3),
            new AnimalInfo("펭귄",
                "차가운 재료와 해산물 요리에 관심이 많은 펭귄. 빙판 대신 주방 타일 위를 종종걸음으로 걸어다닌다.",
                3),
            new AnimalInfo("판다",
                "여유로운 눈빛으로 주방 한 켠에 앉아 있는 판다. 채소와 달콤한 디저트를 모두 좋아하는 잡식가다.",
                3),
            new AnimalInfo("알파카",
                "푹신한 털을 흔들며 주위를 서성이던 알파카. 따뜻한 빵 냄새를 맡으면 멈춰 서서 깊게 숨을 들이쉰다.",
                3),

            new AnimalInfo("사자",
                "위엄 있는 발걸음으로 등장하는 사자. 정성이 가득 들어간 메인 요리가 완성될 때만 모습을 드러낸다.",
                4),
            new AnimalInfo("백호",
                "눈처럼 하얀 털을 가진 백호. 특별한 재료가 쓰인 요리에만 관심을 보이며 조용히 주변을 맴돈다.",
                4),
            new AnimalInfo("사막여우",
                "커다란 귀로 작은 소리까지 놓치지 않는 사막여우. 고소한 향이 퍼지면 먼 곳에서도 찾아온다.",
                4),

            new AnimalInfo("불사조",
                "붉은 깃털에서 은은한 빛이 새어나오는 불사조. 뜨거운 요리가 완성되는 순간 불꽃과 함께 모습을 드러낸다.",
                5),
            new AnimalInfo("용",
                "오랜 전설 속에서 내려온 용. 최고의 재료와 정성으로 만든 요리 앞에서만 조용히 고개를 끄덕인다.",
                5),
        };

        int createdCount = 0;
        int updatedCount = 0;

        foreach (var info in animals)
        {
            string id = $"A_{info.name}";
            string assetPath = $"{animalFolder}/{id}.asset";

            var existing = AssetDatabase.LoadAssetAtPath<AnimalData>(assetPath);
            AnimalData asset = existing;

            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<AnimalData>();
                AssetDatabase.CreateAsset(asset, assetPath);
                createdCount++;
            }
            else
            {
                updatedCount++;
            }

            asset.id = id;
            asset.displayName = info.name;
            asset.description = info.description;
            asset.rarity = info.rarity;

            EditorUtility.SetDirty(asset);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

    }
}
#endif
