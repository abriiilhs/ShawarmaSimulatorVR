using UnityEngine;

public enum IngredientType
{
    Pan,
    Carne,
    Verdura,
    Salsa
}

// Crea un ingrediente desde: clic derecho en Project > Create > Kebab > Ingrediente
[CreateAssetMenu(fileName = "NuevoIngrediente", menuName = "Kebab/Ingrediente")]
public class Ingredient : ScriptableObject
{
    public string displayName;
    public Sprite icon;
    public IngredientType type;
}
