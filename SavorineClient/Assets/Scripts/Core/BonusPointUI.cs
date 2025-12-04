using UnityEngine;
using TMPro;

public class BonusPointUI : MonoBehaviour
{
    public TextMeshProUGUI bonusText;

    private int lastValue = int.MinValue;

    private void Reset()
    {
        if (bonusText == null)
        {
            bonusText = GetComponent<TextMeshProUGUI>();
        }
    }

    private void Update()
    {
        if (bonusText == null)
            return;

        if (GameContext.Instance == null)
        {
            bonusText.text = "Bonus: 0";
            return;
        }

        int current = GameContext.Instance.bonusPoint;

        if (current != lastValue)
        {
            lastValue = current;
            bonusText.text = $"Bonus: {current}";
        }
    }
}
