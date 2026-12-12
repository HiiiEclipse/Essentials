
using UnityEngine;
using Unity.Cinemachine;

public class PlayerTeleporter : MonoBehaviour
{
    [Header("Teleport Settings")]
    [SerializeField] private Transform destination;

    [Header("Camera Settings")]
    [SerializeField] private CinemachineConfiner2D cameraConfiner;
    [SerializeField] private Collider2D newCameraBounds;

    private bool isTeleporting = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isTeleporting)
            return;

        // Find the Character Controller on the player
        CharacterController character =
            other.GetComponentInParent<CharacterController>();

        if (character == null)
            return;

        TeleportPlayer(character);
    }

    private void TeleportPlayer(CharacterController character)
    {
        if (destination == null)
        {
            Debug.LogError("Teleport destination is missing!");
            return;
        }

        isTeleporting = true;

        // Temporarily disable the Character Controller
        character.enabled = false;

        // Move the actual player
        character.transform.position = destination.position;

        // Re-enable the Character Controller
        character.enabled = true;

        // Update the camera boundaries
        if (cameraConfiner != null && newCameraBounds != null)
        {
            cameraConfiner.BoundingShape2D = newCameraBounds;
            cameraConfiner.InvalidateBoundingShapeCache();
        }

        Debug.Log("Player teleported!");

        Invoke(nameof(ResetTeleport), 0.5f);
    }

    private void ResetTeleport()
    {
        isTeleporting = false;
    }
}
