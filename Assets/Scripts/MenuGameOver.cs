using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class MenuGameOver : MonoBehaviour
{
    [SerializeField] private GameObject menuGameOver;
    private CombateJugador combateJugador;

    private void Start()
    {
        combateJugador = GameObject.FindGameObjectWithTag("Player").GetComponent<CombateJugador>();
        combateJugador.MuerteJugador += ActivarMenu;
    }

    private void ActivarMenu(object sender, EventArgs e)
    {
        StartCoroutine(MostrarMenuConRetardo());
    }

    private System.Collections.IEnumerator MostrarMenuConRetardo()
    {
        yield return new WaitForSeconds(2f); // espera 2 segundos
        menuGameOver.SetActive(true);
    }

    public void Reiniciar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MenuNiveles(string nombre)
    {
        SceneManager.LoadScene(nombre);
    }

    public void MenuInicio(string nombre)
    {
        SceneManager.LoadScene(nombre);
    }
}
