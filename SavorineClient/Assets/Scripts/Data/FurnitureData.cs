using UnityEngine;

[CreateAssetMenu(menuName = "Savorine/Furniture")]
public class FurnitureData : ScriptableObject
{
    public string id;
    public string displayName;
    public FurnitureType type;
    public Sprite sprite;
    [Range(1, 5)]
    public int rarity = 1;
    public int price = 100;
}
