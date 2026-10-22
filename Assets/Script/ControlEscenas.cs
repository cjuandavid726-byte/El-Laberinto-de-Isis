using UnityEngine;
using UnityEngine.SceneManagement;

public class ControlEscenas : MonoBehaviour
{
    public void CambiarEscena(string Nivel1)
    {
        // Restaurar la velocidad si el juego estaba pausado.
        Time.timeScale = 1f;

        // Abrir la escena indicada.
        SceneManager.LoadScene(Nivel1);
    }
}