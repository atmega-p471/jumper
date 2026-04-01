using UnityEngine;
using UnityEngine.UI;   // если используешь обычный UI Text
using UnityEngine.SceneManagement; // для перезагрузки сцены

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverPanel;        // ссылка на панель GameOver
    public Text coinsCollectedText;         // текст для показа монет (опционально)
    private int coinsAtDeath;               // сколько монет было при смерти

    void Start()
    {
        // Скрываем панель при старте
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    // Вызываем, когда игрок умирает
    public void ShowGameOver()
    {   
        // Запоминаем текущее количество монет (если нужно показать)
        if (GameManager.Instance != null)
            coinsAtDeath = GameManager.Instance.GetTotalCoins(); // предположим, есть такой метод

        if (coinsCollectedText != null)
            coinsCollectedText.text = "Coins collected: " + coinsAtDeath;

        // Показываем панель
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        // Останавливаем игру (время замирает)
        Time.timeScale = 0f;
    }

    // Метод для рестарта (назначаем на кнопку)
    public void RestartGame()
    {
        // Возвращаем время в норму
        Time.timeScale = 1f;

        // Перезагружаем текущую сцену
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}