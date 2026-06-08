using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int score = 0;

    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text finalScoreText;

    public float timeLeft = 30f;
    public GameObject gameOverPanel;

    void Start()
    {
        gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (timeLeft > 0)
        {
            timeLeft -= Time.deltaTime;
            timerText.text = "Time: " + Mathf.Ceil(timeLeft);
        }
        else
        {
            EndGame();
        }
    }

    public void AddScore()
    {
        score++;
        scoreText.text = "Score: " + score;
    }

    void EndGame()
    {
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
        finalScoreText.text = "Final Score: " + score;
    }
}