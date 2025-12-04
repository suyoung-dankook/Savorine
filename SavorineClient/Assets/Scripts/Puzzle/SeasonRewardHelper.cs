using System.Collections.Generic;
using UnityEngine;

public static class SeasonRewardHelper
{
    private static float GetBaseWeight(SeasonType season, int rarity)
    {
        rarity = Mathf.Clamp(rarity, 1, 5);

        switch (season)
        {
            case SeasonType.Spring:
                switch (rarity)
                {
                    case 1: return 80f;
                    case 2: return 20f;
                    case 3: return 5f;
                    default: return 0f;
                }

            case SeasonType.Summer:
                switch (rarity)
                {
                    case 1: return 50f;
                    case 2: return 35f;
                    case 3: return 15f;
                    case 4: return 5f;
                    default: return 0f;
                }

            case SeasonType.Autumn:
                switch (rarity)
                {
                    case 1: return 20f;
                    case 2: return 35f;
                    case 3: return 30f;
                    case 4: return 15f;
                    case 5: return 5f;
                    default: return 0f;
                }

            case SeasonType.Winter:
                switch (rarity)
                {
                    case 1: return 0f;
                    case 2: return 10f;
                    case 3: return 30f;
                    case 4: return 40f;
                    case 5: return 20f;
                    default: return 0f;
                }

            default:
                return 1f;
        }
    }

    private static float GetDifficultyFactor(int difficultyLevel, int rarity)
    {
        float baseFactor = 1f;
        float perLevel = 0.1f;

        float extra = difficultyLevel * perLevel * (rarity - 1);
        return Mathf.Max(0.1f, baseFactor + extra);
    }

    public static IngredientData PickIngredient(SeasonType season, int difficultyLevel, IngredientData[] candidates)
    {
        if (candidates == null || candidates.Length == 0)
            return null;

        return PickWeighted(
            season,
            difficultyLevel,
            candidates,
            ing => Mathf.Clamp(ing.rarity, 1, 5)
        );
    }

    public static RecipeData PickRecipe(SeasonType season, int difficultyLevel, RecipeData[] candidates)
    {
        if (candidates == null || candidates.Length == 0)
            return null;

        return PickWeighted(
            season,
            difficultyLevel,
            candidates,
            rec => Mathf.Clamp(rec.rarity, 1, 5)
        );
    }

    private static T PickWeighted<T>(
        SeasonType season,
        int difficultyLevel,
        T[] candidates,
        System.Func<T, int> getRarity)
    {
        float totalWeight = 0f;
        float[] weights = new float[candidates.Length];

        for (int i = 0; i < candidates.Length; i++)
        {
            int rarity = getRarity(candidates[i]);
            float baseW = GetBaseWeight(season, rarity);
            float diffFactor = GetDifficultyFactor(difficultyLevel, rarity);
            float w = baseW * diffFactor;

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
}
