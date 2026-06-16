using UnityEngine;
using TMPro;

public class StallNavigator : MonoBehaviour
{
    [Header("Stands")]
    public StallGrid[] stalls;

    [Header("UI")]
    public TextMeshProUGUI stallNameText;

    private int currentIndex = 0;

    void Start()
    {
        ShowStall(0);
    }

    public void GoLeft()
    {
        if (currentIndex > 0)
            ShowStall(currentIndex - 1);

            Debug.Log($"[Nav] GoLeft appelé, currentIndex = {currentIndex}");
    if (currentIndex > 0)
        ShowStall(currentIndex - 1);
    }

    public void GoRight()
    {
        if (currentIndex < stalls.Length - 1)
            ShowStall(currentIndex + 1);

             Debug.Log($"[Nav] GoRight appelé, currentIndex = {currentIndex}");
    if (currentIndex < stalls.Length - 1)
        ShowStall(currentIndex + 1);
    }

    void ShowStall(int index)
    {
        for (int i = 0; i < stalls.Length; i++)
        {
            if (stalls[i] != null)
            {
                if (i == index) stalls[i].Show();
                else stalls[i].Hide();
            }
        }
        currentIndex = index;

        if (stallNameText != null)
            stallNameText.text = $"Stand {currentIndex + 1} / {stalls.Length}";
    }
}