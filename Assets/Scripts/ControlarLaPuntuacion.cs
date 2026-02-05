using UnityEngine;
using TMPro;

public class ControlarLaPuntuacion : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI puntosTexto;
    [SerializeField] private TextMeshProUGUI puntosRecord;

    public int puntuacion = 0;

    private const string KEY_BEST = "BestScore";

    private void Start()
    {
        RefrescarUI();
        MostrarRecordGuardado();
    }

    private void RefrescarUI()
    {
        if (puntosTexto != null)
            puntosTexto.text = puntuacion.ToString();
    }

    private void MostrarRecordGuardado()
    {
        int record = PlayerPrefs.GetInt(KEY_BEST, 0);

        if (puntosRecord != null)
            puntosRecord.text = record.ToString();
    }

    public void ActualizarRecordPuntuacion()
    {
        int record = PlayerPrefs.GetInt(KEY_BEST, 0);

        if (puntuacion <= record) return;

        PlayerPrefs.SetInt(KEY_BEST, puntuacion);
        PlayerPrefs.Save();

        if (puntosRecord != null)
            puntosRecord.text = puntuacion.ToString();
    }

    public void ActualizarPuntuacion()
    {
        puntuacion += 1;
        RefrescarUI();
        ActualizarRecordPuntuacion();
    }
}
