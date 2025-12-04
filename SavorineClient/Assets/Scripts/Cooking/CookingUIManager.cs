using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CookingUIManager : MonoBehaviour
{
    [Header("Recipe List")]
    public RectTransform recipeListContent;
    public GameObject recipeButtonPrefab;

    [Header("Recipe Detail")]
    public Image recipeIconImage;
    public TextMeshProUGUI recipeNameText;
    public TextMeshProUGUI ingredientListText;
    public Button cookButton;

    private RecipeData selectedRecipe;
    public CookingResultUI cookingResultUI;

    private void Start()
    {
        PopulateRecipeList();
        UpdateDetailPanel(null);
    }

    private void PopulateRecipeList()
    {
        foreach (Transform child in recipeListContent)
        {
            Destroy(child.gameObject);
        }

        if (GameContext.Instance == null) return;

        foreach (var recipe in GameContext.Instance.unlockedRecipes)
        {
            GameObject btnObj = Instantiate(recipeButtonPrefab, recipeListContent);
            var image = btnObj.GetComponentInChildren<Image>();
            if (image != null)
            {
                image.sprite = recipe.icon;
            }

            var button = btnObj.GetComponent<Button>();
            if (button != null)
            {
                var capturedRecipe = recipe;
                button.onClick.AddListener(() =>
                {
                    OnClick_RecipeButton(capturedRecipe);
                });
            }
        }
    }

    private void OnClick_RecipeButton(RecipeData recipe)
    {
        selectedRecipe = recipe;
        UpdateDetailPanel(recipe);
    }

    private void UpdateDetailPanel(RecipeData recipe)
    {
        if (recipe == null)
        {
            recipeIconImage.sprite = null;
            recipeNameText.text = "Select Recipe";
            ingredientListText.text = "";
            cookButton.interactable = false;
            return;
        }

        recipeIconImage.sprite = recipe.icon;
        recipeNameText.text = recipe.displayName;

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("<b>Require Ingredient</b>");

        bool canCook = GameContext.Instance != null && GameContext.Instance.HasIngredientsForRecipe(recipe);

        if (GameContext.Instance != null)
        {
            foreach (var req in recipe.requiredIngredients)
            {
                int have = GameContext.Instance.GetIngredientCount(req.ingredient);
                sb.AppendLine($"{req.ingredient.displayName} {have}/{req.amount}");
                if (have < req.amount)
                    canCook = false;
            }
        }

        ingredientListText.text = sb.ToString();
        cookButton.interactable = canCook;
    }

    public void OnClick_Cook()
    {
        if (selectedRecipe == null) return;
        if (GameContext.Instance == null) return;

        if (GameContext.Instance.ConsumeIngredientsForRecipe(selectedRecipe))
        {
            GameContext.Instance.RegisterCookedRecipe(selectedRecipe);

            UpdateDetailPanel(selectedRecipe);

            if (cookingResultUI != null)
            {
                cookingResultUI.ShowResult(selectedRecipe);
            }
        }
        else
        {
        }
    }
}
