using System;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public static Action ObjetoRecolectado;
    void Start()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Colision");
            ObjetoRecolectado?.Invoke();
            Destroy(this.gameObject);
        }
    }
}
