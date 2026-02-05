using UnityEngine;
using UnityEngine.SceneManagement;

public class ControlEscenas : MonoBehaviour
{
    private void Cargar(string nombreEscena)
    {
        if (string.IsNullOrEmpty(nombreEscena)) return;

        SceneManager.LoadScene(nombreEscena);
    }

    public void Empezar(string EmpezarNivel)
    {
        Cargar(EmpezarNivel);
    }

    public void CambiarEscena(string escena)
    {
        Cargar(escena);
    }

    public void SalirJuego()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
