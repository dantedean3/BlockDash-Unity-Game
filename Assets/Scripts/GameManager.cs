using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    // Make this accessible from other scripts (singleton pattern)
    public static GameManager Instance { get; private set; }

    // Reference to your on-screen score text
    public Text scoreText;

    // Keeps track of current score
    private int score = 0;

    // Runs before Start()
    void Awake()
    {
        // Ensure only one GameManager exists
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    // Called by Collectible.cs when a star is collected
    public void AddScore(int value)
    {
        score += value;
        scoreText.text = "Score: " + score;
    }

    // Called by Goal.cs when player reaches the goal
    public void Win()
    {
        Debug.Log("You Win!");
        scoreText.text = "You Win! Final Score: " + score;
    }
}
