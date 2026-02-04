using UnityEngine;

/// <summary>
/// 戰鬥平衡全局配置
/// 所有武學類型的點數都通過這裡的曲線轉換為實際數值
/// 修改這裡可以全局調整戰鬥節奏
/// </summary>
[CreateAssetMenu(fileName = "CombatBalanceConfig", menuName = "武林/戰鬥平衡配置")]
public class CombatBalanceConfig : ScriptableObject
{
    [Header("=== 基準參考值 ===")]
    [Tooltip("角色基礎移動速度（用於計算相對距離）")]
    public float baseMovementSpeed = 8f;
    
    [Tooltip("角色高度（用於計算比例）")]
    public float characterHeight = 2f;
    
    [Header("=== 距離轉換 ===")]
    [Tooltip("最短攻擊距離（點數=5）")]
    public float minRange = 1f;
    
    [Tooltip("最長攻擊距離（點數=30）")]
    public float maxRange = 6f;
    
    [Tooltip("距離曲線（X=點數0-1，Y=輸出0-1）")]
    public AnimationCurve rangeCurve = AnimationCurve.Linear(0, 0, 1, 1);
    
    [Header("=== 攻速轉換 ===")]
    [Tooltip("最慢攻擊冷卻（點數=5）")]
    public float slowestCooldown = 2f;
    
    [Tooltip("最快攻擊冷卻（點數=30）")]
    public float fastestCooldown = 0.2f;
    
    [Tooltip("攻速曲線")]
    public AnimationCurve speedCurve = AnimationCurve.Linear(0, 0, 1, 1);
    
    [Header("=== 傷害轉換 ===")]
    [Tooltip("最低基礎傷害（點數=5）")]
    public float minDamage = 8f;
    
    [Tooltip("最高基礎傷害（點數=30）")]
    public float maxDamage = 60f;
    
    [Tooltip("傷害曲線")]
    public AnimationCurve damageCurve = AnimationCurve.Linear(0, 0, 1, 1);
    
    [Header("=== 真氣消耗轉換 ===")]
    [Tooltip("最高真氣消耗（效率點數=5，最不省）")]
    public float maxZhenQiCost = 20f;
    
    [Tooltip("最低真氣消耗（效率點數=20，最省）")]
    public float minZhenQiCost = 2f;
    
    [Header("=== 特殊能力轉換 ===")]
    [Tooltip("對空加成上限（%）")]
    public float maxAntiAirBonus = 150f;
    
    [Tooltip("控制時長加成上限（%）")]
    public float maxControlBonus = 150f;
    
    [Tooltip("最大破防值")]
    public float maxGuardBreak = 50f;
    
    [Tooltip("最大連段視窗（秒）")]
    public float maxComboWindow = 1f;
    
    [Tooltip("最小連段視窗（秒）")]
    public float minComboWindow = 0.15f;
    
    [Header("=== 全局倍率 ===")]
    [Tooltip("全局傷害倍率（用於快速調整難度）")]
    [Range(0.5f, 2f)]
    public float globalDamageMultiplier = 1f;
    
    [Tooltip("全局攻速倍率")]
    [Range(0.5f, 2f)]
    public float globalSpeedMultiplier = 1f;
    
    [Tooltip("全局距離倍率")]
    [Range(0.5f, 2f)]
    public float globalRangeMultiplier = 1f;

    /// <summary>
    /// 將點數（5-30）轉換為 0-1 的標準化值
    /// </summary>
    private float NormalizePoints(int points, int min = 5, int max = 30)
    {
        return Mathf.Clamp01((points - min) / (float)(max - min));
    }
    
    /// <summary>
    /// 將特殊能力點數（0-20）轉換為 0-1
    /// </summary>
    private float NormalizeSpecialPoints(int points)
    {
        return Mathf.Clamp01(points / 20f);
    }

