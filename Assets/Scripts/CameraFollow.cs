using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;      // El Player
    public Vector3 offset;        // Distancia relativa
    public float smoothSpeed = 5f;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        transform.position = smoothedPosition;

        // Mirar al player
        transform.LookAt(target);
    }
}
