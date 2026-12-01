using UnityEngine;

[RequireComponent(typeof(WaypointMover), typeof(Animator))]
public class MonsterPoseController : MonoBehaviour
{

    private WaypointMover _mover;
    private Animator _animator;
    private static readonly int PoseIndexHash = Animator.StringToHash("PoseIndex");

    private void Awake()
    {
        _mover = GetComponent<WaypointMover>();
        _animator = GetComponent<Animator>();
        _mover.OnWaypointChanged += HandlePoseChanged;
    }

    private void OnDestroy()
    {
        _mover.OnWaypointChanged -= HandlePoseChanged;
    }

    private void HandlePoseChanged(int poseIndex)
    {
        _animator.SetInteger(PoseIndexHash, poseIndex);
    }
}
