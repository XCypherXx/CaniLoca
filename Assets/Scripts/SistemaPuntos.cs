using TMPro;
using UnityEngine;

public class SistemaPuntos : MonoBehaviour
{
    [SerializeField] private int cantidadPuntos;
    [SerializeField] private TextMeshProUGUI textoCantidadPuntos;
    void Start()
    {
        ActualizarTexto();
    }
    private void OnEnable()
    {
        Coin.ObjetoRecolectado += SumarPuntos;
    }
    private void OnDisable()
    {
        Coin.ObjetoRecolectado -= SumarPuntos;
    }
    private void SumarPuntos()
    {
        cantidadPuntos += 1;
        ActualizarTexto();
    }
    private void ActualizarTexto()
    {
        textoCantidadPuntos.text = cantidadPuntos.ToString("D2");
    }
}