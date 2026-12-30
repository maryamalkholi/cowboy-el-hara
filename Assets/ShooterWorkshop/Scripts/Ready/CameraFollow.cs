using UnityEngine;

// READY: keeps the camera behind the hero and stops it from going through walls
public class CameraFollow : MonoBehaviour
{
    public Vector3 offset = new Vector3(0, 2.2f, -5f);

    void LateUpdate()
    {
        Transform aim = transform.parent;
        Vector3 start = aim.position + Vector3.up * 0.5f;
        Vector3 way = aim.TransformPoint(offset) - start;
        float distance = way.magnitude;

        if (Physics.SphereCast(start, 0.3f, way.normalized, out RaycastHit hit, distance, ~0, QueryTriggerInteraction.Ignore)
            && !(hit.collider is CharacterController))
        {
            distance = hit.distance;
        }

        transform.position = start + way.normalized * distance;
    }
}
