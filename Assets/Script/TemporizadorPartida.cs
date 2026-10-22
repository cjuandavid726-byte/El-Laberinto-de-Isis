using TMPro;
using UnityEngine;

public class TemporizadorPartida : MonoBehaviour
{
    [SerializeField] float duracion = 300f;
    [SerializeField] TMP_Text textoTiempo;

    float tiempoRestante;
    bool terminado;

    void Start()
    {
        tiempoRestante = duracion;
        MostrarTiempo();
    }

    void Update()
    {
        // Detener el reloj durante la pausa o al terminar.
        if (terminado || Time.timeScale == 0f) return;

        if (GameManager.Instance == null) return;

        // Descontar el tiempo sin permitir números negativos.
        tiempoRestante = Mathf.Max(
            0f,
            tiempoRestante - Time.deltaTime
        );

        MostrarTiempo();

        if (tiempoRestante <= 0f)
        {
            terminado = true;
            GameManager.Instance.GameOver();
        }
    }

    void MostrarTiempo()
    {
        if (textoTiempo == null) return;

        int segundosTotales = Mathf.CeilToInt(tiempoRestante);

        int minutos = segundosTotales / 60;
        int segundos = segundosTotales % 60;

        textoTiempo.text = $"{minutos:00}:{segundos:00}";
    }
}