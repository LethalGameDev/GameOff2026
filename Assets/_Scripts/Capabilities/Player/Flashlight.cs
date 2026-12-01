using System.Collections.Generic;
using UnityEngine;

[RequireComponent (typeof(CharacterControllerBase))]
public class Flashlight : MonoBehaviour
{
    [SerializeField] private Light _spotLight;
    [SerializeField] private Collider _beamCollider;


    //[SerializeField] private AudioSource _clickAudio;

    private readonly HashSet<IFlashlightable> _litMonsters = new HashSet<IFlashlightable>();

    private CharacterControllerBase _controller;
    private bool _lastState;

    private void Awake()
    {
        _controller = GetComponent<CharacterControllerBase>();

        if (_beamCollider != null)
            _beamCollider.isTrigger = true; // In case I forget.

        SetFlashlightActive(false);
    }


    // Update is called once per frame
    void Update()
    {
        if (_spotLight == null) return;

        bool isOn = _controller.OnFlashlightPressed;

        if (isOn != _lastState)
        {
            _lastState = isOn;
            SetFlashlightActive(isOn);

            //if (_clickAudio != null)
            //{
            //    _clickAudio.pitch = isOn ? 1.05f : 0.92f; //  press : release sound
            //    _clickAudio.Play();
            //}
        }
    }

    private void SetFlashlightActive(bool active)
    {
        if (_spotLight != null)
            _spotLight.enabled = active;

        if (_beamCollider != null)
            _beamCollider.enabled = active;

        // manually notify any monsters that were still in the beam
        if (!active && _litMonsters.Count > 0)
        {
            foreach (var monster in _litMonsters)
            {
                monster?.OnFlashedExit();
            }
            _litMonsters.Clear();
        }
    }

    public void HandleTriggerEnter(Collider other)
    {
        var monster = other.GetComponent<IFlashlightable>();
        if (monster != null && _litMonsters.Add(monster))
        {
            monster.OnFlashedEnter();
        }
    }

    public void HandleTriggerStay(Collider other)
    {
        var monster = other.GetComponent<IFlashlightable>();
        if (monster != null)
        {
            monster.OnFlashedStay();
        }
    }

    public void HandleTriggerExit(Collider other)
    {
        var monster = other.GetComponent<IFlashlightable>();
        if (monster != null && _litMonsters.Remove(monster))
        {
            monster.OnFlashedExit();
        }
    }
}
