using UnityEngine;

public class Puntos : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("player")) return;

        ControlarLaPuntuacion controlador =
            FindAnyObjectByType<ControlarLaPuntuacion>();

        if (controlador != null)
        {
            controlador.ActualizarPuntuacion();
        }
    }
}
