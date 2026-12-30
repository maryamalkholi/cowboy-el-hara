using UnityEngine;
using UnityEngine.InputSystem;

// DAY 1 - LESSON 2: left click makes a new bullet
public class PlayerShooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            // Instantiate = make a copy of the Prefab
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        }
    }
}
