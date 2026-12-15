using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothTime = 0.2f;
    public Vector3 offset = new Vector3(0f, 5f, -8f);

    private Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        if (target == null)
            return;

        // Target position with offset
        Vector3 targetPosition = new Vector3(
            0f,  // Lock X to 0 (no side-to-side shake)
            target.position.y + offset.y,
            target.position.z + offset.z
        );

        // Smooth movement
        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            smoothTime
        );

        // Look at player
        Vector3 lookTarget = new Vector3(
            target.position.x,
            target.position.y + 1f,
            target.position.z + 5f
        );

        transform.LookAt(lookTarget);
    }
}