using System.Collections.Generic;
using UnityEngine;

public class GameContext : MonoBehaviour
{
    public static GameContext Instance { get; private set; }

    public int bonusPoint = 0;

    private Dictionary<string, int> ingredientInventory = new Dictionary<string, int>();

    private HashSet<string> unlockedRecipeIds = new HashSet<string>();
    public List<RecipeData> unlockedRecipes = new List<RecipeData>();

    public RecipeData lastCookedRecipe;

    public List<AnimalData> ownedAnimals = new List<AnimalData>();
    private HashSet<string> ownedAnimalIds = new HashSet<string>();

    public AnimalData lastVisitedAnimal;
    public AnimalData equippedAnimal;

    public List<FurnitureData> ownedFurniture = new List<FurnitureData>();
    private HashSet<string> ownedFurnitureIds = new HashSet<string>();

    public FurnitureData equippedWall;
    public FurnitureData equippedFloor;
    public FurnitureData equippedTable;
    public FurnitureData equippedDecoration;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        ownedAnimalIds.Clear();
        foreach (var animal in ownedAnimals)
        {
            if (animal != null && !ownedAnimalIds.Contains(animal.id))
            {
                ownedAnimalIds.Add(animal.id);
            }
        }

        ownedFurnitureIds.Clear();
        foreach (var f in ownedFurniture)
        {
            if (f != null && !ownedFurnitureIds.Contains(f.id))
                ownedFurnitureIds.Add(f.id);
        }
    }

    public void AddIngredient(IngredientData ingredient, int amount)
    {
        if (ingredient == null || amount <= 0) return;

        if (!ingredientInventory.ContainsKey(ingredient.id))
        {
            ingredientInventory[ingredient.id] = 0;
        }

        ingredientInventory[ingredient.id] += amount;
    }

    public int GetIngredientCount(IngredientData ingredient)
    {
        if (ingredient == null) return 0;
        if (!ingredientInventory.TryGetValue(ingredient.id, out int value))
            return 0;
        return value;
    }

    public bool HasIngredientsForRecipe(RecipeData recipe)
    {
        if (recipe == null) return false;

        foreach (var req in recipe.requiredIngredients)
        {
            if (GetIngredientCount(req.ingredient) < req.amount)
                return false;
        }
        return true;
    }

    public bool ConsumeIngredientsForRecipe(RecipeData recipe)
    {
        if (!HasIngredientsForRecipe(recipe))
            return false;

        foreach (var req in recipe.requiredIngredients)
        {
            string id = req.ingredient.id;
            ingredientInventory[id] -= req.amount;
            if (ingredientInventory[id] <= 0)
                ingredientInventory.Remove(id);
        }

        return true;
    }

    public void UnlockRecipe(RecipeData recipe)
    {
        if (recipe == null) return;
        if (unlockedRecipeIds.Contains(recipe.id)) return;

        unlockedRecipeIds.Add(recipe.id);
        unlockedRecipes.Add(recipe);
    }

    public bool IsRecipeUnlocked(RecipeData recipe)
    {
        if (recipe == null) return false;
        return unlockedRecipeIds.Contains(recipe.id);
    }

    public void RegisterCookedRecipe(RecipeData recipe)
    {
        lastCookedRecipe = recipe;
    }

    public void RegisterVisitedAnimal(AnimalData animal)
    {
        if (animal == null) return;

        lastVisitedAnimal = animal;

        if (!ownedAnimalIds.Contains(animal.id))
        {
            ownedAnimalIds.Add(animal.id);
            ownedAnimals.Add(animal);
        }

        if (equippedAnimal == null)
        {
            equippedAnimal = animal;
        }
    }


    public void AddFurniture(FurnitureData furniture)
    {
        if (furniture == null) return;

        if (!ownedFurnitureIds.Contains(furniture.id))
        {
            ownedFurnitureIds.Add(furniture.id);
            ownedFurniture.Add(furniture);
        }
    }

    public bool HasFurniture(FurnitureData furniture)
    {
        if (furniture == null) return false;
        return ownedFurnitureIds.Contains(furniture.id);
    }

    public List<IngredientEntryPayload> ExportIngredientList()
    {
        var list = new List<IngredientEntryPayload>();

        foreach (var kvp in ingredientInventory)
        {
            list.Add(new IngredientEntryPayload
            {
                ingredientId = kvp.Key,
                count = kvp.Value
            });
        }

        return list;
    }

    public void ClearIngredients()
    {
        ingredientInventory.Clear();
    }

    public void ImportIngredients(List<IngredientEntryPayload> payload, Dictionary<string, IngredientData> ingredientDict)
    {
        ClearIngredients();

        if (payload == null) return;

        foreach (var entry in payload)
        {
            if (ingredientDict.TryGetValue(entry.ingredientId, out var ing))
            {
                AddIngredient(ing, entry.count);
            }
        }
    }

    public void ClearRecipes()
    {
        unlockedRecipeIds.Clear();
        unlockedRecipes.Clear();
    }

    public void ClearAnimals()
    {
        ownedAnimalIds.Clear();
        ownedAnimals.Clear();
        lastVisitedAnimal = null;
        equippedAnimal = null;
    }

    public void ClearFurniture()
    {
        ownedFurnitureIds.Clear();
        ownedFurniture.Clear();
        equippedWall = null;
        equippedFloor = null;
        equippedTable = null;
        equippedDecoration = null;
    }

}
