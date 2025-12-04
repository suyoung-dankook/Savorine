using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ClearPopupUI : MonoBehaviour
{
    [Header("Text References")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI recipeText;
    public TextMeshProUGUI ingredientText;

    [Header("Buttons")]
    public Button exitButton;
    public Button continueButton;

    private Action onExitCallback;
    private Action onContinueCallback;

    public void ShowRewards(RecipeData recipe, List<RewardedIngredient> ingredients)
    {
        if (titleText != null)
        {
            titleText.text = "Clear";
        }

        if (recipeText != null)
        {
            if (recipe != null)
            {
                recipeText.text = $"<b>Recipe: </b>\n- {recipe.displayName}";
            }
            else
            {
                recipeText.text = "<b>Recipe</b>\nEmpty";
            }
        }

        if (ingredientText != null)
        {
            if (ingredients == null || ingredients.Count == 0)
            {
                ingredientText.text = "<b>Ingredient</b>\nEmpty";
            }
            else
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("<b>Ingredient: </b>");
                foreach (var ri in ingredients)
                {
                    if (ri.ingredient == null) continue;
                    sb.AppendLine($"{ri.ingredient.displayName} x{ri.amount}");
                }
                ingredientText.text = sb.ToString();
            }
        }
    }

    public void SetupCallbacks(Action onExit, Action onContinue)
    {
        onExitCallback = onExit;
        onContinueCallback = onContinue;

        if (exitButton != null)
        {
            exitButton.onClick.RemoveAllListeners();
            exitButton.onClick.AddListener(() =>
            {
                onExitCallback?.Invoke();
            });
        }

        if (continueButton != null)
        {
            continueButton.onClick.RemoveAllListeners();

            if (onContinueCallback == null)
            {
                continueButton.interactable = false;
            }
            else
            {
                continueButton.interactable = true;
                continueButton.onClick.AddListener(() =>
                {
                    onContinueCallback?.Invoke();
                });
            }
        }
    }
}
