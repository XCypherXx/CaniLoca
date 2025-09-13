using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SeleccionNivel : MonoBehaviour
{
    public void CambiarNivel(String nombreNivel)
    {
        SceneManager.LoadScene(nombreNivel);
    }

    public void CambiarNivel(int numeroNivel)
    {
        SceneManager.LoadScene(numeroNivel);
    }

}
