using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Lista de ingredientes disponibles. Create > Kebab > Pool de ingredientes
[CreateAssetMenu(fileName = "IngredientPool", menuName = "Kebab/Pool de ingredientes")]
public class IngredientPool : ScriptableObject
{
    public List<Ingredient> ingredients = new List<Ingredient>();

    // Devuelve un ingrediente aleatorio de un tipo (o null si no hay)
    public Ingredient GetRandom(IngredientType type)
    {
        var candidates = ingredients.Where(i => i.type == type).ToList();
        if (candidates.Count == 0) return null;
        return candidates[Random.Range(0, candidates.Count)];
    }

    // Devuelve 'count' ingredientes distintos de un tipo
    public List<Ingredient> GetRandomMany(IngredientType type, int count)
    {
        var candidates = ingredients.Where(i => i.type == type).ToList();

        // Fisher-Yates shuffle
        for (int i = candidates.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
        }

        return candidates.Take(Mathf.Min(count, candidates.Count)).ToList();
    }
}
