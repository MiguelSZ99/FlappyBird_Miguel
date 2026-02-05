using UnityEngine;

public class Desplazamiento : MonoBehaviour
{
    [SerializeField] private float upForce = 151550f;
    [SerializeField] private AudioSource musicaFondo;
    [SerializeField] private AudioSource efectoMuerte;

    private bool estaMuerto = false;

    private Rigidbody2D playerRB;
    private Animator playerAnimator;

    private void Start()
    {
        playerRB = GetComponent<Rigidbody2D>();
        playerAnimator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (estaMuerto) return;
        if (PausaJuego.enPausa) return;

        bool salto = Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space);
        if (salto) EjecutarSalto();
    }

    private void EjecutarSalto()
    {
        // reinicia impulso vertical y aplica fuerza hacia arriba
        playerRB.linearVelocity = Vector2.zero;
        playerRB.AddForce(Vector2.up * upForce);

        if (playerAnimator != null)
            playerAnimator.SetTrigger("Flap");
    }

    private void OnCollisionEnter2D()
    {
        if (estaMuerto) return; // evita que se dispare dos veces

        estaMuerto = true;

        if (playerAnimator != null)
            playerAnimator.SetTrigger("Die");

        DetenerMusica();
        ReproducirMuerte();

        Debug.Log("GameOver llamado");
        GestorJuego.Instance.GameOver();
    }

    private void DetenerMusica()
    {
        if (musicaFondo != null)
            musicaFondo.Stop();
    }

    private void ReproducirMuerte()
    {
        if (efectoMuerte != null)
            efectoMuerte.Play();
    }
}
