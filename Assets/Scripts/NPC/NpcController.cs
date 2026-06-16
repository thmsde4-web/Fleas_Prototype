using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NpcController : MonoBehaviour
{
    [Header("Données")]
    public ItemRequest request;

    [Header("UI")]
    public TextMeshProUGUI dialogueText;
    public TextMeshProUGUI resultText;
    public GameObject btnGoToMarket;

    private bool missionComplete = false;

    void Start()
    {
        resultText.gameObject.SetActive(false);

        // Vérifie si on revient du marché
        if (GameManager.Instance.returningFromMarket)
            ShowResult();
        else
            ShowIntro();
    }

    void ShowIntro()
    {
        // Donne le budget au joueur
        GameManager.Instance.money = request.budget;
        GameManager.Instance.returningFromMarket = false;

        // Affiche la demande
        dialogueText.text = request.dialogueLine;
        btnGoToMarket.SetActive(true);

        // Enregistre la demande dans le TagManager
        TagManager.Instance.activeRequest = request;
        TagManager.Instance.ClearInventory();
    }

    void ShowResult()
    {
        btnGoToMarket.SetActive(false);
        bool success = TagManager.Instance.CheckRequest();

        if (success)
        {
            dialogueText.text = request.requesterName + " sourit chaleureusement.";
            resultText.gameObject.SetActive(true);
            resultText.text = "✓ Merci mon grand, voilà tes " + request.budget + "€ !";
            resultText.color = new Color(0.2f, 0.7f, 0.2f);
            GameManager.Instance.money += request.budget;
        }
        else
        {
            dialogueText.text = request.requesterName + " plisse les yeux.";
            resultText.gameObject.SetActive(true);
            resultText.text = "✗ C'est pas tout à fait ce que j'attendais...";
            resultText.color = new Color(0.8f, 0.2f, 0.2f);
        }
    }

    public void OnGoToMarket()
    {
        GameManager.Instance.returningFromMarket = false;
        GameManager.Instance.GoToScene("MarketScene");
    }
}