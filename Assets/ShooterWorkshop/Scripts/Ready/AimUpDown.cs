using UnityEngine;
using UnityEngine.InputSystem;

// READY: move the mouse up and down to aim up and down
// It sits on "Aim", the part of the hero that holds the gun, the fire point and the camera
public class AimUpDown : MonoBehaviour
{
    public float mouseSpeed = 0.1f;
    public float highest = 35f;
    public float lowest = -20f;

    public float angle;

    void Update()
    {
        angle += Mouse.current.delta.y.ReadValue() * mouseSpeed;
        angle = Mathf.Clamp(angle, lowest, highest);
        transform.localRotation = Quaternion.Euler(-angle, 0, 0);
    }
}
