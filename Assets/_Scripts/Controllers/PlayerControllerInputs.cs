using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "PlayerController", menuName = "InputController/PlayerController")]
public class PlayerControllerInputs : PlayerInputSO
{
    private PlayerInputActions _inputActions;

    private int _turnDirection;
    private bool _isFlashlightOn;

    private void OnEnable()
    {
        _inputActions = new PlayerInputActions();

        //_inputActions.Gameplay.Enable();

        _inputActions.Gameplay.Disable();


        GameEvents.OnGameplayEnabled += HandleGameplayEnabled;


        _inputActions.Gameplay.Turn.performed += OnTurnPerformed;
        _inputActions.Gameplay.Turn.canceled += OnTurnCanceled;

        _inputActions.Gameplay.Flashlight.started += OnFlashlightPressed;
        _inputActions.Gameplay.Flashlight.canceled += OnFlashlightReleased;

    }

    private void OnDisable()
    {
        _inputActions.Gameplay.Disable();

        GameEvents.OnGameplayEnabled -= HandleGameplayEnabled;

        _inputActions.Gameplay.Turn.performed -= OnTurnPerformed;
        _inputActions.Gameplay.Turn.canceled -= OnTurnCanceled;

        _inputActions.Gameplay.Flashlight.started -= OnFlashlightPressed;
        _inputActions.Gameplay.Flashlight.canceled -= OnFlashlightReleased;

        _inputActions = null;

    }

    #region Private Methods

    #region Turn Methods
    private void OnTurnPerformed(InputAction.CallbackContext context)
    {
        _turnDirection = Mathf.RoundToInt(context.ReadValue<float>());
    }

    private void OnTurnCanceled(InputAction.CallbackContext context)
    {
        _turnDirection = 0;
    }
    #endregion

    #region Flashlight Methods
    private void OnFlashlightPressed(InputAction.CallbackContext ctx)
    {
        _isFlashlightOn = true; 
    }

    private void OnFlashlightReleased(InputAction.CallbackContext ctx) 
    {
        _isFlashlightOn = false; 
    }
    #endregion


    #endregion

    #region Public Methods

    public override int RetrieveTurnInput(GameObject gameObject)
    {
        return _turnDirection;
    }

    public override bool RetriveFlashlightInput(GameObject gameObject)
    {
        return _isFlashlightOn;
    }


    public void EnableInput()
    {
        _inputActions?.Gameplay.Enable();
    }

    public void HandleGameplayEnabled(bool enabled)
    {
        if (enabled)
            _inputActions.Gameplay.Enable();
        else
            _inputActions.Gameplay.Disable();
    }

    #endregion
}
