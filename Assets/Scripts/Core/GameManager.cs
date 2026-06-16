using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Ressources joueur")]
    public float money = 20f;

    [Header("Debug")]
    public bool showDebugUI = true;

    [Header("Navigation")]
public bool returningFromMarket = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void GoToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    void OnGUI()
    {
        if (!showDebugUI) return;
        GUI.Label(new Rect(10, 10, 200, 25), $"Argent : {money:F2} €");
    }
}