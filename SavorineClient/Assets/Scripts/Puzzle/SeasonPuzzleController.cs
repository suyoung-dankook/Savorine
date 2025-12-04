using UnityEngine;

public enum SeasonType
{
    Spring,
    Summer,
    Autumn,
    Winter
}

public class SeasonPuzzleController : MonoBehaviour
{
    public static SeasonPuzzleController Instance { get; private set; }

    [Header("Season Panels")]
    public GameObject springPanel;
    public GameObject summerPanel;
    public GameObject autumnPanel;
    public GameObject winterPanel;

    [Header("UI")]
    public GameObject seasonButtonGroup;

    private bool isPuzzleRunning = false;
    private SeasonType? currentSeason = null;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        HideAllSeasonPanels();
        if (seasonButtonGroup != null)
            seasonButtonGroup.SetActive(true);
    }

    private void HideAllSeasonPanels()
    {
        if (springPanel != null) springPanel.SetActive(false);
        if (summerPanel != null) summerPanel.SetActive(false);
        if (autumnPanel != null) autumnPanel.SetActive(false);
        if (winterPanel != null) winterPanel.SetActive(false);
    }


    public void StartSpringPuzzle()
    {
        StartSeasonPuzzle(SeasonType.Spring);
    }

    public void StartSummerPuzzle()
    {
        StartSeasonPuzzle(SeasonType.Summer);
    }

    public void StartAutumnPuzzle()
    {
        StartSeasonPuzzle(SeasonType.Autumn);
    }

    public void StartWinterPuzzle()
    {
        StartSeasonPuzzle(SeasonType.Winter);
    }

    private void StartSeasonPuzzle(SeasonType season)
    {
        if (isPuzzleRunning)
            return;

        isPuzzleRunning = true;
        currentSeason = season;

        if (seasonButtonGroup != null)
            seasonButtonGroup.SetActive(false);

        HideAllSeasonPanels();
        switch (season)
        {
            case SeasonType.Spring:
                if (springPanel != null) springPanel.SetActive(true);
                break;
            case SeasonType.Summer:
                if (summerPanel != null) summerPanel.SetActive(true);
                break;
            case SeasonType.Autumn:
                if (autumnPanel != null) autumnPanel.SetActive(true);
                break;
            case SeasonType.Winter:
                if (winterPanel != null) winterPanel.SetActive(true);
                break;
        }

    }

    public void ShowSummerPuzzle()
    {
        if (isPuzzleRunning) return;

        isPuzzleRunning = true;
        currentSeason = SeasonType.Summer;

        HideAllSeasonPanels();

        if (summerPanel != null)
            summerPanel.SetActive(true);

        if (seasonButtonGroup != null)
            seasonButtonGroup.SetActive(false);
    }


    public void OnPuzzleFinished()
    {
        isPuzzleRunning = false;
        currentSeason = null;

        HideAllSeasonPanels();

        if (seasonButtonGroup != null)
            seasonButtonGroup.SetActive(true);
    }
}
