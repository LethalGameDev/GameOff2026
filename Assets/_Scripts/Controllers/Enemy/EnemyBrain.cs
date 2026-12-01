using System;
using UnityEngine;

[RequireComponent(typeof(WaypointMover))]
public class EnemyBrain : MonoBehaviour
{
    [SerializeField] private EnemyStatsSO _stats;

    private WaypointMover _mover;
    private FlashlightReactor _flashlightReactor;
    private float _moveTimer;

    private void Awake()
    {
        _mover = GetComponent<WaypointMover>();
        _flashlightReactor = GetComponent<FlashlightReactor>();

        if (_flashlightReactor != null && _stats != null)
        {
            if (!_stats.canBeStunned)
            {
                _flashlightReactor.enabled = false;
                return;
            }

            _flashlightReactor.Initialize(_stats.flashTimeToRetreat);
            _flashlightReactor.OnStunned += HandleStunned;
        }
    }

    private void OnDestroy()
    {
        if (_flashlightReactor != null)
            _flashlightReactor.OnStunned -= HandleStunned;
    }

    private void Update()
    {
        if (_stats == null || _stats.aiLevel <= 0) return;

        // Pause movement timer if frozen by flashlight
        if (_flashlightReactor != null && _flashlightReactor.IsBeingFlashed && _stats.freezeWhileFlashed)
            return;

        _moveTimer += Time.deltaTime;
        if (_moveTimer >= _stats.moveCheckInterval)
        {
            _moveTimer = 0f;
            EvaluateMove();
        }
    }


    public static event Action MonsterAttackTrigger;

    private void EvaluateMove()
    {
        if (UnityEngine.Random.Range(1, 21) > _stats.aiLevel) return;

        if (!_mover.IsAtFinalWaypoint)
        {
            _mover.Advance();
        }
        else
        {
            MonsterAttackTrigger?.Invoke();
        }
    }

    private void HandleStunned()
    {
        _moveTimer = 0f;
        _mover.Retreat(_stats.retreatBehavior);
    }
}
