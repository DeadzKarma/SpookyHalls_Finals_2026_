using UnityEngine;
using TMPro; // Remove this line if you are not using TextMeshPro UI yet

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    public int score = 0;
    public TextMeshProUGUI scoreText; // Optional: drag your UI text here

    void Awake()
    {
        // Allows any script to easily reach ScoreManager
        instance = this;
    }

    public void AddScore(int points)
    {
        score += points;
        Debug.Log("Player Score: " + score);

        // Update UI text if assigned
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
}
