using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AutumnPuzzleManager : MonoBehaviour
{
    [Header("Reward Settings")]
    [Tooltip("가을 퍼즐에서 줄 수 있는 레시피 후보들")]
    public RecipeData[] possibleRecipes;

    [Tooltip("가을 퍼즐에서 줄 수 있는 재료 후보들")]
    public IngredientData[] possibleIngredients;

    [Tooltip("난이도 0 기준 보너스 포인트")]
    public int baseBonusPoint = 50;

    [Tooltip("난이도 1 증가당 추가 보너스 포인트")]
    public int bonusPointPerDifficulty = 50;

    [Tooltip("난이도 0 기준 최소 재료 개수")]
    public int minIngredientCount = 1;

    [Tooltip("난이도 1 증가당 추가 재료 개수")]
    public int ingredientCountPerDifficulty = 1;

    [Header("Board Settings")]
    [Tooltip("난이도 0 기준 보드 한 변의 길이 (첫 판은 3x3)")]
    public int baseBoardSize = 3;

    [Tooltip("난이도 0 기준 정답 패턴 길이")]
    public int basePatternLength = 3;

    [Tooltip("난이도 0 기준 기억 시간(초)")]
    public float baseMemorizeTime = 2f;

    [Tooltip("난이도 1 증가당 기억 시간 감소량")]
    public float memorizeTimeDecreasePerLevel = 0.2f;

    [Tooltip("타일 사이 간격")]
    public float tileSpacing = 5f;

    [Header("References")]
    public RectTransform puzzleArea;
    public GameObject cardPrefab;
    public TextMeshProUGUI infoText;
    public TextMeshProUGUI targetPatternText;

    [Header("Pattern Names")]
    [Tooltip("patternSprites와 인덱스를 맞춰서 사용할 패턴 이름들 (예: \"Leaf\", \"Acorn\" ...)")]
    public string[] patternNames;

    [Header("Sprites")]
    [Tooltip("카드 앞면으로 사용할 패턴 스프라이트들 (나뭇잎, 도토리 등)")]
    public Sprite[] patternSprites;

    [Tooltip("카드 뒷면 스프라이트")]
    public Sprite cardBackSprite;

    [Header("UI")]
    public GameObject clearPopup;
    public ClearPopupUI clearPopupUI;

    [Header("Difficulty Settings")]
    [Tooltip("현재 난이도(스테이지) 레벨 (0부터 시작)")]
    public int difficultyLevel = 0;

    private int boardSize;
    private int patternLength;
    private float memorizeTime;

    private bool isFinished = false;
    private bool isInputPhase = false;

    private class Card
    {
        public int x;
        public int y;
        public int spriteIndex;
        public GameObject go;
        public Button button;
        public Image image;
    }

    private Card[,] cards;

    private List<int> answerSpriteSequence = new List<int>();
    private int currentAnswerIndex = 0;

    private RecipeData lastRewardedRecipe;
    private List<RewardedIngredient> lastRewardedIngredients = new List<RewardedIngredient>();

    private void Start()
    {
        SetupDifficulty();
        InitBoard();
    }

    private void SetupDifficulty()
    {
        boardSize = Mathf.Max(3, baseBoardSize + difficultyLevel);

        int maxPattern = boardSize * boardSize;
        patternLength = Mathf.Clamp(basePatternLength + difficultyLevel, 1, maxPattern);

        memorizeTime = Mathf.Max(
            0.5f,
            baseMemorizeTime - difficultyLevel * memorizeTimeDecreasePerLevel
        );

        isFinished = false;
        isInputPhase = false;
        currentAnswerIndex = 0;

        UpdateInfoText();
    }

    private void UpdateInfoText()
    {
        if (infoText != null)
        {
            infoText.text =
                $"Stage: {difficultyLevel + 1}   Size: {boardSize}x{boardSize}   Pattern: {patternLength}";
        }
    }

    private void InitBoard()
    {
        isFinished = false;
        isInputPhase = false;
        currentAnswerIndex = 0;
        answerSpriteSequence.Clear();

        if (clearPopup != null)
        {
            clearPopup.SetActive(false);
        }

        if (puzzleArea != null)
        {
            for (int i = puzzleArea.childCount - 1; i >= 0; i--)
            {
                Destroy(puzzleArea.GetChild(i).gameObject);
            }
        }

        if (targetPatternText != null)
        {
            targetPatternText.text = "";
        }

        if (puzzleArea == null || cardPrefab == null || patternSprites == null || patternSprites.Length == 0)
        {
            return;
        }

        cards = new Card[boardSize, boardSize];

        float areaWidth = puzzleArea.rect.width;
        float areaHeight = puzzleArea.rect.height;

        float tileSizeX = (areaWidth - tileSpacing * (boardSize - 1)) / boardSize;
        float tileSizeY = (areaHeight - tileSpacing * (boardSize - 1)) / boardSize;
        float tileSize = Mathf.Min(tileSizeX, tileSizeY);

        float startX = -areaWidth / 2f + tileSize / 2f;
        float startY = areaHeight / 2f - tileSize / 2f;

        for (int y = 0; y < boardSize; y++)
        {
            for (int x = 0; x < boardSize; x++)
            {
                GameObject go = Instantiate(cardPrefab, puzzleArea);
                RectTransform rt = go.GetComponent<RectTransform>();
                Image img = go.GetComponent<Image>();
                Button btn = go.GetComponent<Button>();

                if (rt != null)
                {
                    rt.sizeDelta = new Vector2(tileSize, tileSize);

                    float posX = startX + x * (tileSize + tileSpacing);
                    float posY = startY - y * (tileSize + tileSpacing);
                    rt.anchoredPosition = new Vector2(posX, posY);
                }

                int spriteIndex = Random.Range(0, patternSprites.Length);

                if (img != null)
                {
                    img.sprite = patternSprites[spriteIndex];
                }

                Card card = new Card
                {
                    x = x,
                    y = y,
                    spriteIndex = spriteIndex,
                    go = go,
                    button = btn,
                    image = img
                };

                if (btn != null)
                {
                    int cx = x;
                    int cy = y;
                    btn.onClick.AddListener(() => OnCardClicked(cx, cy));

                    btn.interactable = false;
                }

                cards[y, x] = card;
            }
        }

        GenerateAnswerSequence();
        ShowTargetPatternUI();

        StartCoroutine(GameFlowCoroutine());
    }

    private void GenerateAnswerSequence()
    {
        answerSpriteSequence.Clear();

        List<Card> allCards = new List<Card>();
        for (int y = 0; y < boardSize; y++)
        {
            for (int x = 0; x < boardSize; x++)
            {
                if (cards[y, x] != null)
                    allCards.Add(cards[y, x]);
            }
        }

        if (allCards.Count == 0)
            return;

        for (int i = 0; i < patternLength; i++)
        {
            Card c = allCards[Random.Range(0, allCards.Count)];
            answerSpriteSequence.Add(c.spriteIndex);
        }
    }

    private void ShowTargetPatternUI()
    {
        if (targetPatternText == null)
            return;

        StringBuilder sb = new StringBuilder();
        sb.Append("Target: ");

        for (int i = 0; i < answerSpriteSequence.Count; i++)
        {
            int idx = answerSpriteSequence[i];

            string name = null;
            if (patternNames != null &&
                idx >= 0 && idx < patternNames.Length &&
                !string.IsNullOrEmpty(patternNames[idx]))
            {
                name = patternNames[idx];
            }
            else if (patternSprites != null &&
                     idx >= 0 && idx < patternSprites.Length &&
                     patternSprites[idx] != null)
            {
                name = patternSprites[idx].name;
            }
            else
            {
                name = "?";
            }

            sb.Append(name);

            if (i < answerSpriteSequence.Count - 1)
                sb.Append(" → ");
        }

        targetPatternText.text = sb.ToString();
    }

    private IEnumerator GameFlowCoroutine()
    {
        yield return new WaitForSeconds(memorizeTime);

        for (int y = 0; y < boardSize; y++)
        {
            for (int x = 0; x < boardSize; x++)
            {
                Card card = cards[y, x];
                if (card == null) continue;

                if (card.image != null && cardBackSprite != null)
                    card.image.sprite = cardBackSprite;

                if (card.button != null)
                    card.button.interactable = true;
            }
        }

        isInputPhase = true;
    }

    private void OnCardClicked(int x, int y)
    {
        if (!isInputPhase || isFinished)
            return;

        if (currentAnswerIndex < 0 || currentAnswerIndex >= answerSpriteSequence.Count)
            return;

        int expectedSpriteIndex = answerSpriteSequence[currentAnswerIndex];

        Card c = cards[y, x];
        if (c == null) return;

        if (c.spriteIndex == expectedSpriteIndex)
        {
            if (c.image != null && patternSprites != null &&
                c.spriteIndex >= 0 && c.spriteIndex < patternSprites.Length)
            {
                c.image.sprite = patternSprites[c.spriteIndex];
            }

            if (c.button != null)
                c.button.interactable = false;

            currentAnswerIndex++;

            if (currentAnswerIndex >= answerSpriteSequence.Count)
            {
                OnClear();
            }
        }
        else
        {
            StartCoroutine(HandleFail());
        }
    }

    private IEnumerator HandleFail()
    {
        isInputPhase = false;

        SetupDifficulty();
        InitBoard();
        yield break;
    }

    private void OnClear()
    {
        isFinished = true;
        isInputPhase = false;

        GiveRewards(difficultyLevel);

        if (clearPopupUI != null)
        {
            clearPopupUI.ShowRewards(lastRewardedRecipe, lastRewardedIngredients);
            clearPopupUI.SetupCallbacks(OnClick_Exit, OnClick_Continue);
        }

        if (clearPopup != null)
        {
            clearPopup.SetActive(true);
        }
        else
        {
            if (SeasonPuzzleController.Instance != null)
            {
                SeasonPuzzleController.Instance.OnPuzzleFinished();
            }
        }
    }

    private void GiveRewards(int difficulty)
    {
        if (GameContext.Instance == null)
            return;

        lastRewardedRecipe = null;
        lastRewardedIngredients.Clear();

        int bonus = baseBonusPoint + bonusPointPerDifficulty * difficulty;
        GameContext.Instance.bonusPoint += bonus;

        if (possibleRecipes != null && possibleRecipes.Length > 0)
        {
            var rewardedRecipe =
                SeasonRewardHelper.PickRecipe(SeasonType.Autumn, difficulty, possibleRecipes);

            if (rewardedRecipe != null)
            {
                lastRewardedRecipe = rewardedRecipe;
                GameContext.Instance.UnlockRecipe(rewardedRecipe);
            }
        }

        int totalIngredientCount = minIngredientCount + ingredientCountPerDifficulty * difficulty;

        if (possibleIngredients != null && possibleIngredients.Length > 0)
        {
            for (int i = 0; i < totalIngredientCount; i++)
            {
                var ing = SeasonRewardHelper.PickIngredient(SeasonType.Autumn, difficulty, possibleIngredients);
                if (ing == null) continue;

                GameContext.Instance.AddIngredient(ing, 1);

                var existing = lastRewardedIngredients.Find(x => x.ingredient == ing);
                if (existing == null)
                {
                    lastRewardedIngredients.Add(new RewardedIngredient
                    {
                        ingredient = ing,
                        amount = 1
                    });
                }
                else
                {
                    existing.amount++;
                }
            }
        }
    }

    public void OnClick_Exit()
    {
        if (clearPopup != null)
        {
            clearPopup.SetActive(false);
        }

        if (SeasonPuzzleController.Instance != null)
        {
            SeasonPuzzleController.Instance.OnPuzzleFinished();
        }
    }

    public void OnClick_Continue()
    {
        if (clearPopup != null)
        {
            clearPopup.SetActive(false);
        }

        difficultyLevel++;
        SetupDifficulty();
        InitBoard();
    }
}
