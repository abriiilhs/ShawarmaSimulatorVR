using UnityEngine;

// Va en cada objeto físico de ingrediente (lechuga, tomate, carne...).
// 'data' es el asset Ingredient que representa (el mismo que usa el pool y los pedidos).
public class IngredientItem : MonoBehaviour
{
    public Ingredient data;

    public void AttachTo(Transform kebab)
    {
        // El ingrediente pasa a ser hijo del kebab y deja de caer o moverse solo
        transform.SetParent(kebab, true);

        var rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        var rb2 = GetComponent<Rigidbody2D>();
        if (rb2 != null) rb2.bodyType = RigidbodyType2D.Kinematic;
    }
}
