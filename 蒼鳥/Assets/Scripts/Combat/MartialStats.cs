using UnityEngine;

/// <summary>
/// 將武學類型的點數轉換為實際遊戲數值
/// </summary>
[System.Serializable]
public class MartialStats
{
    [Header("距離相關")]
    [Tooltip("實際攻擊距離（單位）")]
    public float attackRange;
    
    [Header("速度相關")]
    [Tooltip("攻擊間隔（秒）")]
    public float attackCooldown;
    
    [Tooltip("攻擊動畫速度倍率")]
    public float attackSpeedMultiplier;
    
    [Header("傷害相關")]
    [Tooltip("基礎傷害值")]
    public float baseDamage;
    
    [Header("消耗相關")]
    [Tooltip("每次攻擊真氣消耗")]
    public float zhenQiCost;
    
    [Header("特殊能力")]
    [Tooltip("對空傷害加成（%）")]
    public float antiAirBonus;
    
    [Tooltip("控制效果持續時間加成（%）")]
    public float controlDurationBonus;
    
    [Tooltip("破防值")]
    public float guardBreakValue;
    
    [Tooltip("連段視窗時間（秒）")]
    public float comboWindow;

    /// <summary>
    /// 從 MartialTypeSO 計算實際數值（使用預設轉換）
    /// 建議使用 CombatBalanceConfig.CalculateStats() 以獲得更精確的控制
    /// </summary>
    public static MartialStats FromType(MartialTypeSO type)
    {
        if (type == null) return GetDefault();
        
        return new MartialStats
        {
            // 距離：5-30 點 → 1-6 單位
            attackRange = Mathf.Lerp(1f, 6f, (type.range - 5f) / 25f),
            
            // 速度：5-30 點 → 2.0-0.2 秒冷卻（反向，點數越高越快）
            attackCooldown = Mathf.Lerp(2f, 0.2f, (type.speed - 5f) / 25f),
            
            // 動畫速度：5-30 點 → 0.8-1.5 倍
            attackSpeedMultiplier = Mathf.Lerp(0.8f, 1.5f, (type.speed - 5f) / 25f),
            
            // 傷害：5-30 點 → 8-60 基礎傷害
            baseDamage = Mathf.Lerp(8f, 60f, (type.damage - 5f) / 25f),
            
            // 真氣消耗：5-20 點 → 20-2 消耗（反向，效率越高消耗越低）
            zhenQiCost = Mathf.Lerp(20f, 2f, (type.efficiency - 5f) / 15f),
            
            // 對空加成：0-20 點 → 0-150% 加成
            antiAirBonus = type.antiAir * 7.5f,
            
            // 控制時長加成：0-20 點 → 0-150% 加成
            controlDurationBonus = type.control * 7.5f,
            
            // 破防值：0-20 點 → 0-50 破防
            guardBreakValue = type.guardBreak * 2.5f,
            
            // 連段視窗：0-20 點 → 0.15-1.0 秒
            comboWindow = Mathf.Lerp(0.15f, 1f, type.combo / 20f)
        };
    }

    /// <summary>
    /// 取得預設數值
    /// </summary>
    public static MartialStats GetDefault()
    {
        return new MartialStats
        {
            attackRange = 2f,
            attackCooldown = 0.8f,
            attackSpeedMultiplier = 1f,
            baseDamage = 25f,
            zhenQiCost = 8f,
            antiAirBonus = 0f,
            controlDurationBonus = 0f,
            guardBreakValue = 10f,
            comboWindow = 0.4f
        };
    }

    /// <summary>
    /// 顯示數值摘要
    /// </summary>
    public override string ToString()
    {
        return $"距離:{attackRange:F1} 冷卻:{attackCooldown:F2}s 傷害:{baseDamage:F0} 消耗:{zhenQiCost:F0}";
    }
}
