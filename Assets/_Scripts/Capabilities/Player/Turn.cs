using UnityEngine;

[RequireComponent(typeof(CharacterControllerBase))]
public class Turn : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private Transform _headTransform;
    [SerializeField] private float _turnSpeed = 10f;


    [Header("Look Left Setting")]
    [SerializeField] private Vector3 _leftPositionOffset = new Vector3(-0.25f, 0f, 0.1f);
    [SerializeField] private Vector3 _leftRotationOffset = new Vector3(-5f, 0f, 4f);

    [Header("Look Right Setting")]
    [SerializeField] private Vector3 _rightPositionOffset = new Vector3(0.35f, -0.05f, 0f);
    [SerializeField] private Vector3 _rightRotationOffset = new Vector3(5f, 60f, -4f);

    private int _turnDirection;

    private CharacterControllerBase _controller;
    private Vector3 _centerLocalPos;
    private Quaternion _centerLocalRot;

    private void Awake()
    {
        _controller = GetComponent<CharacterControllerBase>();


        if (_headTransform != null)
        {
            _centerLocalPos = _headTransform.localPosition;
            _centerLocalRot = _headTransform.localRotation;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _turnDirection = _controller.OnTurnPressed;

        Vector3 targetPos;
        Quaternion targetRot;

        if (_turnDirection == -1) // left
        {
            targetPos = _centerLocalPos + _leftPositionOffset;
            targetRot = _centerLocalRot * Quaternion.Euler(_leftRotationOffset);
        }
        else if (_turnDirection == 1) // right
        {
            targetPos = _centerLocalPos + _rightPositionOffset;
            targetRot = _centerLocalRot * Quaternion.Euler(_rightRotationOffset);
        }
        else // straight
        {
            targetPos = _centerLocalPos;
            targetRot = _centerLocalRot;
        }

        // Smoothly move and rotate
        float t = 1f - Mathf.Exp(-_turnSpeed * Time.deltaTime);
        _headTransform.localPosition = Vector3.Lerp(_headTransform.localPosition, targetPos, t);
        _headTransform.localRotation = Quaternion.Slerp(_headTransform.localRotation, targetRot, t);
    }
}
