using UnityEngine;

public abstract class PlayerInputSO : ScriptableObject
{
    public abstract int RetrieveTurnInput(GameObject gameObject);
    public abstract bool RetriveFlashlightInput(GameObject gameObject);
}
