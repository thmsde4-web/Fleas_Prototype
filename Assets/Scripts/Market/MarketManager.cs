using UnityEngine;

public class MarketManager : MonoBehaviour
{
    public void ReturnToNpc()
    {
        GameManager.Instance.returningFromMarket = true;
        GameManager.Instance.GoToScene("NpcScene");
    }
}