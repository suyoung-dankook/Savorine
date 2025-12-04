using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum SummerTileShape
{
    Empty = 0,
    Straight = 1,
    Corner = 2,
    Start = 3,
    End = 4
}

public class SummerPuzzleManager : MonoBehaviour
{
    [Header("Reward Settings")]
    [Tooltip("여름 퍼즐에서 줄 수 있는 레시피 후보들")]
    public RecipeData[] possibleRecipes;

    [Tooltip("여름 퍼즐에서 줄 수 있는 재료 후보들")]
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
    [Tooltip("난이도 0일 때의 그리드 한 변 길이 (기본 3)")]
    public int baseBoardSize = 3;

    [Tooltip("타일 사이 간격")]
    public float tileSpacing = 5f;

    [Header("References")]
    public RectTransform puzzleArea;
    public GameObject tilePrefab;
    public TextMeshProUGUI infoText;

    [Header("Tile Sprites")]
    public Sprite straightSprite;
    public Sprite cornerSprite;
    public Sprite emptySprite;

    [Header("UI")]
    public GameObject clearPopup;
    public ClearPopupUI clearPopupUI;

    [Header("Difficulty Settings")]
    [Tooltip("현재 난이도(스테이지) 레벨 (0부터 시작)")]
    public int difficultyLevel = 0;

    private bool isFinished = false;
    private int moveCount = 0;
    private int boardSize = 3;

    private RecipeData lastRewardedRecipe;
    private List<RewardedIngredient> lastRewardedIngredients = new List<RewardedIngredient>();

    private class Tile
    {
        public int x;
        public int y;
        public SummerTileShape shape;
        public int rotation;
        public GameObject go;
        public Button button;
        public RectTransform rect;
        public Image image;
    }

    private Tile[,] tiles;

    private readonly int[] dx = { 0, 1, 0, -1 };
    private readonly int[] dy = { -1, 0, 1, 0 };

    private static readonly int[][] baseConnections = new int[][]
    {
        new int[] { },
        new int[] { 0, 2 },
        new int[] { 0, 1 },
        new int[] { 0, 2 },
        new int[] { 0, 2 }
    };

    private int startX = -1;
    private int startY = -1;
    private int endX = -1;
    private int endY = -1;

    private void Start()
    {
        SetupDifficulty();
        InitBoard();
    }

    private void SetupDifficulty()
    {
        isFinished = false;
        moveCount = 0;

        boardSize = Mathf.Max(3, baseBoardSize + difficultyLevel);

        UpdateInfoText();
    }

    private void UpdateInfoText()
    {
        if (infoText != null)
        {
            infoText.text =
                $"Stage: {difficultyLevel + 1}   Size: {boardSize}x{boardSize}   Moves: {moveCount}";
        }
    }

