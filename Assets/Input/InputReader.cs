using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class InputReader : MonoBehaviour
{
    private InputMap input;

    public Vector2 MoveValue { get; private set; }

    private void Awake()
    {
        if (input == null)
        {
            input = new InputMap();
        }
    }

    private void OnEnable()
    {
        input.Enable();

        input.Gameplay.Move.performed += OnMove;
        input.Gameplay.Move.canceled += OnMove;
    }

    private void OnDisable()
    {
        input.Gameplay.Move.performed -= OnMove;
        input.Gameplay.Move.canceled -= OnMove;

        input.Disable();
    }

    #region Movement

    private void OnMove(InputAction.CallbackContext context)
    {
        MoveValue = context.ReadValue<Vector2>();
    }

    #endregion

}
