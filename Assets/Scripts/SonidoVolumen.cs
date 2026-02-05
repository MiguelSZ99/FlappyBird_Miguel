using UnityEngine;
using UnityEngine.UI;

public class SonidoVolumen : MonoBehaviour
{
    public Slider slider;
    public float sliderValue;
    public Image imagenMute;

    private const string KEY_VOLUMEN = "volumenAudio";

    private void Start()
    {
        CargarVolumen();
        AplicarVolumen();
        RevisaMute();
    }

    public void CambiarSlider(float valor)
    {
        sliderValue = valor;
        AplicarVolumen();
        GuardarVolumen();
        RevisaMute();
    }

    private void CargarVolumen()
    {
        sliderValue = PlayerPrefs.GetFloat(KEY_VOLUMEN, 0.5f);

        if (slider != null)
            slider.value = sliderValue;
    }

    private void AplicarVolumen()
    {
        AudioListener.volume = sliderValue;

        if (slider != null)
            slider.value = sliderValue;
    }

    private void GuardarVolumen()
    {
        PlayerPrefs.SetFloat(KEY_VOLUMEN, sliderValue);
        PlayerPrefs.Save();
    }

    public void RevisaMute()
    {
        if (imagenMute == null) return;

        imagenMute.enabled = sliderValue <= 0f;
    }
}
