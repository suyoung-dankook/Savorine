using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public static class AnimalAppearHelper
{
    public static AnimalData PickAnimal(AnimalData[] candidates, RecipeData recipe)
    {
        if (candidates == null || candidates.Length == 0)
            return null;

        int recipeRarity = (recipe != null) ? Mathf.Clamp(recipe.rarity, 1, 5) : 1;

        float totalWeight = 0f;
        float[] weights = new float[candidates.Length];

        for (int i = 0; i < candidates.Length; i++)
        {
            var animal = candidates[i];
            if (animal == null)
            {
                weights[i] = 0f;
                continue;
            }

            int r = Mathf.Clamp(animal.rarity, 1, 5);

            float baseW = GetBaseWeight(r);

            float bonusFactor = GetRecipeBonusFactor(recipeRarity, r);

            float w = baseW * bonusFactor;
            if (w < 0f) w = 0f;

            weights[i] = w;
            totalWeight += w;
        }

        if (totalWeight <= 0f)
        {
            int idx = Random.Range(0, candidates.Length);
            return candidates[idx];
        }

        float rand = Random.Range(0f, totalWeight);
        float accum = 0f;

        for (int i = 0; i < candidates.Length; i++)
        {
            accum += weights[i];
            if (rand <= accum)
                return candidates[i];
        }

        return candidates[candidates.Length - 1];
    }

    private static float GetBaseWeight(int rarity)
    {
        switch (Mathf.Clamp(rarity, 1, 5))
        {
            case 1: return 50f;
            case 2: return 30f;
            case 3: return 12f;
            case 4: return 6f;
            case 5: return 2f;
            default: return 1f;
        }
    }

    private static float GetRecipeBonusFactor(int recipeRarity, int animalRarity)
    {
        float baseFactor = 1f;

        int rr = Mathf.Clamp(recipeRarity, 1, 5);
        int ar = Mathf.Clamp(animalRarity, 1, 5);

        float extra = 0.15f * (rr - 1) * (ar - 1);
        return Mathf.Max(0.1f, baseFactor + extra);
    }
}
