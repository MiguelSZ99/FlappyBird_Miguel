using UnityEngine;

public class RepetidorFondo : MonoBehaviour
{
    private float spriteWidth;

    private void Start()
    {
        InicializarAncho();
    }

    private void Update()
    {
        if (DebeReubicarse())
        {
            Reubicar();
        }
    }

    private void InicializarAncho()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        spriteWidth = col.bounds.size.x;
    }

    private bool DebeReubicarse()
    {
        float limite = -spriteWidth * 0.445f;
        return transform.position.x < limite;
    }

    private void Reubicar()
    {
        Vector3 desplazamiento = new Vector3(spriteWidth * 2f, 0f, 0f);
        transform.Translate(desplazamiento);
    }
}
