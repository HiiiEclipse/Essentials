using UnityEngine;

/// <summary>
/// The breeze projectile. Put on a prefab with a trigger collider
/// and a Particle System child. It drifts forward and chills anything with FrostStatus.
/// </summary>
[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class FreezingBreeze : MonoBehaviour
{
    public float speed = 6f;
    public float lifetime = 3f;

    [Tooltip("Layers that stop the breeze (walls, ground).")]
    public LayerMask obstacleLayers;

    private Vector3 direction = Vector3.right;

    public void Launch(Vector3 dir)
    {
        direction = dir.normalized;
    }

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void Awake()
    {
        var rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        var frost = other.GetComponentInParent<FrostStatus>();
        if (frost != null)
        {
            frost.AddHit();
            return;
        }

        if (!other.isTrigger && (obstacleLayers.value & (1 << other.gameObject.layer)) != 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        var frost = other.GetComponentInParent<FrostStatus>();
        if (frost != null)
        {
            frost.AddExposure(Time.deltaTime);
        }
    }
}
