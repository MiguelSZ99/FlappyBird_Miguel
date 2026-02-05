using UnityEngine;

public class Scroll1 : MonoBehaviour
{
    public float speed = 80f;

    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (JuegoEnMarcha())
        {
            MoverIzquierda();
        }
    }

    private bool JuegoEnMarcha()
    {
        return !GestorJuego.Instance.isGamerOver;
    }

    private void MoverIzquierda()
    {
        Vector3 desplazamiento = Vector3.left * speed * Time.deltaTime;
        transform.position += desplazamiento;
    }
}

