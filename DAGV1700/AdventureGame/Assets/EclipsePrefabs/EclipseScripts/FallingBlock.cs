
using UnityEngine;
using System.Collections;

public class FallingBlock : MonoBehaviour
{
    private Vector3 originalPosition;
    private Quaternion originalRotation;

    private Rigidbody rb;

    [SerializeField] private float fallTime = 3f;

    private bool isFalling = false;

    void Start()
    {
        originalPosition = transform.position;
        originalRotation = transform.rotation;

        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError("Missing Rigidbody!", gameObject);
            return;
        }

        rb.useGravity = true;
        rb.isKinematic = true;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartFalling();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Something entered the block trigger: " + other.name);

        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            Debug.Log("PLAYER LAYER DETECTED!");
            StartFalling();
        }
    }       
    void StartFalling()
    {
        if (isFalling) return;

        isFalling = true;

        rb.isKinematic = false;
        rb.useGravity = true;
        rb.WakeUp();

        StartCoroutine(RespawnBlock());
    }

    IEnumerator RespawnBlock()
    {
        yield return new WaitForSeconds(fallTime);

        rb.isKinematic = true;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        transform.position = originalPosition;
        transform.rotation = originalRotation;

        isFalling = false;

        Debug.Log("Block respawned!");
    }
}


//AI ASSISTED
