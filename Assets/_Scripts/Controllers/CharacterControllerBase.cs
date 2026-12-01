using UnityEngine;

public abstract class CharacterControllerBase : MonoBehaviour, ICharacterCommandSource
{
    public virtual int OnTurnPressed { get; }

    public virtual bool OnFlashlightPressed { get; set; }
}
