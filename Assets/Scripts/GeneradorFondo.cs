using System.Collections;
using UnityEngine;

public class GeneradorFondo : MonoBehaviour
{
    public GameObject[] fondoPrefabs;
    public float heightRange = 20.5f;
    public float maxTime = 1.75f;

    public float desTime = 10f;
    private float timer = 0f;

    private void Start()
    {
        SpawnFondoPrefab();
    }

    private void Update()
    {
        if (GestorJuego.Instance.isGamerOver) return;

        timer += Time.deltaTime;

        if (timer <= maxTime) return;

        timer = 0f;
        SpawnFondoPrefab();
    }

    private void SpawnFondoPrefab()
    {
        if (fondoPrefabs == null || fondoPrefabs.Length == 0) return;

        int index = Random.Range(0, fondoPrefabs.Length);
        GameObject prefabElegido = fondoPrefabs[index];

        Vector3 pos = transform.position;
        GameObject fondoNuevo = Instantiate(prefabElegido, pos, Quaternion.identity);

        StartCoroutine(DestruirSiSigueActivo(fondoNuevo, desTime));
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
