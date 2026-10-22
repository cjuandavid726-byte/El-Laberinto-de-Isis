using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] int startLives = 3;

    public int Score { get; private set; }
    public int Lives { get; private set; }
    public int HighScore { get; private set; }
    public bool IsPaused { get; private set; }

    public event Action<int> OnScoreChanged;
    public event Action<int> OnLivesChanged;
    public event Action<bool> OnPauseChanged;
    public event Action OnGameOver;
    public event Action OnWin;

    bool ended;

    void Awake()
    {
        Instance = this;
        Lives = startLives;
        HighScore = PlayerPrefs.GetInt("HighScore", 0);
        Time.timeScale = 1f;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void AddScore(int amount)
    {
        Score += amount;
        if (Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt("HighScore", HighScore);
        }
        OnScoreChanged?.Invoke(Score);
    }

    public void LoseLife()
    {
        Lives--;
        OnLivesChanged?.Invoke(Lives);
        if (Lives <= 0) GameOver();
    }

    public void GameOver()
    {
        ended = true;
        PlayerPrefs.Save();
        Time.timeScale = 0f;
        OnGameOver?.Invoke();
    }

    public void Win()
    {
        if (ended) return;
        ended = true;
        AddScore(100);
        PlayerPrefs.Save();
        Time.timeScale = 0f;
        OnWin?.Invoke();
    }

    public void TogglePause() => SetPause(!IsPaused);

    public void SetPause(bool pause)
    {
        if (ended) return;
        IsPaused = pause;
        Time.timeScale = pause ? 0f : 1f;
        OnPauseChanged?.Invoke(pause);
    }

    public void Restart() => LoadScene(SceneManager.GetActiveScene().name);

    public void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}