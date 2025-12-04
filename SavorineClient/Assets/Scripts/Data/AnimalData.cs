using UnityEngine;

[CreateAssetMenu(menuName = "Savorine/Animal")]
public class AnimalData : ScriptableObject
{
    public string id;
    public string displayName;
    public Sprite sprite;
    [TextArea]
    public string description;

    [Range(1, 5)]
    public int rarity = 1;
}
