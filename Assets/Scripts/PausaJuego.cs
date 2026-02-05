using UnityEngine;
using UnityEngine.SceneManagement;

public class PausaJuego : MonoBehaviour
{
    [SerializeField] private GameObject botonPausa;
    [SerializeField] private GameObject menuPausa;
    [SerializeField] private AudioSource musicaFondo;

    public static bool enPausa = false;

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;

        if (enPausa) Reanudar();
        else Pausa();
    }

    public void Pausa()
    {
        enPausa = true;
        AplicarEstadoUI(estaPausado: true);
        AjustarTiempo(0f);
        ControlMusica(pausar: true);
    }

    public void Reanudar()
    {
        enPausa = false;
        AplicarEstadoUI(estaPausado: false);
        AjustarTiempo(1f);
        ControlMusica(pausar: false);
    }

    public void Reiniciar()
    {
        enPausa = false;
        AjustarTiempo(1f);

        Scene escena = SceneManager.GetActiveScene();
        SceneManager.LoadScene(escena.name);
    }

    public void VolverInicio(string inicio)
    {
        enPausa = false;
        AjustarTiempo(1f);

        if (!string.IsNullOrEmpty(inicio))
            SceneManager.LoadScene(inicio);
    }

    private void AplicarEstadoUI(bool estaPausado)
    {
        if (botonPausa != null) botonPausa.SetActive(!estaPausado);
        if (menuPausa != null) menuPausa.SetActive(estaPausado);
    }

    private void AjustarTiempo(float escala)
    {
        Time.timeScale = escala;
    }

    private void ControlMusica(bool pausar)
    {
        if (musicaFondo == null) return;

        if (pausar) musicaFondo.Pause();
        else musicaFondo.UnPause();
    }
}
