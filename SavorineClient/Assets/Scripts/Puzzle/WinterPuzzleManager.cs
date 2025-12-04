using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WinterPuzzleManager : MonoBehaviour
{
    [Header("Reward Settings")]
    [Tooltip("겨울 퍼즐에서 줄 수 있는 레시피 후보들")]
    public RecipeData[] possibleRecipes;

    [Tooltip("겨울 퍼즐에서 줄 수 있는 재료 후보들")]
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
    [Tooltip("난이도 0 기준 보드 한 변 길이")]
    public int baseBoardSize = 5;

    [Tooltip("난이도별 벽 밀도 계수 (0~1 사이 권장)")]
    [Range(0f, 1f)] public float baseWallDensity = 0.2f;
    [Range(0f, 1f)] public float wallDensityIncreasePerLevel = 0.05f;

    [Tooltip("타일 사이 간격")]
    public float tileSpacing = 5f;

    [Header("References")]
    public RectTransform puzzleArea;
    public GameObject tilePrefab;
    public TextMeshProUGUI infoText;

    [Header("Sprites")]
    public Sprite floorSprite;
    public Sprite wallSprite;
    public Sprite goalSprite;
    public Sprite playerSprite;

    [Header("UI")]
    public GameObject clearPopup;
    public ClearPopupUI clearPopupUI;

    [Header("Difficulty Settings")]
    [Tooltip("현재 난이도(스테이지) 레벨 (0부터 시작)")]
    public int difficultyLevel = 0;

    private int boardSize;
    private float wallDensity;
    private bool isFinished = false;

    private enum CellType
    {
        Floor,
        Wall,
        Goal
    }

    private class Cell
    {
        public int x;
        public int y;
        public CellType type;
        public GameObject go;
        public Image image;
    }

    private Cell[,] cells;

    private int playerX;
    private int playerY;

    private RecipeData lastRewardedRecipe;
    private List<RewardedIngredient> lastRewardedIngredients = new List<RewardedIngredient>();

    private readonly int[] dx = { 0, 1, 0, -1 };
    private readonly int[] dy = { -1, 0, 1, 0 };

    private void Start()
    {
        SetupDifficulty();
        InitBoard();
    }

    private void SetupDifficulty()
    {
        isFinished = false;

        boardSize = Mathf.Max(3, baseBoardSize + difficultyLevel);

        wallDensity = Mathf.Clamp(
            baseWallDensity + wallDensityIncreasePerLevel * difficultyLevel,
            0f, 0.7f
        );

        UpdateInfoText();
    }

    private void UpdateInfoText()
    {
        if (infoText != null)
        {
            infoText.text =
                $"Stage: {difficultyLevel + 1}   Size: {boardSize}x{boardSize}";
        }
    }

    private void InitBoard()
    {
        isFinished = false;

        if (clearPopup != null)
            clearPopup.SetActive(false);

        if (puzzleArea != null)
        {
            for (int i = puzzleArea.childCount - 1; i >= 0; i--)
                Destroy(puzzleArea.GetChild(i).gameObject);
        }

        cells = new Cell[boardSize, boardSize];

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
                GameObject go = Instantiate(tilePrefab, puzzleArea);
                RectTransform rt = go.GetComponent<RectTransform>();
                Image img = go.GetComponent<Image>();

                if (rt != null)
                {
                    rt.sizeDelta = new Vector2(tileSize, tileSize);
                    float posX = startX + x * (tileSize + tileSpacing);
                    float posY = startY - y * (tileSize + tileSpacing);
                    rt.anchoredPosition = new Vector2(posX, posY);
                }

                Cell cell = new Cell
                {
                    x = x,
                    y = y,
                    type = CellType.Floor,
                    go = go,
                    image = img
                };

                cells[y, x] = cell;
            }
        }

        playerX = 0;
        playerY = 0;

        int goalX = boardSize - 1;
        int goalY = boardSize - 1;
        cells[goalY, goalX].type = CellType.Goal;

        ApplyAllCellSprites();

        GenerateWalls(goalX, goalY);

        int maxTry = 10;
        int tries = 0;
        while (!CheckSolvable(playerX, playerY, goalX, goalY) && tries < maxTry)
        {
            tries++;

            for (int y = 0; y < boardSize; y++)
            {
                for (int x = 0; x < boardSize; x++)
                {
                    if (!(x == playerX && y == playerY) && !(x == goalX && y == goalY))
                    {
                        cells[y, x].type = CellType.Floor;
                    }
                }
            }

            GenerateWalls(goalX, goalY);
        }

        ApplyAllCellSprites();
    }
    private void GenerateWalls(int goalX, int goalY)
    {
        System.Random rand = new System.Random();

        for (int y = 0; y < boardSize; y++)
        {
            for (int x = 0; x < boardSize; x++)
            {
                if (x == playerX && y == playerY) continue;
                if (x == goalX && y == goalY) continue;

                if (rand.NextDouble() < wallDensity)
                {
                    cells[y, x].type = CellType.Wall;
                }
                else
                {
                    cells[y, x].type = CellType.Floor;
                }
            }
        }
    }

    private void ApplyAllCellSprites()
    {
        for (int y = 0; y < boardSize; y++)
        {
            for (int x = 0; x < boardSize; x++)
            {
                ApplySpriteToCell(x, y);
            }
        }
    }

    private void ApplySpriteToCell(int x, int y)
    {
        Cell cell = cells[y, x];
        if (cell == null || cell.image == null) return;

        if (x == playerX && y == playerY)
        {
            if (playerSprite != null)
                cell.image.sprite = playerSprite;
            return;
        }

        switch (cell.type)
        {
            case CellType.Floor:
                if (floorSprite != null)
                    cell.image.sprite = floorSprite;
                break;
            case CellType.Wall:
                if (wallSprite != null)
                    cell.image.sprite = wallSprite;
                break;
            case CellType.Goal:
                if (goalSprite != null)
                    cell.image.sprite = goalSprite;
                break;
        }
    }


    public void OnClick_MoveUp()
    {
        TryMove(0);
    }

    public void OnClick_MoveRight()
    {
        TryMove(1);
    }

    public void OnClick_MoveDown()
    {
        TryMove(2);
    }

    public void OnClick_MoveLeft()
    {
        TryMove(3);
    }

    private void TryMove(int dir)
    {
        if (isFinished) return;

        int tx = playerX + dx[dir];
        int ty = playerY + dy[dir];

        if (tx < 0 || tx >= boardSize || ty < 0 || ty >= boardSize)
            return;

        if (cells[ty, tx].type == CellType.Wall)
            return;

        int oldX = playerX;
        int oldY = playerY;

        playerX = tx;
        playerY = ty;

        ApplySpriteToCell(oldX, oldY);

        ApplySpriteToCell(playerX, playerY);

        if (cells[playerY, playerX].type == CellType.Goal)
        {
            OnClear();
        }
    }


    private bool CheckSolvable(int startX, int startY, int goalX, int goalY)
    {
        bool[,] visited = new bool[boardSize, boardSize];
        Queue<(int x, int y)> q = new Queue<(int x, int y)>();

        visited[startY, startX] = true;
        q.Enqueue((startX, startY));

        while (q.Count > 0)
        {
            var current = q.Dequeue();
            int cx = current.x;
            int cy = current.y;

            if (cx == goalX && cy == goalY)
                return true;

            for (int dir = 0; dir < 4; dir++)
            {
                int nx = cx + dx[dir];
                int ny = cy + dy[dir];

                if (nx < 0 || nx >= boardSize || ny < 0 || ny >= boardSize)
                    continue;

                if (cells[ny, nx].type == CellType.Wall)
                    continue;

                if (!visited[ny, nx])
                {
                    visited[ny, nx] = true;
                    q.Enqueue((nx, ny));
                }
            }
        }

        return false;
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
                SeasonPuzzleController.Instance.OnPuzzleFinished();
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
                SeasonRewardHelper.PickRecipe(SeasonType.Winter, difficulty, possibleRecipes);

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
                var ing = SeasonRewardHelper.PickIngredient(SeasonType.Winter, difficulty, possibleIngredients);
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
            clearPopup.SetActive(false);

        if (SeasonPuzzleController.Instance != null)
            SeasonPuzzleController.Instance.OnPuzzleFinished();
    }

    public void OnClick_Continue()
    {
        if (clearPopup != null)
            clearPopup.SetActive(false);

        difficultyLevel++;
        SetupDifficulty();
        InitBoard();
    }
}
