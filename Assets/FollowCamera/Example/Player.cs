using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private float force = 5;
    [SerializeField] private InputActionReference move;
    private Vector2 input;


    private void OnEnable()
    {
        move.action.performed += Move;
        move.action.canceled += Move;
        move.action.Enable();
    }

    private void OnDisable()
    {
        move.action.Disable();
        move.action.performed -= Move;
        move.action.canceled -= Move;
    }

    private void Move(InputAction.CallbackContext context)
    {
        input = context.ReadValue<Vector2>();
        if (input.x < 0)
        {
            transform.rotation = Quaternion.LookRotation(Vector3.back);
        }
        else if (input.x > 0)
        {
            transform.rotation = Quaternion.identity;
        }
    }

    private void FixedUpdate()
    {
        body.AddForce(input * force);
    }
}
