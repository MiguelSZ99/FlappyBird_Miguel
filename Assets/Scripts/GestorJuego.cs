using UnityEngine;
using UnityEngine.SceneManagement;

public class GestorJuego : MonoBehaviour
{
    [SerializeField] private GameObject gameOverText;

    public bool isGamerOver = false;

    private static GestorJuego instance;
    public static GestorJuego Instance => instance;

    private void Awake()
    {
        InicializarSingleton();
    }

    private void Update()
    {
        if (!isGamerOver) return;

        if (Input.GetMouseButton(0))
        {
            ReiniciarEscena();
        }
    }

    private void InicializarSingleton()
    {
        if (instance == null)
        {
            instance = this;
            return;
        }

        Destroy(gameObject);
    }

    public void GameOver()
    {
        if (isGamerOver) return;

        isGamerOver = true;

        if (gameOverText != null)
            gameOverText.SetActive(true);
    }

    public void RestartGame()
    {
        ReiniciarEscena();
    }

    private void ReiniciarEscena()
    {
        Scene escenaActual = SceneManager.GetActiveScene();
        SceneManager.LoadScene(escenaActual.buildIndex);
    }
}
