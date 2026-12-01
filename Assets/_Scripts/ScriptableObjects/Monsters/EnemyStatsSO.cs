using UnityEngine;

public enum RetreatBehavior
{
    StepBackOne,
    ReturnToStart 
}


[CreateAssetMenu(fileName = "NewMonsterStats", menuName = "AI/Monster Stats")]
public class EnemyStatsSO : ScriptableObject
{
    [Header("Movement Settings")]
    [Range(0, 20)] public int aiLevel = 10;
    public float moveCheckInterval = 4.5f;

    [Header("Flashlight Resistance")]
    public bool canBeStunned = true;
    public float flashTimeToRetreat = 1.5f;
    public bool freezeWhileFlashed = true;
    public RetreatBehavior retreatBehavior = RetreatBehavior.StepBackOne;

}
