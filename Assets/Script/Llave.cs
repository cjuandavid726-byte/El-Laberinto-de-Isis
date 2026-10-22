using UnityEngine;

// Se añade a cada una de las tres llaves del escenario.
[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider2D))]
public class Llave : MonoBehaviour
{
    [Range(1, LlavesNivel.LlavesNecesarias)]
    [SerializeField] int numero = 1;

    [SerializeField] LlavesNivel llavesNivel;
    [SerializeField] AudioClip sonidoRecoger;

    bool recogida;

    void Reset()
    {
        // Al añadir el script, el área de recogida funciona como trigger.
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (recogida || !isActiveAndEnabled || Time.timeScale <= 0f) return;
        if (!EsJugador(other)) return;

        if (llavesNivel == null)
        {
            Debug.LogError("Arrastra el GameManager con LlavesNivel " +
                "al campo Llaves Nivel de esta llave.", this);
            return;
        }

        if (!llavesNivel.Recoger(numero)) return;

        recogida = true;
        gameObject.SetActive(false);
        Destroy(gameObject);

        // Usa el AudioManager que ya existe en el proyecto.
        AudioManager.Play(sonidoRecoger);
    }

    bool EsJugador(Collider2D other)
    {
        return other.CompareTag("Player") ||
            (other.attachedRigidbody != null &&
             other.attachedRigidbody.CompareTag("Player"));
    }
}
