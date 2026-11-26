using System;
using UnityEngine;

public class GameInput : MonoBehaviour
{
  private InputSystem_Actions inputSystemActions;
  public event Action OnInteractAction;

  public void OnEnable()
  {
    inputSystemActions = new InputSystem_Actions();
    inputSystemActions.Player.Enable();

    inputSystemActions.Player.Interact.performed += Interact_performed;

  }


  private void Interact_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
  {
    OnInteractAction?.Invoke();
  }

   public void OnDisable()
  {
    inputSystemActions.Player.Interact.performed -= Interact_performed;

    inputSystemActions.Player.Disable();
  }

  
  public Vector2 GetVectorPosition()
  {
    Vector2 VectorPosition = inputSystemActions.Player.Move.ReadValue<Vector2>();

    VectorPosition = VectorPosition.normalized;

    return VectorPosition;
  }
}
