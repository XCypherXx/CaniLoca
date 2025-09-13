using System.Collections;
using UnityEngine;
using System;
public class CombateJugador : MonoBehaviour
{
    [SerializeField] public float vida;
    [SerializeField] int maximoVida;
    private Animator animator;
    private PlayerController movimientoJugador;

    [SerializeField] private float tiempoPerdidaControl;

    public event EventHandler MuerteJugador;

    private void Start()
    {
        movimientoJugador = GetComponent<PlayerController>();
        vida = maximoVida;
        animator = GetComponent<Animator>();
    }

    public void TomarDaño(int daño)
    {
        vida -= daño;
        if (vida <= 0)
        {
            MuerteJugador?.Invoke(this, EventArgs.Empty);
            movimientoJugador.ReproducirMuerte();
        }

    }

    public void TomarDaño(int daño, Vector2 posicion)
    {
        TomarDaño(daño);
        movimientoJugador.ReproducirGolpe();
        StartCoroutine(PerderControl());
        movimientoJugador.Rebote(posicion);
    }

    public void MuerteJugadorEvento()
    {
        Destroy(gameObject);
    }


    private IEnumerator PerderControl()
    {
        movimientoJugador.sePuedeMover = false;
        yield return new WaitForSeconds(tiempoPerdidaControl);
        movimientoJugador.sePuedeMover = true;
    }
}

