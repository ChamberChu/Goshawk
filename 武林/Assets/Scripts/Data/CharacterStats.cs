using UnityEngine;

/// <summary>
/// 角色屬性資料
/// 定義角色的基礎屬性（被攻擊方）
/// </summary>
[System.Serializable]
public class CharacterStats
{
    [Header("生命")]
    [Tooltip("最大生命值")]
    public int maxHealth = 100;

    [Header("失衡相關")]
    [Tooltip("失衡臨界值 - 累積超過此值會被擊飛")]
    [Range(10f, 500f)]
    public float staggerThreshold = 100f;
    
    [Tooltip("韌性值 - 減少受到的失衡力 (0-1，0=無抗性，1=完全免疫)")]
    [Range(0f, 1f)]
    public float tenacityValue = 0f;
    
    [Tooltip("馬步值 - 減少被擊飛的距離 (0-1，0=正常距離，1=完全不飛)")]
    [Range(0f, 1f)]
    public float stanceValue = 0f;

    [Header("失衡恢復")]
    [Tooltip("失衡值自動恢復速度（每秒）")]
    public float staggerRecoveryRate = 20f;
    
    [Tooltip("受擊後多久開始恢復失衡值（秒）")]
    public float staggerRecoveryDelay = 1f;
}
