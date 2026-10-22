using UnityEngine;

public class MinimapaUI : MonoBehaviour
{
    [SerializeField] Camera camaraMinimapa;
    [SerializeField] Transform jugador;
    [SerializeField] RectTransform marcador;

    void LateUpdate()
    {
        if (camaraMinimapa == null ||
            jugador == null ||
            marcador == null)
        {
            return;
        }

        // Calcula dónde aparece el gato en la cámara del mapa.
        Vector3 posicion =
            camaraMinimapa.WorldToViewportPoint(jugador.position);

        // Oculta el marcador si el jugador sale de esa vista.
        bool dentroDelMapa =
            posicion.z > 0 &&
            posicion.x >= 0 && posicion.x <= 1 &&
            posicion.y >= 0 && posicion.y <= 1;

        marcador.gameObject.SetActive(dentroDelMapa);

        // Coloca el marcador en esa misma posición del minimapa.
        Vector2 ancla = new Vector2(posicion.x, posicion.y);

        marcador.anchorMin = ancla;
        marcador.anchorMax = ancla;
        marcador.anchoredPosition = Vector2.zero;
    }
}