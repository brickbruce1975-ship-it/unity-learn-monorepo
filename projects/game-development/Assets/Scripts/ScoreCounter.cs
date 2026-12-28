using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Game Development — Unit 2, "Displaying Score and Text", and Unit 7 (UI):
/// counts pickups, updates the on-screen Text, and announces the win.
/// </summary>
public class ScoreCounter : MonoBehaviour
{
    public Text scoreText;
    public Text winText;
    public int totalPickups = 12;
    private int score;

    public void AddScore(int points)
    {
        score += points;
        if (scoreText != null) scoreText.text = $"Score: {score}";
        if (score >= totalPickups && winText != null)
            winText.text = "You Win!";
    }
}
