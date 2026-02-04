using UnityEngine;

/// <summary>
/// 戰鬥維度枚舉
/// 定義角色所處的高度層級
/// </summary>
public enum CombatLayer
{
    /// <summary>
    /// 地面 - 正常站立
    /// </summary>
    Ground = 0,
    
    /// <summary>
    /// 躍（低空）- 普通跳躍
    /// </summary>
    LowAir = 1,
    
    /// <summary>
    /// 翔（高空）- 二段跳、輕功
    /// </summary>
    HighAir = 2
}

/// <summary>
/// 攻擊可命中的維度（使用 Flags 可多選）
/// </summary>
[System.Flags]
public enum AttackDimension
{
    /// <summary>
    /// 無（不會命中任何人）
    /// </summary>
    None = 0,
    
    /// <summary>
    /// 可命中地面
    /// </summary>
    Ground = 1 << 0,    // 1
    
    /// <summary>
    /// 可命中躍（低空）
    /// </summary>
    LowAir = 1 << 1,    // 2
    
    /// <summary>
    /// 可命中翔（高空）
    /// </summary>
    HighAir = 1 << 2,   // 4
    
    // 常用組合
    /// <summary>
    /// 地面 + 低空（普通攻擊）
    /// </summary>
    GroundAndLowAir = Ground | LowAir,  // 3
    
    /// <summary>
    /// 低空 + 高空（對空攻擊）
    /// </summary>
    AllAir = LowAir | HighAir,  // 6
    
    /// <summary>
    /// 全部（大範圍攻擊）
    /// </summary>
    All = Ground | LowAir | HighAir  // 7
}

/// <summary>
/// 維度工具類
/// 提供維度相關的輔助方法
/// </summary>
public static class CombatDimensionHelper
{
    /// <summary>
    /// 檢查攻擊是否能命中目標所在的維度
    /// </summary>
    /// <param name="attackDimension">攻擊可命中的維度</param>
    /// <param name="targetLayer">目標所在的維度</param>
    /// <returns>是否能命中</returns>
    public static bool CanHit(AttackDimension attackDimension, CombatLayer targetLayer)
    {
        // 將 CombatLayer 轉換為對應的 AttackDimension flag
        AttackDimension targetFlag = LayerToFlag(targetLayer);
        
        // 使用位元運算檢查
        return (attackDimension & targetFlag) != 0;
    }
    
    /// <summary>
    /// 將 CombatLayer 轉換為 AttackDimension flag
    /// </summary>
    public static AttackDimension LayerToFlag(CombatLayer layer)
    {
        switch (layer)
        {
            case CombatLayer.Ground:
                return AttackDimension.Ground;
            case CombatLayer.LowAir:
                return AttackDimension.LowAir;
            case CombatLayer.HighAir:
                return AttackDimension.HighAir;
            default:
                return AttackDimension.Ground;
        }
    }
    
    /// <summary>
    /// 取得維度的中文名稱
    /// </summary>
    public static string GetLayerName(CombatLayer layer)
    {
        switch (layer)
        {
            case CombatLayer.Ground:
                return "地";
            case CombatLayer.LowAir:
                return "躍";
            case CombatLayer.HighAir:
                return "翔";
            default:
                return "未知";
        }
    }
    
    /// <summary>
    /// 取得攻擊維度的描述
    /// </summary>
    public static string GetDimensionDescription(AttackDimension dimension)
    {
        if (dimension == AttackDimension.None)
            return "無";
        if (dimension == AttackDimension.All)
            return "全範圍";
            
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        
        if ((dimension & AttackDimension.Ground) != 0)
            sb.Append("地");
        if ((dimension & AttackDimension.LowAir) != 0)
            sb.Append("躍");
        if ((dimension & AttackDimension.HighAir) != 0)
            sb.Append("翔");
            
        return sb.ToString();
    }
}
