using UnityEngine;
using UnityEngine.UI;

public class LivesUI : MonoBehaviour
{
    [SerializeField] Image[] hearts;

    void Start()
    {
        GameManager.Instance.OnLivesChanged += Refresh;
        Refresh(GameManager.Instance.Lives);
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnLivesChanged -= Refresh;
    }

    void Refresh(int lives)
    {
        for (int i = 0; i < hearts.Length; i++)
            hearts[i].enabled = i < lives;
    }
}