/// <summary>
/// AI 行為狀態
/// </summary>
public enum AIState
{
    /// <summary>待機觀察</summary>
    Idle,
    
    /// <summary>接近目標</summary>
    Approach,
    
    /// <summary>保持距離</summary>
    KeepDistance,
    
    /// <summary>繞行側移</summary>
    Strafe,
    
    /// <summary>攻擊中</summary>
    Attacking,
    
    /// <summary>撤退後退</summary>
    Retreat,
    
    /// <summary>跳躍迴避</summary>
    Jumping,
    
    /// <summary>衝刺突進</summary>
    Dashing,
    
    /// <summary>格擋防禦</summary>
    Blocking,
    
    /// <summary>被擊硬直</summary>
    Staggered,
    
    /// <summary>死亡</summary>
    Dead
}

/// <summary>
/// AI 難度等級
/// </summary>
public enum AIDifficulty
{
    /// <summary>木人樁 - 完全不動</summary>
    Dummy,
    
    /// <summary>簡單 - 只會接近和基礎攻擊</summary>
    Easy,
    
    /// <summary>普通 - 會保持距離、基礎迴避</summary>
    Normal,
    
    /// <summary>困難 - 會跳躍躲避、反擊</summary>
    Hard,
    
    /// <summary>大師 - 完美反應、預判走位</summary>
    Master
}

/// <summary>
/// AI 攻擊模式
/// </summary>
public enum AIAttackPattern
{
    /// <summary>被動 - 等玩家靠近才攻擊</summary>
    Passive,
    
    /// <summary>主動 - 會主動接近攻擊</summary>
    Aggressive,
    
    /// <summary>遠程 - 保持距離，遠程攻擊</summary>
    Ranged,
    
    /// <summary>埋伏 - 等待時機，一擊脫離</summary>
    Ambush
}
