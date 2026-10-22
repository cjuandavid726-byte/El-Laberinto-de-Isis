using UnityEngine;

// Sustituye el contenido de tu LevelExit.cs actual por este contenido.
public class LevelExit : MonoBehaviour
{
    [SerializeField] LlavesNivel llavesNivel;

    bool activada;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (activada || !isActiveAndEnabled || Time.timeScale <= 0f) return;
        if (!EsJugador(other)) return;

        if (llavesNivel == null)
        {
            Debug.LogError("Arrastra el GameManager con LlavesNivel " +
                "al campo Llaves Nivel de la meta.", this);
            return;
        }

        if (!llavesNivel.PuedeSalir)
        {
            llavesNivel.MostrarAvisoMeta();
            return;
        }

        ActivarMeta();
    }

    void OnTriggerStay2D(Collider2D other)
    {
        // También permite ganar si se obtiene la última llave dentro de la meta.
        if (activada || !isActiveAndEnabled || Time.timeScale <= 0f) return;
        if (llavesNivel == null || !llavesNivel.PuedeSalir) return;
        if (!EsJugador(other)) return;

        ActivarMeta();
    }

    void ActivarMeta()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("Falta un GameManager activo en la escena.", this);
            return;
        }

        activada = true;
        GameManager.Instance.Win();
    }

    bool EsJugador(Collider2D other)
    {
        return other.CompareTag("Player") ||
            (other.attachedRigidbody != null &&
             other.attachedRigidbody.CompareTag("Player"));
    }
}
