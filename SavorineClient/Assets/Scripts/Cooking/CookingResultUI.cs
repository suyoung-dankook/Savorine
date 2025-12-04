using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CookingResultUI : MonoBehaviour
{
    [Header("UI References")]
    public Image dishIconImage;
    public TextMeshProUGUI dishNameText;
    public TextMeshProUGUI descriptionText;

    [Header("Panels")]
    public GameObject cookingMainPanel;
    public GameObject cookResultPanel;
    public GameObject animalAppearPanel;

    public AnimalAppearUI animalAppearUI;

    private RecipeData currentRecipe;

    public void ShowResult(RecipeData recipe)
    {
        currentRecipe = recipe;

        if (cookResultPanel != null)
            cookResultPanel.SetActive(true);

        if (cookingMainPanel != null)
            cookingMainPanel.SetActive(false);

        if (dishIconImage != null)
            dishIconImage.sprite = recipe != null ? recipe.icon : null;

        if (dishNameText != null)
            dishNameText.text = recipe != null ? recipe.displayName : "Unknown";

        if (descriptionText != null)
        {
            descriptionText.text = $"{recipe.displayName}\nAnimal Appear";
        }
    }

    public void OnClick_GoToAnimal()
    {
        if (cookResultPanel != null)
            cookResultPanel.SetActive(false);

        if (animalAppearPanel != null)
            animalAppearPanel.SetActive(true);

        if (animalAppearUI != null)
            animalAppearUI.ShowAnimalForRecipe(currentRecipe);
    }

    public void OnClick_BackToCooking()
    {
        if (cookResultPanel != null)
            cookResultPanel.SetActive(false);

        if (cookingMainPanel != null)
            cookingMainPanel.SetActive(true);
    }
}
