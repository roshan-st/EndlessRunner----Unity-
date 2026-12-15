using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public Transform player;
    public TMP_Text scoreText;

    private float startZ;
    private int score;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (player != null)
            startZ = player.position.z;
    }

    void Update()
    {
        if (GameManager.Instance == null)
            return;

        if (GameManager.Instance.gameOver)
            return;

        if (player != null)
        {
            score = Mathf.FloorToInt(
                player.position.z - startZ
            );

            if (scoreText != null)
                scoreText.text = "SCORE  " + score;
        }
    }

    public int GetScore()
    {
        return score;
    }
}