using System;
using UnityEngine;

public class WaypointMover : MonoBehaviour
{
    [SerializeField] private Transform[] _waypoints;

    public int CurrentIndex { get; private set; }
    public bool IsAtFinalWaypoint => _waypoints != null && CurrentIndex >= _waypoints.Length - 1;

    public event Action<int> OnWaypointChanged; // For anims / audio

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MoveTo(0);
    }
    public void Advance()
    {
        if (!IsAtFinalWaypoint)
        {
            MoveTo(CurrentIndex + 1);
        }

    }

    public void Retreat(RetreatBehavior behavior)
    {
        int targetIndex = behavior == RetreatBehavior.ReturnToStart ? 0 : Mathf.Max(0, CurrentIndex - 1); // Checks Behavior, 0 = ReturnToStart else StepBackOne

        MoveTo(targetIndex);
    }

    public void MoveTo(int index)
    {
        if (_waypoints == null || index < 0 || index >= _waypoints.Length) return;

        CurrentIndex = index;
        transform.SetPositionAndRotation(_waypoints[index].position, _waypoints[index].rotation);
        OnWaypointChanged?.Invoke(CurrentIndex);
    }
}
