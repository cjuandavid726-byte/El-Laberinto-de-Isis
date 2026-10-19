using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] TMP_Text highScoreText;

    void Start()
    {
        Time.timeScale = 1f;
        if (highScoreText != null)
            highScoreText.text = $"Récord: {PlayerPrefs.GetInt("HighScore", 0)}";
    }

    public void Play() => SceneManager.LoadScene("Game");

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}