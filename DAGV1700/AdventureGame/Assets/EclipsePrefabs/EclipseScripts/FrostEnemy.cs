using System.Collections;
using UnityEngine;

/// <summary>
/// Enemy that fires freezing breezes at the player when they're in range.
/// </summary>
public class FrostEnemy : MonoBehaviour
{
    [Header("References")]
    public FreezingBreeze breezePrefab;
    [Tooltip("Where the breeze spawns. Falls back to this object's position.")]
    public Transform firePoint;
    [Tooltip("Leave empty to auto-find the object tagged 'Player'.")]
    public Transform target;

    [Header("Behaviour")]
    public float detectionRange = 10f;
    public float fireInterval = 3f;
    [Tooltip("Delay between starting the attack and the breeze launching.")]
    public float windupTime = 0.6f;
    [Tooltip("False = fire straight left/right. True = aim directly at the player.")]
    public bool aimAtTarget = false;

    [Header("Effects")]
    [Tooltip("Optional particles that play during the windup.")]
    public ParticleSystem windupParticles;

    private IEnumerator Start()
    {
        if (target == null)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }

        while (true)
        {
            yield return null;

            if (target == null || !InRange()) continue;

            if (windupParticles != null) windupParticles.Play();
            yield return new WaitForSeconds(windupTime);
            if (windupParticles != null) windupParticles.Stop();

            Fire();
            yield return new WaitForSeconds(fireInterval);
        }
    }

    private bool InRange()
    {
        return Vector3.Distance(transform.position, target.position) <= detectionRange;
    }

    private void Fire()
    {
        if (breezePrefab == null || target == null) return;

        Vector3 origin = firePoint != null ? firePoint.position : transform.position;
        Vector3 dir = target.position - origin;
        dir.z = 0f;

        if (!aimAtTarget)
        {
            dir = new Vector3(Mathf.Sign(dir.x == 0f ? 1f : dir.x), 0f, 0f);
        }

        var breeze = Instantiate(breezePrefab, origin, Quaternion.identity);
        breeze.Launch(dir);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.4f, 0.8f, 1f, 0.6f);
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}