    private void InitBoard()
    {
        isFinished = false;
        moveCount = 0;
        UpdateInfoText();

        tiles = new Tile[boardSize, boardSize];

        if (puzzleArea != null)
        {
            for (int i = puzzleArea.childCount - 1; i >= 0; i--)
            {
                Destroy(puzzleArea.GetChild(i).gameObject);
            }
        }

        if (puzzleArea == null || tilePrefab == null)
        {
            return;
        }

        SummerTileShape[,] shapes = new SummerTileShape[boardSize, boardSize];
        int[,] rotations = new int[boardSize, boardSize];

        for (int y = 0; y < boardSize; y++)
        {
            for (int x = 0; x < boardSize; x++)
            {
                shapes[y, x] = SummerTileShape.Empty;
                rotations[y, x] = 0;
            }
        }

        List<Vector2Int> path = GenerateRandomPath(boardSize);
        int lastIndex = path.Count - 1;
        int last = boardSize - 1;

        startX = 0;
        startY = 0;
        endX = last;
        endY = last;

        for (int i = 0; i < path.Count; i++)
        {
            Vector2Int p = path[i];
            int x = p.x;
            int y = p.y;

            if (i == 0)
            {
                shapes[y, x] = SummerTileShape.Start;

                int outDir = GetDirection(path[i], path[i + 1]);
                rotations[y, x] = GetRotationForStraight(outDir);
            }
            else if (i == lastIndex)
            {
                shapes[y, x] = SummerTileShape.End;

                int inDir = GetDirection(path[i - 1], path[i]);
                rotations[y, x] = GetRotationForStraight(inDir);
            }
            else
            {
                int inDir = GetDirection(path[i - 1], path[i]);
                int outDir = GetDirection(path[i], path[i + 1]);

                if (inDir == outDir || OppositeDir(inDir) == outDir)
                {
                    shapes[y, x] = SummerTileShape.Straight;
                    rotations[y, x] = GetRotationForStraight(inDir);
                }
                else
                {
                    shapes[y, x] = SummerTileShape.Corner;
                    rotations[y, x] = GetRotationForCorner(inDir, outDir);
                }
            }
        }


        float areaWidth = puzzleArea.rect.width;
        float areaHeight = puzzleArea.rect.height;

        float tileSizeX = (areaWidth - tileSpacing * (boardSize - 1)) / boardSize;
        float tileSizeY = (areaHeight - tileSpacing * (boardSize - 1)) / boardSize;
        float tileSize = Mathf.Min(tileSizeX, tileSizeY);

        float startPosX = -areaWidth / 2f + tileSize / 2f;
        float startPosY = areaHeight / 2f - tileSize / 2f;

        for (int y = 0; y < boardSize; y++)
        {
            for (int x = 0; x < boardSize; x++)
            {
                GameObject go = Instantiate(tilePrefab, puzzleArea);
                RectTransform rect = go.GetComponent<RectTransform>();
                Button btn = go.GetComponent<Button>();
                Image img = go.GetComponent<Image>();

                if (rect != null)
                {
                    rect.sizeDelta = new Vector2(tileSize, tileSize);

                    float posX = startPosX + x * (tileSize + tileSpacing);
                    float posY = startPosY - y * (tileSize + tileSpacing);
                    rect.anchoredPosition = new Vector2(posX, posY);
                }

                Tile tile = new Tile
                {
                    x = x,
                    y = y,
                    shape = shapes[y, x],
                    rotation = rotations[y, x],
                    go = go,
                    button = btn,
                    rect = rect,
                    image = img
                };

                if (tile.shape == SummerTileShape.Straight ||
                    tile.shape == SummerTileShape.Corner)
                {
                    int randomRot = Random.Range(0, 4);
                    tile.rotation = (tile.rotation + randomRot) % 4;
                }

                ApplySpriteToTile(tile);

                if (tile.rect != null)
                {
                    tile.rect.localRotation = Quaternion.Euler(0f, 0f, -90f * tile.rotation);
                }

                if (tile.shape == SummerTileShape.Empty)
                {
                    if (tile.button != null) tile.button.interactable = false;
                    if (tile.image != null) tile.image.color = new Color(0f, 0f, 0f, 0.25f);
                }
                else
                {
                    if (tile.button != null)
                    {
                        int cx = x;
                        int cy = y;
                        tile.button.onClick.AddListener(() => OnTileClicked(cx, cy));
                    }
                }

                tiles[y, x] = tile;
            }
        }

        if (startX < 0 || endX < 0)
        {
        }
    }

    private List<Vector2Int> GenerateRandomPath(int size)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        int x = 0;
        int y = 0;
        int last = size - 1;

        path.Add(new Vector2Int(x, y));

        while (x != last || y != last)
        {
            List<int> options = new List<int>();
            if (x < last) options.Add(1);
            if (y < last) options.Add(2);

            int dir = options[Random.Range(0, options.Count)];

            if (dir == 1) x++;
            else if (dir == 2) y++;

            path.Add(new Vector2Int(x, y));
        }

