using UnityEngine;

/// <summary>
/// Simple camera follow script for third-person view
/// </summary>
public class CameraFollow : MonoBehaviour
{
    public Transform target;

    [Header("Distance")]
    public float distance = 5f;
    public float height = 2f;

    [Header("Smoothing")]
    public float smoothSpeed = 5f;

    [Header("Look At")]
    public bool lookAtTarget = true;
    public float lookAtHeight = 1.5f;

    private Vector3 offset;

    private void Start()
    {
        if (target != null)
        {
            UpdateOffset();
            Debug.Log($"[CameraFollow] Started with target: {target.name}");
        }
        else
        {
            Debug.LogWarning("[CameraFollow] Started with NO target set!");
        }
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            Debug.LogWarning("[CameraFollow] Target is null!");
            return;
        }

        // Calculate desired position (behind and above the player)
        Vector3 desiredPosition = target.position + offset;

        // Smoothly move camera to desired position
        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * smoothSpeed);

        // Look at target
        if (lookAtTarget)
        {
            Vector3 lookTarget = target.position + Vector3.up * lookAtHeight;
            transform.LookAt(lookTarget);
        }
    }

    private void UpdateOffset()
    {
        if (target == null) return;
        offset = new Vector3(0, height, distance);
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        if (target != null)
        {
            UpdateOffset();
            Debug.Log($"[CameraFollow] Target set to: {target.name}");
        }
    }
}
