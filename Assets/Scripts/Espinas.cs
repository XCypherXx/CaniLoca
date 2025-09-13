using UnityEngine;

public class Espinas : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Vector2 direccion = (other.transform.position.x < transform.position.x)
                ? Vector2.left
                : Vector2.right;

            other.gameObject.GetComponent<CombateJugador>().TomarDaño(20, direccion);
        }
    }

}
