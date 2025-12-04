using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class IngredientEntryPayload
{
    public string ingredientId;
    public int count;
}

[Serializable]
public class GameStatePayload
{
    public int bonusPoint;

    public string lastCookedRecipeId;
    public string lastVisitedAnimalId;
    public string equippedAnimalId;

    public string equippedWallId;
    public string equippedFloorId;
    public string equippedTableId;
    public string equippedDecorationId;

    public List<IngredientEntryPayload> ingredients = new();
    public List<string> unlockedRecipeIds = new();
    public List<string> ownedAnimalIds = new();
    public List<string> ownedFurnitureIds = new();
}
