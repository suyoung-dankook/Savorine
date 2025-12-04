using UnityEngine;

[CreateAssetMenu(menuName = "Savorine/Ingredient")]
public class IngredientData : ScriptableObject
{
    public string id;
    public string displayName;
    public Sprite icon;
    [Range(1, 5)]
    public int rarity = 1;
}
