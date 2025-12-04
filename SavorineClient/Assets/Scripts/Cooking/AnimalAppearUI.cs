using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AnimalAppearUI : MonoBehaviour
{
    [Header("UI References")]
    public Image animalImage;
    public TextMeshProUGUI animalNameText;
    public TextMeshProUGUI descriptionText;

    [Header("Animal Pool")]
    public AnimalData[] possibleAnimals;

    [Header("Panels")]
    public GameObject cookingMainPanel;
    public GameObject cookResultPanel;
    public GameObject animalAppearPanel;

    private AnimalData currentAnimal;

    public void ShowAnimalForRecipe(RecipeData recipe)
    {
        currentAnimal = AnimalAppearHelper.PickAnimal(possibleAnimals, recipe);

        if (currentAnimal != null)
        {
            if (animalImage != null)
                animalImage.sprite = currentAnimal.sprite;

            if (animalNameText != null)
                animalNameText.text = currentAnimal.displayName;

            if (descriptionText != null)
            {
                if (!string.IsNullOrEmpty(currentAnimal.description))
                {
                    descriptionText.text = currentAnimal.description;
                }
                else if (recipe != null)
                {
                    descriptionText.text = $"{recipe.displayName} 냄새를 맡고 {currentAnimal.displayName}이(가) 다가왔다!";
                }
                else
                {
                    descriptionText.text = $"{currentAnimal.displayName}이(가) 어디선가 나타났다!";
                }
            }
        }
        else
        {
            if (animalNameText != null)
                animalNameText.text = "???";

            if (descriptionText != null)
                descriptionText.text = "어디선가 낯선 기운이 느껴진다...";
        }

        if (GameContext.Instance != null && currentAnimal != null)
        {
            GameContext.Instance.RegisterVisitedAnimal(currentAnimal);
        }
    }
    public void OnClick_BackToCooking()
    {
        if (animalAppearPanel != null)
            animalAppearPanel.SetActive(false);

        if (cookResultPanel != null)
            cookResultPanel.SetActive(false);

        if (cookingMainPanel != null)
            cookingMainPanel.SetActive(true);
    }
}
