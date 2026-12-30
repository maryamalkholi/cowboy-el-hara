using UnityEngine;
using UnityEngine.InputSystem;

// DAY 1 - LESSON 1: walk with WASD and turn with the mouse
public class PlayerMovement : MonoBehaviour
{
    public float speed = 6f;
    public float mouseSpeed = 0.15f;
    public CharacterController controller;

    void Update()
    {
        // 1) INPUT: which keys is the player holding?
        float x = 0;
        float z = 0;

        if (Keyboard.current.wKey.isPressed) z = 1;
        if (Keyboard.current.sKey.isPressed) z = -1;
        if (Keyboard.current.dKey.isPressed) x = 1;
        if (Keyboard.current.aKey.isPressed) x = -1;

        // 2) MOVE: walk in that direction
        Vector3 direction = transform.right * x + transform.forward * z;
        controller.SimpleMove(direction * speed);

        // 3) TURN: rotate with the mouse
        float mouseX = Mouse.current.delta.x.ReadValue();
        transform.Rotate(0, mouseX * mouseSpeed, 0);
    }
}
