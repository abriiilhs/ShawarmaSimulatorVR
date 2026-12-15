using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomerQueueManager : MonoBehaviour
{
    [Header("Referencias")]
    public Customer customerPrefab;
    public OrderGenerator generator;
    public CoinDispenser dispenser;

    [Header("Puntos de la escena")]
    [Tooltip("Donde aparecen los clientes nuevos")]
    public Transform spawnPoint;
    [Tooltip("Donde se para el primer cliente de la cola")]
    public Transform counterPoint;
    [Tooltip("Hacia donde se alejan los clientes que se cansan de esperar")]
    public Transform exitPoint;

    [Header("Cola")]
    [Tooltip("Separación entre clientes. Cada puesto de la cola se desplaza este vector respecto al anterior")]
    public Vector3 queueOffset = new Vector3(-1.5f, 0f, 0f);
    public int maxQueueSize = 4;
    public float spawnInterval = 2f;
    [Tooltip("Clientes totales de la partida. 0 = infinitos")]
    public int totalCustomers = 0;

    public event Action AllCustomersServed;

    readonly List<Customer> queue = new List<Customer>();
    int spawnedCount;

    public Customer CurrentCustomer => queue.Count > 0 ? queue[0] : null;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (totalCustomers == 0 || spawnedCount < totalCustomers)
        {
            if (queue.Count < maxQueueSize)
            {
                SpawnCustomer();
                spawnedCount++;
            }
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnCustomer()
    {
        Customer c = Instantiate(customerPrefab, spawnPoint.position, Quaternion.identity);
        c.Init(generator, dispenser, exitPoint.position);
        c.Finished += OnCustomerFinished;
        queue.Add(c);
        RefreshQueue();
    }

    void OnCustomerFinished(Customer c)
    {
        c.Finished -= OnCustomerFinished;
        queue.Remove(c);
        RefreshQueue();

        if (totalCustomers > 0 && spawnedCount >= totalCustomers && queue.Count == 0)
            AllCustomersServed?.Invoke();
    }

    // Recoloca a todos: el primero va al mostrador, los demás detrás
    void RefreshQueue()
    {
        for (int i = 0; i < queue.Count; i++)
        {
            Vector3 pos = counterPoint.position + queueOffset * i;
            queue[i].SetQueueTarget(pos, i == 0);
        }
    }

    // Llama a esto desde tu script de montaje cuando el jugador entregue el kebab
    public bool DeliverToCurrent(List<Ingredient> builtKebab)
    {
        return CurrentCustomer != null && CurrentCustomer.ReceiveKebab(builtKebab);
    }

    void OnDrawGizmosSelected()
    {
        if (counterPoint == null) return;
        Gizmos.color = Color.yellow;
        for (int i = 0; i < maxQueueSize; i++)
            Gizmos.DrawWireSphere(counterPoint.position + queueOffset * i, 0.3f);
    }
}
