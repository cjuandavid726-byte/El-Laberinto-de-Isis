using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text title;
    [SerializeField] TMP_Text finalScore;

    void Start()
    {
        panel.SetActive(false);
        GameManager.Instance.OnGameOver += ShowGameOver;
        GameManager.Instance.OnWin += ShowWin;
    }

    void OnDestroy()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnGameOver -= ShowGameOver;
        GameManager.Instance.OnWin -= ShowWin;
    }

    void ShowGameOver() => Show("Game Over");
    void ShowWin() => Show("¡Victoria!");

    void Show(string text)
    {
        title.text = text;
        finalScore.text = $"Puntos: {GameManager.Instance.Score}\nRécord: {GameManager.Instance.HighScore}";
        panel.SetActive(true);
    }

    public void Retry() => GameManager.Instance.Restart();
    public void Menu()  => GameManager.Instance.LoadScene("MainMenu");
}