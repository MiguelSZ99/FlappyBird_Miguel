using UnityEngine;

public class Sonido : MonoBehaviour
{
    private AudioSource music;

    public AudioClip ClickAudio;
    public AudioClip switchAudio;

    private void Start()
    {
        music = ObtenerAudioSource();
    }

    private AudioSource ObtenerAudioSource()
    {
        return GetComponent<AudioSource>();
    }

    public void ClickAudioOn()
    {
        Reproducir(ClickAudio);
    }

    public void SwitchAudioOn()
    {
        Reproducir(switchAudio);
    }

    private void Reproducir(AudioClip clip)
    {
        if (music == null || clip == null) return;

        music.PlayOneShot(clip);
    }
}
