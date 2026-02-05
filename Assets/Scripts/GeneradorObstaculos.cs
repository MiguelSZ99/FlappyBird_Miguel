using System.Collections;
using UnityEngine;

public class GeneradorObstaculos : MonoBehaviour
{
    public GameObject[] AparicionTubos;
    public float heightRange = 20.5f;
    public float maxTime = 1.75f;

    private float timer = 0f;

    private void Start()
    {
        SpawnPipe();
    }

    private void Update()
    {
        if (GestorJuego.Instance.isGamerOver) return;

        ContarTiempo();
    }

    private void ContarTiempo()
    {
        timer += Time.deltaTime;

        if (timer < maxTime) return;

        timer = 0f;
        SpawnPipe();
    }

    public void SpawnPipe()
    {
        if (AparicionTubos == null || AparicionTubos.Length == 0) return;

        int indice = Random.Range(0, AparicionTubos.Length);
        GameObject tuboElegido = AparicionTubos[indice];

        Vector3 posicion = transform.position;
        posicion.y += Random.Range(-heightRange, heightRange);

        GameObject tuboNuevo = Instantiate(tuboElegido, posicion, Quaternion.identity);

        StartCoroutine(DestruirSiSigueActivo(tuboNuevo, 10f));
    }

    private IEnumerator DestruirSiSigueActivo(GameObject obj, float delay)
    {
        for (float t = 0f; t < delay; t += Time.deltaTime)
        {
            if (GestorJuego.Instance.isGamerOver)
                yield break;

            yield return null;
        }

        if (obj != null)
            Destroy(obj);
    }
}
