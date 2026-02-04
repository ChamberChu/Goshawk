/// <summary>
/// 武器類別枚舉
/// 定義遊戲中所有武器的大類
/// </summary>
public enum WeaponCategory
{
    /// <summary>
    /// 拳法（空手）
    /// </summary>
    Fist,
    
    /// <summary>
    /// 刀
    /// </summary>
    Blade,
    
    /// <summary>
    /// 劍
    /// </summary>
    Sword,
    
    /// <summary>
    /// 長槍
    /// </summary>
    Spear,
    
    /// <summary>
    /// 暗器
    /// </summary>
    HiddenWeapon
}

/// <summary>
/// 攻擊判定形狀枚舉
/// </summary>
public enum HitboxShape
{
    /// <summary>
    /// 圓形判定（以攻擊終點為圓心）
    /// </summary>
    Circle,
    
    /// <summary>
    /// 扇形判定（以玩家為圓心，指定角度範圍）
    /// </summary>
    Arc,
    
    /// <summary>
    /// 矩形判定（沿攻擊方向延伸）
    /// </summary>
    Rectangle,
    
    /// <summary>
    /// 投射物（飛行中的判定）
    /// </summary>
    Projectile
}
