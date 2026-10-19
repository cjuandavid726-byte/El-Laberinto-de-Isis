using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text highScoreText;

    void Start()
    {
        GameManager.Instance.OnScoreChanged += UpdateScore;
        UpdateScore(GameManager.Instance.Score);
        highScoreText.text = $"Récord: {GameManager.Instance.HighScore}";
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnScoreChanged -= UpdateScore;
    }

    void UpdateScore(int score) => scoreText.text = $"Puntos: {score}";
}