using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SpringPuzzleManager : MonoBehaviour
{
    [Header("Reward Settings")]
    public RecipeData[] possibleRecipes;
    public IngredientData[] possibleIngredients;

    public int baseBonusPoint = 50;
    public int bonusPointPerDifficulty = 50;

    public int minIngredientCount = 1;
    public int ingredientCountPerDifficulty = 1;

    [Header("Board Settings")]
    [Tooltip("난이도 0 기준 보드 한 변의 길이 (예: 5면 5x5부터 시작)")]
    public int baseBoardSize = 5;

    [Tooltip("사용할 타일 종류 개수 (tileSprites에서 앞 N개 사용)")]
    public int colorCount = 5;

    [Tooltip("타일 사이 간격")]
    public float tileSpacing = 5f;

    [Header("Sprites")]
    [Tooltip("봄 퍼즐 타일로 사용할 스프라이트들 (예: 꽃, 나뭇잎 등)")]
    public Sprite[] tileSprites;

    [Header("References")]
    public RectTransform puzzleArea;
    public GameObject tilePrefab;
    public TextMeshProUGUI scoreText;

    [Header("UI")]
    public GameObject clearPopup;
    public ClearPopupUI clearPopupUI;

    [Header("Difficulty Settings")]
    [Tooltip("현재 난이도 레벨 (0부터 시작)")]
    public int difficultyLevel = 0;

    [Tooltip("난이도 0 기준 최소 그룹 크기 (기본 2)")]
    public int baseMinGroupSize = 2;

    [Tooltip("난이도 0 기준 목표 점수")]
    public int baseTargetScore = 100;

    [Tooltip("난이도 1 오를 때마다 목표 점수 증가량")]
    public int targetScoreStep = 50;

    [Tooltip("그룹 크기 * groupScoreFactor 만큼 점수")]
    public int groupScoreFactor = 10;

    private RecipeData lastRewardedRecipe;
    private List<RewardedIngredient> lastRewardedIngredients = new List<RewardedIngredient>();

    private int currentMinGroupSize;
    private int currentTargetScore;
    private int boardSize;

    private int score = 0;
    private bool isFinished = false;

    private GameObject[,] tiles;
    private int[,] colors;

    private void Start()
    {
        SetupDifficulty();
        InitBoard();
        UpdateScoreText();
    }

    private void SetupDifficulty()
    {
        boardSize = Mathf.Max(3, baseBoardSize + difficultyLevel);

        currentMinGroupSize = baseMinGroupSize + difficultyLevel;

        currentTargetScore = baseTargetScore + difficultyLevel * targetScoreStep;
    }

    private void InitBoard()
    {
        isFinished = false;
        score = 0;
        UpdateScoreText();

        if (clearPopup != null)
        {
            clearPopup.SetActive(false);
        }

        if (puzzleArea == null || tilePrefab == null || tileSprites == null || tileSprites.Length == 0)
        {
            Debug.LogWarning("[SpringPuzzleManager] puzzleArea / tilePrefab / tileSprites 설정을 확인하세요.");
            return;
        }

        tiles = new GameObject[boardSize, boardSize];
        colors = new int[boardSize, boardSize];

        foreach (Transform child in puzzleArea)
        {
            Destroy(child.gameObject);
        }

        float areaWidth = puzzleArea.rect.width;
        float areaHeight = puzzleArea.rect.height;

        float tileSizeX = (areaWidth - tileSpacing * (boardSize - 1)) / boardSize;
        float tileSizeY = (areaHeight - tileSpacing * (boardSize - 1)) / boardSize;
        float tileSize = Mathf.Min(tileSizeX, tileSizeY);

        float startX = -areaWidth / 2f + tileSize / 2f;
        float startY = -areaHeight / 2f + tileSize / 2f;

        int maxTypeCount = Mathf.Min(colorCount, tileSprites.Length);

        for (int y = 0; y < boardSize; y++)
        {
            for (int x = 0; x < boardSize; x++)
            {
                Vector2 pos = new Vector2(
                    startX + x * (tileSize + tileSpacing),
                    startY + y * (tileSize + tileSpacing)
                );

                GameObject tileObj = Instantiate(tilePrefab, puzzleArea);
                RectTransform rt = tileObj.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(tileSize, tileSize);
                rt.anchoredPosition = pos;

                int spriteIndex = Random.Range(0, maxTypeCount);
                colors[y, x] = spriteIndex;

                var image = tileObj.GetComponent<Image>();
                if (image != null)
                {
                    image.sprite = tileSprites[spriteIndex];
                    image.color = Color.white;
                }

                var button = tileObj.GetComponent<Button>();
                if (button != null)
                {
                    int cx = x;
                    int cy = y;
                    button.onClick.AddListener(() => OnTileClicked(cx, cy));
                }

                tiles[y, x] = tileObj;
            }
        }
    }

    private void OnTileClicked(int x, int y)
    {
        if (isFinished) return;

        if (colors[y, x] < 0) return;

        int colorIndex = colors[y, x];

        List<Vector2Int> group = FindConnectedGroup(x, y, colorIndex);

        if (group.Count < 2)
            return;

        if (group.Count < currentMinGroupSize)
        {
            return;
        }

        int gained = group.Count * groupScoreFactor;
        score += gained;
        UpdateScoreText();

        DisableGroup(group);

        if (score >= currentTargetScore)
        {
            OnClear();
        }

    }

    private List<Vector2Int> FindConnectedGroup(int startX, int startY, int colorIndex)
    {
        List<Vector2Int> result = new List<Vector2Int>();
        bool[,] visited = new bool[boardSize, boardSize];

        Queue<Vector2Int> q = new Queue<Vector2Int>();
        q.Enqueue(new Vector2Int(startX, startY));
        visited[startY, startX] = true;

        int[] dx = { 1, -1, 0, 0 };
        int[] dy = { 0, 0, 1, -1 };

        while (q.Count > 0)
        {
            Vector2Int current = q.Dequeue();
            result.Add(current);

            for (int i = 0; i < 4; i++)
            {
                int nx = current.x + dx[i];
                int ny = current.y + dy[i];

                if (nx < 0 || nx >= boardSize || ny < 0 || ny >= boardSize)
                    continue;

                if (visited[ny, nx])
                    continue;

                if (colors[ny, nx] == colorIndex)
                {
                    visited[ny, nx] = true;
                    q.Enqueue(new Vector2Int(nx, ny));
                }
            }
        }

        return result;
    }

    private void DisableGroup(List<Vector2Int> group)
    {
        foreach (var cell in group)
        {
            int x = cell.x;
            int y = cell.y;

            colors[y, x] = -1;

            var tile = tiles[y, x];
            if (tile == null) continue;

            var image = tile.GetComponent<Image>();
            if (image != null)
            {
                image.color = Color.black;
            }

            var button = tile.GetComponent<Button>();
            if (button != null)
            {
                button.interactable = false;
            }
        }
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text =
                $"Score: {score} / {currentTargetScore} (Min Group: {currentMinGroupSize}, Size: {boardSize}x{boardSize})";
        }
    }

    private void OnClear()
    {
        isFinished = true;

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
                SeasonRewardHelper.PickRecipe(SeasonType.Spring, difficulty, possibleRecipes);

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
                var ing = SeasonRewardHelper.PickIngredient(SeasonType.Spring, difficulty, possibleIngredients);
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
