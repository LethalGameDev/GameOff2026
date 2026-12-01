using System;
using UnityEngine;

public class FlashlightReactor : MonoBehaviour, IFlashlightable
{
    private float _requiredTime = 1.5f;
    private float _currentProgress;

    public bool IsBeingFlashed { get; private set; }
    public event Action OnStunned;

    public void Initialize(float timeToRetreat)
    {
        _requiredTime = timeToRetreat;
    }

    // Update is called once per frame
    void Update()
    {
        if (IsBeingFlashed)
        {
            _currentProgress += Time.deltaTime;

            if (_currentProgress >= _requiredTime)
            {
                //Debug.Log($"[Flashlight] {name} stunned. Retreating...");
                _currentProgress = 0f;
                IsBeingFlashed = false;
                OnStunned?.Invoke();
            }
        }
        else if (_currentProgress > 0f)
        {
            _currentProgress = Mathf.Max(0f, _currentProgress - Time.deltaTime);
        }
    }

    public void OnFlashedEnter()
    {
        if (!enabled) return;

        //Debug.Log($"[Flashlight] Beam hit {name}");

        IsBeingFlashed = true;
    }

    public void OnFlashedExit()
    {
        if (!enabled) return;

        IsBeingFlashed = false;
    }

    public void OnFlashedStay()
    {
        IsBeingFlashed = true;
    }


}
