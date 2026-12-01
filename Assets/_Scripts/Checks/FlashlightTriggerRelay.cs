using UnityEngine;

[RequireComponent(typeof(Collider))]
public class FlashlightTriggerRelay : MonoBehaviour
{
    [SerializeField] private Flashlight _flashlight;

    private void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other) => _flashlight?.HandleTriggerEnter(other);
    private void OnTriggerStay(Collider other) => _flashlight?.HandleTriggerStay(other);
    private void OnTriggerExit(Collider other) => _flashlight?.HandleTriggerExit(other);
}
