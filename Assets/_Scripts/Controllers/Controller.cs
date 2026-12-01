using UnityEngine;

public class Controller : CharacterControllerBase
{
    public PlayerInputSO input = null;

    public override int OnTurnPressed => input.RetrieveTurnInput(gameObject);
    public override bool OnFlashlightPressed => input.RetriveFlashlightInput(gameObject);


}
