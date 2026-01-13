using UnityEngine;

[CreateAssetMenu(menuName = "Data/Player", fileName = "PlayerData")]
public class PlayerData : ScriptableObject
{
    [field: SerializeField] public int AttackDistance { get; private set; } = 100;
    [field: SerializeField] public int MaxAttackTargets { get; private set; } = 10;
}