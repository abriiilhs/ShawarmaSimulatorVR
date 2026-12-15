using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class KebabOrder
{
    public List<Ingredient> ingredients = new List<Ingredient>();

    // Extras: se entregan aparte del kebab
    public bool wantsFries;
    public bool wantsDrink;

    // Comprueba si el kebab montado por el jugador coincide con el pedido
    // (sin importar el orden)
    public bool Matches(List<Ingredient> built)
    {
        if (built.Count != ingredients.Count) return false;
        var remaining = new List<Ingredient>(ingredients);
        foreach (var item in built)
        {
            if (!remaining.Remove(item)) return false;
        }
        return true;
    }

    public override string ToString()
    {
        var names = new List<string>();
        foreach (var i in ingredients) names.Add(i.displayName);
        string text = "Kebab (" + string.Join(", ", names) + ")";
        if (wantsFries) text += " + Patatas";
        if (wantsDrink) text += " + Bebida";
        return text;
    }
}

public class OrderGenerator : MonoBehaviour
{
    public IngredientPool pool;

    [Header("Cantidad de ingredientes por pedido")]
    public int minVerduras = 1;
    public int maxVerduras = 3;
    public int minSalsas = 0;
    public int maxSalsas = 2;

    [Header("Extras (aparte del kebab, que siempre se pide)")]
    [Range(0f, 1f)] public float probabilidadPatatas = 0.5f;
    [Range(0f, 1f)] public float probabilidadBebida = 0.5f;

    public KebabOrder GenerateOrder()
    {
        var order = new KebabOrder();

        // 1 pan y 1 carne obligatorios
        AddIfNotNull(order, pool.GetRandom(IngredientType.Pan));
        AddIfNotNull(order, pool.GetRandom(IngredientType.Carne));

        // Verduras y salsas en cantidad aleatoria (el máximo en Range es exclusivo en int)
        int numVerduras = Random.Range(minVerduras, maxVerduras + 1);
        int numSalsas = Random.Range(minSalsas, maxSalsas + 1);

        order.ingredients.AddRange(pool.GetRandomMany(IngredientType.Verdura, numVerduras));
        order.ingredients.AddRange(pool.GetRandomMany(IngredientType.Salsa, numSalsas));

        // Extras independientes: ninguno, solo patatas, solo bebida o los dos
        order.wantsFries = Random.value < probabilidadPatatas;
        order.wantsDrink = Random.value < probabilidadBebida;

        return order;
    }

    void AddIfNotNull(KebabOrder order, Ingredient ing)
    {
        if (ing != null) order.ingredients.Add(ing);
    }

    // Prueba rápida: clic derecho en el componente > "Probar pedido"
    [ContextMenu("Probar pedido")]
    void TestOrder()
    {
        Debug.Log("Pedido: " + GenerateOrder());
    }
}