    /// <summary>
    /// 計算實際攻擊距離
    /// </summary>
    public float CalculateRange(int rangePoints)
    {
        float normalized = NormalizePoints(rangePoints);
        float curved = rangeCurve.Evaluate(normalized);
        return Mathf.Lerp(minRange, maxRange, curved) * globalRangeMultiplier;
    }
    
    /// <summary>
    /// 計算實際攻擊冷卻
    /// </summary>
    public float CalculateCooldown(int speedPoints)
    {
        float normalized = NormalizePoints(speedPoints);
        float curved = speedCurve.Evaluate(normalized);
        // 反向：點數越高，冷卻越短
        return Mathf.Lerp(slowestCooldown, fastestCooldown, curved) / globalSpeedMultiplier;
    }
    
    /// <summary>
    /// 計算實際傷害
    /// </summary>
    public float CalculateDamage(int damagePoints)
    {
        float normalized = NormalizePoints(damagePoints);
        float curved = damageCurve.Evaluate(normalized);
        return Mathf.Lerp(minDamage, maxDamage, curved) * globalDamageMultiplier;
    }
    
    /// <summary>
    /// 計算真氣消耗
    /// </summary>
    public float CalculateZhenQiCost(int efficiencyPoints)
    {
        float normalized = NormalizePoints(efficiencyPoints, 5, 20);
        // 反向：效率越高，消耗越低
        return Mathf.Lerp(maxZhenQiCost, minZhenQiCost, normalized);
    }
    
    /// <summary>
    /// 計算對空加成
    /// </summary>
    public float CalculateAntiAirBonus(int antiAirPoints)
    {
        return NormalizeSpecialPoints(antiAirPoints) * maxAntiAirBonus;
    }
    
    /// <summary>
    /// 計算控制加成
    /// </summary>
    public float CalculateControlBonus(int controlPoints)
    {
        return NormalizeSpecialPoints(controlPoints) * maxControlBonus;
    }
    
    /// <summary>
    /// 計算破防值
    /// </summary>
    public float CalculateGuardBreak(int guardBreakPoints)
    {
        return NormalizeSpecialPoints(guardBreakPoints) * maxGuardBreak;
    }
    
    /// <summary>
    /// 計算連段視窗
    /// </summary>
    public float CalculateComboWindow(int comboPoints)
    {
        float normalized = NormalizeSpecialPoints(comboPoints);
        return Mathf.Lerp(minComboWindow, maxComboWindow, normalized);
    }

    /// <summary>
    /// 從武學類型計算完整的實戰數值
    /// </summary>
    public MartialStats CalculateStats(MartialTypeSO type)
    {
        if (type == null) return MartialStats.GetDefault();
        
        return new MartialStats
        {
            attackRange = CalculateRange(type.range),
            attackCooldown = CalculateCooldown(type.speed),
            attackSpeedMultiplier = 1f + (NormalizePoints(type.speed) * 0.5f), // 1.0 - 1.5
            baseDamage = CalculateDamage(type.damage),
            zhenQiCost = CalculateZhenQiCost(type.efficiency),
            antiAirBonus = CalculateAntiAirBonus(type.antiAir),
            controlDurationBonus = CalculateControlBonus(type.control),
            guardBreakValue = CalculateGuardBreak(type.guardBreak),
            comboWindow = CalculateComboWindow(type.combo)
        };
    }

    /// <summary>
    /// 取得距離描述（用於 UI）
    /// </summary>
    public string GetRangeDescription(float range)
    {
        float ratio = range / characterHeight;
        if (ratio < 0.75f) return "極近";
        if (ratio < 1.5f) return "近";
        if (ratio < 2.5f) return "中";
        if (ratio < 4f) return "遠";
        return "極遠";
    }
    
    /// <summary>
    /// 取得攻速描述
    /// </summary>
    public string GetSpeedDescription(float cooldown)
    {
        if (cooldown < 0.3f) return "極快";
        if (cooldown < 0.5f) return "快";
        if (cooldown < 0.8f) return "中";
        if (cooldown < 1.2f) return "慢";
        return "極慢";
    }
}
