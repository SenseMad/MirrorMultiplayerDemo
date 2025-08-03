using System;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class InputHandler : IDisposable
{
  public InputSystem_Actions InputActions { get; private set; }

  public Vector2 MoveDirection { get; private set; }

  public bool IsRunning { get; private set; }

  public bool IsControlBlocked { get; private set; }

  public InputHandler()
  {
    InputActions = new();
    InputActions.Enable();

    InputActions.Player.Move.performed += ctx => OnMove(ctx);
    InputActions.Player.Move.canceled += ctx => OnMove(ctx);

    InputActions.Player.Sprint.started += OnRun;
    InputActions.Player.Sprint.canceled += OnRun;
  }

  public void Dispose()
  {
    InputActions.Player.Move.performed -= ctx => OnMove(ctx);
    InputActions.Player.Move.canceled -= ctx => OnMove(ctx);

    InputActions.Player.Sprint.started -= OnRun;
    InputActions.Player.Sprint.canceled -= OnRun;

    InputActions.Disable();
    InputActions.Dispose();
  }

  public void SetCursor(bool parValue)
  {
    Cursor.visible = parValue;
    Cursor.lockState = parValue ? CursorLockMode.None : CursorLockMode.Locked;
  }

  private void OnMove(InputAction.CallbackContext ctx)
  {
    MoveDirection = IsControlBlocked ? Vector2.zero : ctx.ReadValue<Vector2>();
  }

  public Vector2 Look()
  {
    return InputActions.Player.Look.ReadValue<Vector2>();
  }

  private void OnRun(InputAction.CallbackContext context)
  {
    switch (context.phase)
    {
      case InputActionPhase.Started:
        IsRunning = true;
        break;
      case InputActionPhase.Canceled:
        IsRunning = false;
        break;
    }
  }
}