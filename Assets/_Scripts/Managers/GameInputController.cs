using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInputController : MonoBehaviour
{
    public static event Action OnPauseInput;

    private PlayerInputActions _inputActions;
    private void Awake()
    {
        _inputActions = new PlayerInputActions();
    }
    private void OnEnable()
    {
        _inputActions.UI.Enable();
        _inputActions.UI.Pause.performed += OnPausePerformed;
    }

    private void OnDisable()
    {
        _inputActions.UI.Pause.performed -= OnPausePerformed;
        _inputActions.UI.Disable();
        //_inputActions.Dispose();
    }

    private void OnDestroy()
    {
        _inputActions.Dispose();
    }

    private void OnPausePerformed(InputAction.CallbackContext ctx)
    {
        OnPauseInput?.Invoke();
    }



}
