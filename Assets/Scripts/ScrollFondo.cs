using UnityEngine;

public class ScrollFondo : MonoBehaviour
{
    [SerializeField] private float speed = 900.5f;

    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        IniciarMovimiento();
    }

    private void Update()
    {
        if (GestorJuego.Instance.isGamerOver)
        {
            DetenerMovimiento();
        }
    }

    private void IniciarMovimiento()
    {
        rb.linearVelocity = Vector2.left * speed;
    }

    private void DetenerMovimiento()
    {
        rb.linearVelocity = Vector2.zero;
    }
}
