using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float moveSpeed = 5f;
    public FixedJoystick joystick;

    [SerializeField] private AudioClip golpeSonido;
    [SerializeField] private AudioClip muerteSonido;
    [SerializeField] private AudioClip reboteSonido;

    public float fuerzaSalto = 10f;
    public float longitudRaycast = 0.1f;
    public LayerMask capaGround;
    private bool inGround = true;

    public bool sePuedeMover = true;
    [SerializeField] private Vector2 velocidadRebote;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        float axisValue = Input.GetAxisRaw("Horizontal");

        // Actualiza el parámetro "IsRunning" en el Animator
        animator.SetBool("IsRunning", axisValue != 0);

        // Cambia la dirección en la que mira el personaje 
        if (axisValue < 0)
            transform.localScale = new Vector3(-1, 1, 1);
        else if (axisValue > 0)
            transform.localScale = new Vector3(1, 1, 1);

        // Aplica movimiento EDITADO CONDICIONAL
        rb.linearVelocity = new Vector2(axisValue * moveSpeed, rb.linearVelocity.y);
        

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, longitudRaycast, capaGround);
        inGround = hit.collider != null;

        if (inGround && Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(new Vector2(0f, fuerzaSalto), ForceMode2D.Impulse);
        }

        animator.SetBool("IsJumping", inGround);

        //float horizontal = joystick.Horizontal;
        //rb.linearVelocity = new Vector2(horizontal * moveSpeed, rb.linearVelocity.y);
    }

    public void Rebote(Vector2 direccion)
    {
        rb.linearVelocity = new Vector2(velocidadRebote.x * direccion.x, velocidadRebote.y);
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * longitudRaycast);
    }

    public void ReproducirGolpe()
    {
        animator.SetTrigger("Golpe");
        ControladorSonido.instance.EjecutarSonido(golpeSonido);
    }

    public void ReproducirMuerte()
    {
        animator.SetTrigger("Muerte");
        ControladorSonido.instance.EjecutarSonido(muerteSonido);
    }

    public void SaltarDesdeBoton()
    {
        if (inGround)
        {
            rb.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);
            inGround = false;
            ControladorSonido.instance.EjecutarSonido(reboteSonido);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
        {
            inGround = true;
        }
    }

}
