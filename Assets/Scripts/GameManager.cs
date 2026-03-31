using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public Text coinsText;          // ссылка на текстовое поле UI
    private int totalCoins = 0;
    public int GetTotalCoins() => totalCoins;
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        LoadCoins(); // загрузка сохранённой валюты
    }

    public void AddCoins(int amount)
    {
        totalCoins += amount;
        UpdateUI();
        SaveCoins();
    }

    public bool SpendCoins(int amount)
    {
        if (totalCoins >= amount)
        {
            totalCoins -= amount;
            UpdateUI();
            SaveCoins();
            return true;
        }
        return false;
    }

    void UpdateUI()
    {
        if (coinsText != null)
            coinsText.text = "Coins: " + totalCoins;
    }

    void SaveCoins() => PlayerPrefs.SetInt("TotalCoins", totalCoins);
    void LoadCoins() => totalCoins = PlayerPrefs.GetInt("TotalCoins", 0);
}