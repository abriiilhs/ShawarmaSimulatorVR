using System;
using System.Collections.Generic;
using UnityEngine;

public class Customer : MonoBehaviour
{
    public enum State { Queued, Waiting, Leaving, Done }

    [Header("Tiempos (segundos)")]
    [Tooltip("Tiempo que el cliente espera parado en el mostrador")]
    public float waitTime = 15f;
    [Tooltip("Tiempo que tarda en alejarse hasta desaparecer")]
    public float leaveTime = 5f;

    [Header("Movimiento")]
    public float moveSpeed = 3f;

    public State state { get; private set; } = State.Queued;
    public KebabOrder order { get; private set; }

    // Útiles para mostrar barras o textos de cuenta atrás en la UI
    public float WaitTimeLeft { get; private set; }
    public float LeaveProgress { get; private set; }   // 0 -> 1

    public event Action<Customer> Finished;

    OrderGenerator generator;
    CoinDispenser dispenser;
    Vector3 exitPosition;
    Vector3 queueTarget;
    Vector3 leaveStart;
    bool isFront;
    float timer;

    public void Init(OrderGenerator generator, CoinDispenser dispenser, Vector3 exitPosition)
    {
        this.generator = generator;
        this.dispenser = dispenser;
        this.exitPosition = exitPosition;
        queueTarget = transform.position;
    }

    // Lo llama el manager cada vez que cambia la cola
    public void SetQueueTarget(Vector3 position, bool isFront)
    {
        queueTarget = position;
        this.isFront = isFront;
    }

    void Update()
    {
        switch (state)
        {
            case State.Queued:
                transform.position = Vector3.MoveTowards(transform.position, queueTarget, moveSpeed * Time.deltaTime);

                // Al llegar al mostrador siendo el primero, hace su pedido
                if (isFront && (transform.position - queueTarget).sqrMagnitude < 0.0001f)
                    StartWaiting();
                break;

            case State.Waiting:
                timer -= Time.deltaTime;
                WaitTimeLeft = Mathf.Max(0f, timer);
                if (timer <= 0f) StartLeaving();
                break;

            case State.Leaving:
                timer += Time.deltaTime;
                LeaveProgress = Mathf.Clamp01(timer / leaveTime);
                transform.position = Vector3.Lerp(leaveStart, exitPosition, LeaveProgress);
                if (LeaveProgress >= 1f) Finish(); // se va sin pagar
                break;
        }
    }

    void StartWaiting()
    {
        order = generator.GenerateOrder();
        timer = waitTime;
        WaitTimeLeft = waitTime;
        state = State.Waiting;
        Debug.Log("Cliente pide: " + order);
    }

    void StartLeaving()
    {
        leaveStart = transform.position;
        timer = 0f;
        state = State.Leaving;
    }

    // Se llama cuando el jugador entrega el kebab. Devuelve true si el cliente lo ha aceptado.
    public bool Deliver(List<Ingredient> builtKebab)
    {
        // Solo acepta entregas si ya ha pedido (parado o alejándose)
        if (state != State.Waiting && state != State.Leaving) return false;

        if (order.Matches(builtKebab))
            dispenser.DispenseBig();
        else
            dispenser.DispenseSmall();

        Finish();
        return true;
    }

    // --- Entrega por contacto con el kebab_montado ---
    // Funciona en 3D y 2D, con colisión normal o con trigger.
    void OnCollisionEnter(Collision c) { TryReceive(c.gameObject); }
    void OnCollisionStay(Collision c) { TryReceive(c.gameObject); }
    void OnTriggerEnter(Collider c) { TryReceive(c.gameObject); }
    void OnTriggerStay(Collider c) { TryReceive(c.gameObject); }
    void OnCollisionEnter2D(Collision2D c) { TryReceive(c.gameObject); }
    void OnCollisionStay2D(Collision2D c) { TryReceive(c.gameObject); }
    void OnTriggerEnter2D(Collider2D c) { TryReceive(c.gameObject); }
    void OnTriggerStay2D(Collider2D c) { TryReceive(c.gameObject); }

    void TryReceive(GameObject other)
    {
        var kebab = other.GetComponentInParent<KebabMontado>();
        if (kebab == null || kebab.Consumed) return;

        // Si el cliente aún no ha pedido (está en la cola), Deliver devuelve false
        // y el kebab NO se consume: se entregará cuando el cliente esté listo.
        if (Deliver(kebab.GetIngredients()))
            kebab.Consume();
    }

    void Finish()
    {
        if (state == State.Done) return;
        state = State.Done;
        Finished?.Invoke(this);
        Destroy(gameObject);
    }
}
