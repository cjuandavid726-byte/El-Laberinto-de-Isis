using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Añade este componente al GameManager de la escena.
[DisallowMultipleComponent]
public class LlavesNivel : MonoBehaviour
{
    public const int LlavesNecesarias = 3;

    [Header("Imágenes del Canvas: llave 1, llave 2, llave 3")]
    [SerializeField] Image[] iconosLlaves = new Image[LlavesNecesarias];

    [Header("Aspecto de los iconos")]
    [SerializeField] Color colorSinRecoger = new Color(0.25f, 0.25f, 0.25f, 0.35f);
    [SerializeField] Color colorRecogida = Color.white;

    [Header("Aviso de la meta (opcional)")]
    [SerializeField] TMP_Text avisoMeta;

    // Los números 1, 2 y 3 identifican las tres llaves distintas.
    readonly HashSet<int> recogidas = new HashSet<int>();

    public int Cantidad => recogidas.Count;
    public bool PuedeSalir => Cantidad == LlavesNecesarias;

    void Awake()
    {
        recogidas.Clear();
        ActualizarIconos();
        if (avisoMeta != null) avisoMeta.text = "";
    }

    public bool Recoger(int numero)
    {
        if (numero < 1 || numero > LlavesNecesarias)
        {
            Debug.LogError("El número de cada llave debe ser 1, 2 o 3.", this);
            return false;
        }

        // Una llave nunca suma dos veces.
        if (!recogidas.Add(numero))
        {
            Debug.LogWarning("La llave " + numero + " ya fue recogida. " +
                "Revisa que las tres llaves tengan números diferentes.", this);
            return false;
        }

        ActualizarIconos();

        if (avisoMeta != null)
        {
            avisoMeta.text = PuedeSalir
                ? "¡Tienes las 3 llaves! Ve a la meta."
                : "";
        }

        return true;
    }

    public void MostrarAvisoMeta()
    {
        string mensaje = "Necesitas las 3 llaves. Tienes " + Cantidad + "/3.";

        if (avisoMeta != null)
            avisoMeta.text = mensaje;
        else
            Debug.Log(mensaje, this);
    }

    void ActualizarIconos()
    {
        if (iconosLlaves == null) return;

        for (int i = 0; i < LlavesNecesarias && i < iconosLlaves.Length; i++)
        {
            Image icono = iconosLlaves[i];
            if (icono == null) continue;

            // Element 0 representa la llave 1, Element 1 la 2, Element 2 la 3.
            // Se comprueba la identidad de la llave, no el orden de recogida.
            bool recogida = recogidas.Contains(i + 1);
            icono.color = recogida ? colorRecogida : colorSinRecoger;
        }
    }
}
