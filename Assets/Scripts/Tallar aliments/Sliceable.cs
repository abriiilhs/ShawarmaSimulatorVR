using UnityEngine;

public class Sliceable : MonoBehaviour
{
    [SerializeField] GameObject whole;
    [SerializeField] GameObject half;
    [SerializeField] GameObject sliced;
    [SerializeField] int cutsRequired = 3;
    [SerializeField] float cutCooldown = 0.3f; // segundos entre cortes

    int cuts;
    float lastCutTime = -10f;
    bool isSliced;

    // Devuelve true si el corte ha contado
    public bool Slice(Vector3 knifeVelocity)
    {
        if (isSliced) return false;
        if (Time.time - lastCutTime < cutCooldown) return false;

        lastCutTime = Time.time;
        cuts++;

        if (cuts >= cutsRequired)
        {
            isSliced = true;
            whole.SetActive(false);
            half.SetActive(false);
            sliced.SetActive(true);
        }

        return true;
    }
}