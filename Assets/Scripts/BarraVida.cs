using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BarraVida : MonoBehaviour
{
    public Image rellenoBarraVida;
    private CombateJugador combateJugador;
    private float vidaMaxima;
    void Start()
    {
        combateJugador = GameObject.Find("Player").GetComponent<CombateJugador>();
        vidaMaxima = combateJugador.vida;

        // Asegurarse que vidaMaxima nunca sea 0
        if (vidaMaxima <= 0f)
        {
            vidaMaxima = 100f;
        }
    }

    void Update()
    {
        if (combateJugador != null && vidaMaxima > 0f)
        {
            float vidaActual = Mathf.Clamp(combateJugador.vida, 0f, vidaMaxima);
            rellenoBarraVida.fillAmount = vidaActual / vidaMaxima;
        }
    }


}
