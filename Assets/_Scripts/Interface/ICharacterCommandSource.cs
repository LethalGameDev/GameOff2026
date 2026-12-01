using UnityEngine;

public interface ICharacterCommandSource
{
    int OnTurnPressed { get; }

    bool OnFlashlightPressed { get; }
}
