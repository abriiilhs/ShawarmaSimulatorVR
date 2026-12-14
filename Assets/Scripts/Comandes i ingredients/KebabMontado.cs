using System.Collections.Generic;
using UnityEngine;

// Va en el objeto kebab_montado.
// Necesita un Collider (marcado como Trigger si quieres que "pegue" ingredientes)
// y un Rigidbody (o Rigidbody2D) para que Unity genere los eventos de contacto.
public class KebabMontado : MonoBehaviour
{
    [Tooltip("Si está activo, los ingredientes que entren en el trigger se unen al kebab automáticamente")]
    public bool autoAttach = true;

    public bool Consumed { get; private set; }

    // Devuelve los ingredientes unidos al kebab (hijos con IngredientItem)
    public List<Ingredient> GetIngredients()
    {
        var list = new List<Ingredient>();
        foreach (var item in GetComponentsInChildren<IngredientItem>())
        {
            if (item.data != null) list.Add(item.data);
        }
        return list;
    }

    // Se llama cuando el cliente lo acepta
    public void Consume()
    {
        if (Consumed) return;
        Consumed = true;
        Destroy(gameObject);
    }

    // --- Unión automática de ingredientes ---
    void OnTriggerEnter(Collider other) { TryAttach(other.gameObject); }
    void OnTriggerEnter2D(Collider2D other) { TryAttach(other.gameObject); }

    void TryAttach(GameObject go)
    {
        if (!autoAttach || Consumed) return;

        var item = go.GetComponentInParent<IngredientItem>();
        if (item == null || item.transform.IsChildOf(transform)) return;

        item.AttachTo(transform);
    }
}
