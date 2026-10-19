using UnityEngine;

public class LevelMusic : MonoBehaviour
{
    [SerializeField] AudioClip music;

    void Start()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayMusic(music);
    }
}