using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using TMPro;
public class GameUi : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private TMP_Text coinText;

    [Header("Level Complete Panel")]
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private TMP_Text panelTitle;
    [SerializeField] private TMP_Text panelCoinsText;

    private void Awake()
    {
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);
    }

    public void UpdateCoinCount(int count)
    {
        if (coinText != null)
            coinText.text = count.ToString();
    }

    // public void UpdateGemCount(int count) { ... }

    public void ShowLevelComplete(int collected, int total)
    {
        if (levelCompletePanel == null) return;

        levelCompletePanel.SetActive(true);

        if (panelTitle != null)
            panelTitle.text = "LEVEL COMPLETE";

        if (panelCoinsText != null)
            panelCoinsText.text = $"COINS COLLECTED: {collected} / {total}";
    }


    public void HideLevelComplete()
    {
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);
    }
}