        return path;
    }

    private int GetDirection(Vector2Int from, Vector2Int to)
    {
        if (to.x == from.x && to.y == from.y - 1) return 0;
        if (to.x == from.x + 1 && to.y == from.y) return 1;
        if (to.x == from.x && to.y == from.y + 1) return 2;
        if (to.x == from.x - 1 && to.y == from.y) return 3;

        return 0;
    }

    private int GetRotationForStraight(int dir)
    {
        if (dir == 0 || dir == 2) return 0;
        return 1;
    }

    private int GetRotationForCorner(int dirA, int dirB)
    {
        for (int rot = 0; rot < 4; rot++)
        {
            int d1 = (0 + rot) % 4;
            int d2 = (1 + rot) % 4;

            if ((d1 == dirA && d2 == dirB) || (d1 == dirB && d2 == dirA))
                return rot;
        }
        return 0;
    }

    private void ApplySpriteToTile(Tile tile)
    {
        if (tile == null || tile.image == null) return;

        switch (tile.shape)
        {
            case SummerTileShape.Straight:
            case SummerTileShape.Start:
            case SummerTileShape.End:
                if (straightSprite != null) tile.image.sprite = straightSprite;
                break;

            case SummerTileShape.Corner:
                if (cornerSprite != null) tile.image.sprite = cornerSprite;
                break;

            case SummerTileShape.Empty:
            default:
                if (emptySprite != null) tile.image.sprite = emptySprite;
                break;
        }
    }

    private void OnTileClicked(int x, int y)
    {
        if (isFinished) return;

        Tile tile = tiles[y, x];
        if (tile == null) return;

        if (tile.shape == SummerTileShape.Empty ||
            tile.shape == SummerTileShape.Start ||
            tile.shape == SummerTileShape.End)
            return;

        tile.rotation = (tile.rotation + 1) % 4;

        if (tile.rect != null)
        {
            tile.rect.localRotation = Quaternion.Euler(0f, 0f, -90f * tile.rotation);
        }

        moveCount++;
        UpdateInfoText();

        if (CheckSolved())
        {
            OnClear();
        }
    }

    private bool CheckSolved()
    {
        if (startX < 0 || endX < 0)
            return false;

        bool[,] visited = new bool[boardSize, boardSize];
        Queue<(int x, int y)> q = new Queue<(int x, int y)>();

        q.Enqueue((startX, startY));
        visited[startY, startX] = true;

        while (q.Count > 0)
        {
            var current = q.Dequeue();
            int cx = current.x;
            int cy = current.y;

            if (cx == endX && cy == endY)
            {
                return true;
            }

            for (int dir = 0; dir < 4; dir++)
            {
                int nx = cx + dx[dir];
                int ny = cy + dy[dir];

                if (nx < 0 || nx >= boardSize || ny < 0 || ny >= boardSize)
                    continue;

                if (visited[ny, nx]) continue;

                Tile fromTile = tiles[cy, cx];
                Tile toTile = tiles[ny, nx];

                if (fromTile == null || toTile == null) continue;

                if (HasConnection(fromTile, dir) && HasConnection(toTile, OppositeDir(dir)))
                {
                    visited[ny, nx] = true;
                    q.Enqueue((nx, ny));
                }
            }
        }

        return false;
    }

    private int OppositeDir(int dir)
    {
        return (dir + 2) % 4;
    }

    private bool HasConnection(Tile tile, int dir)
    {
        if (tile == null) return false;
        if (tile.shape == SummerTileShape.Empty) return false;

        int shapeIndex = (int)tile.shape;
        if (shapeIndex < 0 || shapeIndex >= baseConnections.Length)
            return false;

        int[] baseDirs = baseConnections[shapeIndex];
        int rot = tile.rotation;

        foreach (int baseDir in baseDirs)
        {
            int rotatedDir = (baseDir + rot) % 4;
            if (rotatedDir == dir)
                return true;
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
                SeasonRewardHelper.PickRecipe(SeasonType.Summer, difficulty, possibleRecipes);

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
                var ing = SeasonRewardHelper.PickIngredient(SeasonType.Summer, difficulty, possibleIngredients);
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
