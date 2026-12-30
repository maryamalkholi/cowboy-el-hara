using UnityEngine;

// READY: puts the crosshair exactly where the next bullet will go
public class Crosshair : MonoBehaviour
{
    public Transform firePoint;
    public Camera playerCamera;

    void LateUpdate()
    {
        Vector3 target = firePoint.position + firePoint.forward * 40f;

        if (Physics.Raycast(firePoint.position, firePoint.forward, out RaycastHit hit, 40f, ~0, QueryTriggerInteraction.Ignore))
        {
            target = hit.point;
        }

        transform.position = (Vector2)playerCamera.WorldToScreenPoint(target);
    }
}
