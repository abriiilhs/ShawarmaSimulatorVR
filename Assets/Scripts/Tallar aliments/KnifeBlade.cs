using UnityEngine;
using UnityEngine.UIElements;

public class KnifeBlade : MonoBehaviour
{
    [SerializeField] float minCutSpeed = 0.8f; // m/s, ajústalo probando en el visor
    [SerializeField] AudioSource cutSound;

    Vector3 lastPos;
    Vector3 velocity;

    void Start() => lastPos = transform.position;

    void FixedUpdate()
    {
        velocity = (transform.position - lastPos) / Time.fixedDeltaTime;
        lastPos = transform.position;
    }

    void OnTriggerEnter(Collider other)
    {
        Sliceable sliceable = other.GetComponentInParent<Sliceable>();
        if (sliceable == null) return;

        if (velocity.magnitude < minCutSpeed) return;

        sliceable.Slice(velocity);
    }
}
