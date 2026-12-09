using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TextFollow : MonoBehaviour
{
    public TextMeshProUGUI ScoreText;

    public TextMeshProUGUI HealthText;
    public int Score = 0;

    public int Health = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateScore();
        UpdateHealth();

    }

    // Update is called once per frame
    void Update()
    {

    }
        
        public void UpdateScore()
    {
        ScoreText.text = "Score: " + Score;
    }

    public void UpdateHealth()
    {
        HealthText.text = "Health: " + Health;
    }
    public void Die()
    {
        SceneManager.LoadScene("You Loose");
    }

}



