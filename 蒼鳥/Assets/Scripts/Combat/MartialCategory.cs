/// <summary>
/// 武學類型分類
/// 對應設計文件：_GameDesign/10_武器武學分類.md
/// </summary>
public enum MartialCategory
{
    // ===== 拳系（空手）=====
    
    /// <summary>拳法 - 基礎連段型</summary>
    Fist,
    
    /// <summary>指法 - 控制專精</summary>
    Finger,
    
    /// <summary>掌法 - 內力輸出</summary>
    Palm,
    
    /// <summary>腿法 - 距離優勢</summary>
    Leg,
    
    // ===== 兵器系（持械）=====
    
    /// <summary>劍法 - 均衡典範</summary>
    Sword,
    
    /// <summary>刀法 - 剛猛破防</summary>
    Saber,
    
    /// <summary>短兵 - 極速連段</summary>
    Dagger,
    
    /// <summary>棍法 - 範圍控場</summary>
    Staff,
    
    // ===== 長兵系（遠程）=====
    
    /// <summary>槍法 - 對空之王</summary>
    Spear,
    
    /// <summary>索兵 - 範圍牽制</summary>
    Chain,
    
    /// <summary>暗器 - 多變控制</summary>
    Hidden,
    
    /// <summary>弓箭 - 極限狙擊</summary>
    Bow
}

/// <summary>
/// 武學大類
/// </summary>
public enum MartialType
{
    /// <summary>拳系 - 空手</summary>
    Unarmed,
    
    /// <summary>兵器系 - 持械近戰</summary>
    Melee,
    
    /// <summary>長兵系 - 遠程</summary>
    Ranged
}
