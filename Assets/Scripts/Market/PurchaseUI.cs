using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PurchaseUI : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI priceText;
    public TextMeshProUGUI resultText;
    public Button buyButton;
    public TextMeshProUGUI buyButtonText;
    public Button negotiateButton;
    public Button passButton;
    public Button cancelButton;

    [Header("Paramètres négociation")]
    public float[] palierPourcentages = { 0.9f, 0.7f, 0.5f, 0.3f, 0.1f };
    public int[] deSeuilPaliers = { 3, 4, 5, 6, 18 };

    private ItemData currentItem;
private ItemInstance currentInstance;
    private float basePrice;
    private float currentPrice;
    private float proposedPrice;
    private int currentPalier = 0;
    private bool isNegotiating = false;
    private bool dealAccepted = false;
    private float acceptedPrice = 0f;

    private float resultTimer = 0f;
    private float resultDuration = 2f;

    void Update()
    {
        if (resultTimer > 0f)
        {
            resultTimer -= Time.deltaTime;
            if (resultTimer <= 0f)
                resultText.gameObject.SetActive(false);
        }
    }

 public void SetupItem(ItemData data, ItemInstance instance)
{
        currentItem = data;
        currentInstance = instance;
        basePrice = data.basePrice;
        currentPrice = basePrice;
        proposedPrice = basePrice;
        currentPalier = 0;
        isNegotiating = false;
        dealAccepted = false;
        acceptedPrice = 0f;

        resultText.gameObject.SetActive(false);
        cancelButton.gameObject.SetActive(false);

        RefreshUI();
    }

    void RefreshUI()
    {
        priceText.text = $"Prix demandé : {currentPrice}€";

        if (GameManager.Instance != null)
            buyButton.interactable = GameManager.Instance.money >= currentPrice;
        else
            buyButton.interactable = true;

        // Label du bouton acheter
        if (dealAccepted)
        {
            buyButtonText.text = $"Acheter {acceptedPrice}€";
            buyButton.interactable = false;
        }
        else if (isNegotiating)
        {
            buyButtonText.text = $"Proposer {proposedPrice}€";
        }
        else
        {
            buyButtonText.text = $"Acheter {currentPrice}€";
        }

        // Négocier grisé si palier max atteint ou deal accepté
        negotiateButton.interactable = !dealAccepted &&
            currentPalier < palierPourcentages.Length;

        // Annuler visible seulement en négociation
        cancelButton.gameObject.SetActive(isNegotiating && !dealAccepted);
    }

    public void OnBuy()
    {
        float priceToPay = dealAccepted ? acceptedPrice : currentPrice;

        if (GameManager.Instance != null)
            GameManager.Instance.money -= priceToPay;

        TagManager.Instance?.AddToInventory(currentItem);

        if (currentInstance != null)
{
    currentInstance.state = ItemState.InInventory;
    InspectionMode.Instance?.ExitInspection(true);
}
        ShowResult($"✓ Acheté pour {priceToPay}€ !", Color.green);
        Invoke(nameof(ReturnToMarket), 1.5f);
    }

    public void OnNegotiate()
    {
        if (dealAccepted) return;
        if (currentPalier >= palierPourcentages.Length) return;

        // Calcule le prix proposé au palier actuel
        proposedPrice = Mathf.Max(1f,
            Mathf.RoundToInt(basePrice * palierPourcentages[currentPalier]));

        isNegotiating = true;
        currentPalier++;

        // Affiche la proposition en rouge
        resultText.gameObject.SetActive(true);
        resultText.text = $"Proposer {proposedPrice}€ ?";
        resultText.color = Color.red;

        RefreshUI();
    }

    public void OnPropose()
    {
        if (!isNegotiating) return;

        int seuil = deSeuilPaliers[currentPalier];
        int roll;
        bool success;

        if (currentPalier == 4)
        {
            roll = Random.Range(1, 7) + Random.Range(1, 7) + Random.Range(1, 7);
            success = roll >= seuil;
            Debug.Log($"[Négo] 3d6 = {roll} / besoin {seuil}");
        }
        else
        {
            roll = Random.Range(1, 7);
            success = roll >= seuil;
            Debug.Log($"[Négo] 1d6 = {roll} / besoin {seuil}");
        }

        if (success)
        {
            acceptedPrice = proposedPrice;
            dealAccepted = true;
            isNegotiating = false;
            currentPrice = acceptedPrice;

            ShowResult($"✓ Il accepte... {acceptedPrice}€ !", Color.green);

            // Seul Passer disponible — Passer devient "Acheter X€"
            buyButton.interactable = false;
            negotiateButton.interactable = false;
            cancelButton.gameObject.SetActive(false);
            passButton.GetComponentInChildren<TextMeshProUGUI>().text =
                $"Acheter {acceptedPrice}€";
        }
        else
        {
            bool destroyItem = currentPalier >= 3;
            isNegotiating = false;

           if (destroyItem)
{
    ShowResult("✗ Il vous tourne le dos.", Color.red);
    if (currentInstance != null)
        currentInstance.state = ItemState.Unavailable;
    Invoke(nameof(ReturnToMarket), 1.5f);
}
            else
            {
                ShowResult("✗ Il secoue la tête.", Color.red);
                cancelButton.gameObject.SetActive(false);
                RefreshUI();
            }
        }
    }

    public void OnPass()
    {
        if (dealAccepted)
        {
            // Passer devient "Acheter X€" après accord
            if (GameManager.Instance != null)
                GameManager.Instance.money -= acceptedPrice;

            TagManager.Instance?.AddToInventory(currentItem);

            if (currentInstance != null)
    currentInstance.state = ItemState.InInventory;

            ShowResult($"✓ Acheté pour {acceptedPrice}€ !", Color.green);
            Invoke(nameof(ReturnToMarket), 1.5f);
        }
        else
        {
            ReturnToMarket();
        }
    }

    public void OnCancel()
    {
        isNegotiating = false;
        proposedPrice = currentPrice;
        resultText.gameObject.SetActive(false);
        cancelButton.gameObject.SetActive(false);
        RefreshUI();
    }

    void ShowResult(string message, Color color)
    {
        resultText.gameObject.SetActive(true);
        resultText.text = message;
        resultText.color = color;
        resultTimer = resultDuration;
    }

  void ReturnToMarket()
{
    InspectionMode.Instance?.ExitInspection(false);
}
}