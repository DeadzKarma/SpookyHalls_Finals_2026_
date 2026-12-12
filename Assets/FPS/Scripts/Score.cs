using TMPro; 
using UnityEngine;
using UnityEngine.SceneManagement;

public class Score : MonoBehaviour
{
    public static Score instance;
    public int score = 0;
    public TextMeshProUGUI scoreText;
    public static int totalScore = 0;

    void Awake()
    {
        // Allows any script to easily reach ScoreManager
        instance = this;
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "You Win")
        {
            GameObject textObj = GameObject.Find("FinalScoreText");
            if (textObj != null)
            {
                textObj.GetComponent<TextMeshProUGUI>().text = "Final Score: " + totalScore;
            }
        }
    }
    void Start()
    {
        UpdateUI();
    }

    public void AddScore(int points)
    {
        totalScore += points;
        UpdateUI();
        score += points;
        Debug.Log("Player Score: " + score);
    }

    void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + totalScore;
        }
    }

}
