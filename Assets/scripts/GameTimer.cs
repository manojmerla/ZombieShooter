using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [Header("Timer")]
    public float gameTime = 120f;
    public TextMeshProUGUI timerText;

    [Header("Zombies (Drag Here)")]
    public GameObject[] zombies;

    [Header("UI Panels")]
    public GameObject winPanel;
    public GameObject losePanel;

    bool gameOver = false;

    void Start()
    {
        if (winPanel) winPanel.SetActive(false);
        if (losePanel) losePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (gameOver) return;

        gameTime -= Time.deltaTime;
        timerText.text = "Time : " + Mathf.CeilToInt(gameTime);

        if (gameTime <= 0f)
        {
            LoseGame();
            return;
        }

        CheckAllZombiesDead();
    }

    void CheckAllZombiesDead()
    {
        for (int i = 0; i < zombies.Length; i++)
        {
            if (zombies[i] != null)
                return;
        }

        WinGame();
    }

    void WinGame()
    {
        gameOver = true;
        winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    void LoseGame()
    {
        gameOver = true;
        losePanel.SetActive(true);
        Time.timeScale = 0f;
    }
}
