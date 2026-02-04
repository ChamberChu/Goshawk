using UnityEngine;

/// <summary>
/// 可受傷害的物件介面
/// 任何可以被攻擊的物件都應該實作這個介面
/// </summary>
public interface IDamageable
{
    /// <summary>
    /// 當前生命值
    /// </summary>
    int CurrentHealth { get; }
    
    /// <summary>
    /// 最大生命值
    /// </summary>
    int MaxHealth { get; }
    
    /// <summary>
    /// 是否存活
    /// </summary>
    bool IsAlive { get; }
    
    /// <summary>
    /// 受到傷害
    /// </summary>
    /// <param name="damage">傷害值</param>
    /// <param name="knockbackDirection">擊退方向</param>
    void TakeDamage(int damage, Vector2 knockbackDirection);
    
    /// <summary>
    /// 死亡時觸發
    /// </summary>
    event System.Action OnDeath;
    
    /// <summary>
    /// 受傷時觸發
    /// </summary>
    event System.Action<int> OnDamaged;
}
