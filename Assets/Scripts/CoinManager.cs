using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    public TMP_Text coinText;

    private int coins = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateUI();
    }

    public void AddCoin()
    {
        coins++;
        UpdateUI();
    }

    public int GetCoins()
    {
        return coins;
    }

    void UpdateUI()
    {
        if (coinText != null)
            coinText.text = "COINS  " + coins;
    }
}