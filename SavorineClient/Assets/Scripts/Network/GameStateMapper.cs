using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class GameStateMapper
{
    public static GameStatePayload FromContext(
        GameContext ctx)
    {
        var payload = new GameStatePayload();

        payload.bonusPoint = ctx.bonusPoint;

        payload.lastCookedRecipeId = ctx.lastCookedRecipe != null ? ctx.lastCookedRecipe.id : null;
        payload.lastVisitedAnimalId = ctx.lastVisitedAnimal != null ? ctx.lastVisitedAnimal.id : null;
        payload.equippedAnimalId = ctx.equippedAnimal != null ? ctx.equippedAnimal.id : null;

        payload.equippedWallId = ctx.equippedWall != null ? ctx.equippedWall.id : null;
        payload.equippedFloorId = ctx.equippedFloor != null ? ctx.equippedFloor.id : null;
        payload.equippedTableId = ctx.equippedTable != null ? ctx.equippedTable.id : null;
        payload.equippedDecorationId = ctx.equippedDecoration != null ? ctx.equippedDecoration.id : null;

        payload.ingredients = ctx.ExportIngredientList();

        payload.unlockedRecipeIds = ctx.unlockedRecipes
            .Where(r => r != null)
            .Select(r => r.id)
            .ToList();

        payload.ownedAnimalIds = ctx.ownedAnimals
            .Where(a => a != null)
            .Select(a => a.id)
            .ToList();

        payload.ownedFurnitureIds = ctx.ownedFurniture
            .Where(f => f != null)
            .Select(f => f.id)
            .ToList();

        return payload;
    }

    public static void ApplyToContext(
        GameStatePayload payload,
        GameContext ctx,
        RecipeData[] allRecipes,
        AnimalData[] allAnimals,
        FurnitureData[] allFurnitures,
        IngredientData[] allIngredients)
    {
        if (payload == null)
        {
            Debug.LogWarning("GameStatePayload is null, skip applying.");
            return;
        }

        var recipeDict = new Dictionary<string, RecipeData>();
        foreach (var r in allRecipes)
        {
            if (r != null && !string.IsNullOrEmpty(r.id))
                recipeDict[r.id] = r;
        }

        var animalDict = new Dictionary<string, AnimalData>();
        foreach (var a in allAnimals)
        {
            if (a != null && !string.IsNullOrEmpty(a.id))
                animalDict[a.id] = a;
        }

        var furnDict = new Dictionary<string, FurnitureData>();
        foreach (var f in allFurnitures)
        {
            if (f != null && !string.IsNullOrEmpty(f.id))
                furnDict[f.id] = f;
        }

        var ingredientDict = new Dictionary<string, IngredientData>();
        foreach (var i in allIngredients)
        {
            if (i != null && !string.IsNullOrEmpty(i.id))
                ingredientDict[i.id] = i;
        }

        ctx.bonusPoint = payload.bonusPoint;

        ctx.ImportIngredients(payload.ingredients, ingredientDict);

        ctx.ClearRecipes();
        if (payload.unlockedRecipeIds != null)
        {
            foreach (var id in payload.unlockedRecipeIds)
            {
                if (id == null) continue;
                if (recipeDict.TryGetValue(id, out var r))
                {
                    ctx.UnlockRecipe(r);
                }
            }
        }

        ctx.ClearAnimals();
        if (payload.ownedAnimalIds != null)
        {
            foreach (var id in payload.ownedAnimalIds)
            {
                if (id == null) continue;
                if (animalDict.TryGetValue(id, out var a))
                {
                    ctx.RegisterVisitedAnimal(a);
                }
            }
        }

        ctx.ClearFurniture();
        if (payload.ownedFurnitureIds != null)
        {
            foreach (var id in payload.ownedFurnitureIds)
            {
                if (id == null) continue;
                if (furnDict.TryGetValue(id, out var f))
                {
                    ctx.AddFurniture(f);
                }
            }
        }

        if (!string.IsNullOrEmpty(payload.lastCookedRecipeId) &&
            recipeDict.TryGetValue(payload.lastCookedRecipeId, out var lastRecipe))
        {
            ctx.RegisterCookedRecipe(lastRecipe);
        }

        if (!string.IsNullOrEmpty(payload.lastVisitedAnimalId) &&
            animalDict.TryGetValue(payload.lastVisitedAnimalId, out var lastAnimal))
        {
            ctx.RegisterVisitedAnimal(lastAnimal);
        }

        if (!string.IsNullOrEmpty(payload.equippedAnimalId) &&
            animalDict.TryGetValue(payload.equippedAnimalId, out var eqAnimal))
        {
            ctx.equippedAnimal = eqAnimal;
        }

        furnDict.TryGetValue(payload.equippedWallId, out ctx.equippedWall);
        furnDict.TryGetValue(payload.equippedFloorId, out ctx.equippedFloor);
        furnDict.TryGetValue(payload.equippedTableId, out ctx.equippedTable);
        furnDict.TryGetValue(payload.equippedDecorationId, out ctx.equippedDecoration);
    }
}
