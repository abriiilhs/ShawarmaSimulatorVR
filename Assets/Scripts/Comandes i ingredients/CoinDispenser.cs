using UnityEngine;

public class CoinDispenser : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject monedaGrandePrefab;   // moneda_Grande
    public GameObject monedaPequenaPrefab;  // moneda_pequeña

    [Header("Salida")]
    public Transform spawnPoint;

    [Header("Pedido incorrecto")]
    public int minSmallCoins = 3;
    public int maxSmallCoins = 6;

    [Header("Efecto al salir")]
    public float scatterRadius = 0.3f;
    public float popForce = 3f;
    [Tooltip("Marcar si el juego es 2D (usa Rigidbody2D)")]
    public bool is2D = false;

    // Pedido correcto: UNA moneda grande
    public void DispenseBig()
    {
        SpawnCoin(monedaGrandePrefab);
    }

    // Pedido incorrecto: VARIAS monedas pequeñas
    public void DispenseSmall()
    {
        int count = Random.Range(minSmallCoins, maxSmallCoins + 1);
        for (int i = 0; i < count; i++)
            SpawnCoin(monedaPequenaPrefab);
    }

    void SpawnCoin(GameObject prefab)
    {
        if (prefab == null)
        {
            Debug.LogWarning("CoinDispenser: falta asignar un prefab de moneda.", this);
            return;
        }

        Vector3 origin = spawnPoint != null ? spawnPoint.position : transform.position;
        Vector3 offset = Random.insideUnitSphere * scatterRadius;
        if (is2D) offset.z = 0f;

        GameObject coin = Instantiate(prefab, origin + offset, Random.rotation);

        if (is2D)
        {
            coin.transform.rotation = Quaternion.identity;
            var rb2 = coin.GetComponent<Rigidbody2D>();
            if (rb2 != null)
                rb2.AddForce(new Vector2(Random.Range(-1f, 1f), 1f) * popForce, ForceMode2D.Impulse);
        }
        else
        {
            var rb = coin.GetComponent<Rigidbody>();
            if (rb != null)
                rb.AddForce(new Vector3(Random.Range(-1f, 1f), 1f, Random.Range(-1f, 1f)) * popForce, ForceMode.Impulse);
        }
    }
}
