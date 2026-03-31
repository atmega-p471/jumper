using UnityEngine;
using UnityEngine.UI;

public class Shop : MonoBehaviour
{
    public GameObject shopPanel;
    public Button[] skinButtons;
    public int[] skinPrices;
    public Sprite[] skinSprites;
    public Image playerSpriteRenderer; // ссылка на спрайт игрока (пока временно)

    private int selectedSkin = 0;

    void Start()
    {
        for (int i = 0; i < skinButtons.Length; i++)
        {
            int index = i;
            skinButtons[i].onClick.AddListener(() => TryBuySkin(index));
        }
    }

    public void OpenShop() => shopPanel.SetActive(true);
    public void CloseShop() => shopPanel.SetActive(false);

    void TryBuySkin(int index)
    {
        if (GameManager.Instance.SpendCoins(skinPrices[index]))
        {
            // Применить скин
            playerSpriteRenderer.sprite = skinSprites[index];
            selectedSkin = index;
            PlayerPrefs.SetInt("SelectedSkin", index);
            Debug.Log("Skin purchased!");
        }
        else
        {
            Debug.Log("Not enough coins!");
        }
    }

    void LoadSelectedSkin()
    {
        int savedSkin = PlayerPrefs.GetInt("SelectedSkin", 0);
        if (playerSpriteRenderer != null && skinSprites.Length > savedSkin)
            playerSpriteRenderer.sprite = skinSprites[savedSkin];
    }
}