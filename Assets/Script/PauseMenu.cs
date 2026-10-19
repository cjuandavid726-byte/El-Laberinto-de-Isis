using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject panel;

    void Start()
    {
        GameManager.Instance.OnPauseChanged += Show;
        panel.SetActive(false);
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnPauseChanged -= Show;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            GameManager.Instance.TogglePause();
    }

    void Show(bool paused) => panel.SetActive(paused);

    public void Resume()  => GameManager.Instance.SetPause(false);
    public void Restart() => GameManager.Instance.Restart();
    public void Menu()    => GameManager.Instance.LoadScene("MainMenu");
}