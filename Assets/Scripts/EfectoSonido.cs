using UnityEngine;

public class EfectoSonido : MonoBehaviour
{
    [SerializeField] private AudioClip monedaSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ControladorSonido.instance.EjecutarSonido(monedaSound);
            Destroy(gameObject);
        }
    }
}
