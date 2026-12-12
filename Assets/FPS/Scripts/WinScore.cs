using TMPro;
using UnityEngine;

public class WinScore : MonoBehaviour
{
    public TextMeshProUGUI finalScoreText;

    void Start()
    {
        if (finalScoreText != null)
        {
            finalScoreText.text = "Final Score: " + Score.totalScore;
        }
    }
}