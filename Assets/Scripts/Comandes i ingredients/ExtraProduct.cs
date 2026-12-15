using UnityEngine;

public enum ExtraType
{
    Patatas,
    Bebida
}

// Va en los objetos de patatas y de bebida (se entregan aparte del kebab).
// Necesitan un Collider y un Rigidbody para que el cliente detecte el contacto.
public class ExtraProduct : MonoBehaviour
{
    public ExtraType type;

    public bool Consumed { get; private set; }

    // Se llama cuando el cliente lo acepta
    public void Consume()
    {
        if (Consumed) return;
        Consumed = true;
        Destroy(gameObject);
    }
}
