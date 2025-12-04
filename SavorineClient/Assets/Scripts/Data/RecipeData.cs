using UnityEngine;

[System.Serializable]
public class IngredientAmount
{
    public IngredientData ingredient;
    public int amount;
}

[CreateAssetMenu(menuName = "Savorine/Recipe")]
public class RecipeData : ScriptableObject
{
    public string id;
    public string displayName;
    public Sprite icon;
    public IngredientAmount[] requiredIngredients;
    [Range(1, 5)]
    public int rarity = 1;
}
