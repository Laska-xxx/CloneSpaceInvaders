using UnityEngine;

public class EnemyReward : MonoBehaviour
{
    [SerializeField] private int reward = 5;
    public int Reward { get { return reward; } }
}
