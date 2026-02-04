using UnityEngine;

/// <summary>
/// 武功套路資料（ScriptableObject）
/// 定義每個武功秘笈的屬性和效果
/// </summary>
[CreateAssetMenu(fileName = "New Martial Style", menuName = "武俠/武功套路")]
public class MartialStyleSO : ScriptableObject
{
    [Header("基本資訊")]
    [Tooltip("武功名稱")]
    public string styleName = "新武功";
    
    [Tooltip("所屬武器類型")]
    public WeaponTypeSO weaponType;
    
    [Tooltip("武功圖示")]
    public Sprite icon;
    
    [Tooltip("武功描述")]
    [TextArea(3, 5)]
    public string description = "";
    
    [Tooltip("武功等級（1-10）")]
    [Range(1, 10)]
    public int level = 1;

    [Header("屬性修正")]
    [Tooltip("攻擊距離倍率（1.0 = 100%）")]
    [Range(0.1f, 3f)]
    public float rangeMultiplier = 1f;
    
    [Tooltip("攻擊傷害倍率")]
    [Range(0.1f, 5f)]
    public float damageMultiplier = 1f;
    
    [Tooltip("攻擊速度倍率")]
    [Range(0.1f, 3f)]
    public float speedMultiplier = 1f;
    
    [Tooltip("判定範圍倍率")]
    [Range(0.1f, 3f)]
    public float hitboxMultiplier = 1f;

    [Header("連段設定")]
    [Tooltip("最大連擊數")]
    [Range(1, 10)]
    public int maxComboCount = 1;
    
    [Tooltip("連段窗口時間（秒）- 在此時間內可接下一段")]
    [Range(0.1f, 2f)]
    public float comboWindowTime = 0.5f;
    
    [Tooltip("每段攻擊的傷害倍率（相對於基礎傷害）")]
    public float[] comboDamageMultipliers = new float[] { 1f };
    
    [Tooltip("每段攻擊的距離倍率")]
    public float[] comboRangeMultipliers = new float[] { 1f };

    [Header("特殊效果")]
    [Tooltip("是否有特殊狀態效果")]
    public bool hasStatusEffect = false;
    
    [Tooltip("狀態效果類型")]
    public StatusEffectType statusEffect = StatusEffectType.None;
    
    [Tooltip("狀態效果持續時間")]
    [Range(0f, 10f)]
    public float statusDuration = 2f;
    
    [Tooltip("狀態效果強度")]
    [Range(0f, 1f)]
    public float statusIntensity = 0.5f;

    [Header("擊飛設定")]
    [Tooltip("失衡力 - 每次攻擊累積的失衡值")]
    [Range(0f, 100f)]
    public float staggerPower = 10f;
    
    [Tooltip("擊飛力 - 觸發擊飛後飛行的距離")]
    [Range(0f, 10f)]
    public float launchPower = 2f;
    
    [Tooltip("強制擊飛力 - 是否無視累積直接擊飛")]
    public bool forceLaunch = false;
    
    [Tooltip("每段連擊的失衡力倍率")]
    public float[] comboStaggerMultipliers = new float[] { 1f };

    [Header("維度設定")]
    [Tooltip("攻擊可命中的維度")]
    public AttackDimension attackDimension = AttackDimension.GroundAndLowAir;
    
    [Tooltip("每段連擊的維度（如果不設定則使用預設）")]
    public AttackDimension[] comboDimensions;
    
    [Tooltip("特殊攻擊的維度")]
    public AttackDimension specialAttackDimension = AttackDimension.All;

    [Header("右鍵特殊攻擊")]
    [Tooltip("右鍵攻擊類型")]
    public SpecialAttackType specialAttackType = SpecialAttackType.Block;
    
    [Tooltip("右鍵攻擊傷害倍率（相對於基礎傷害）")]
    [Range(0f, 5f)]
    public float specialDamageMultiplier = 1.5f;
    
    [Tooltip("右鍵攻擊距離倍率")]
    [Range(0.5f, 3f)]
    public float specialRangeMultiplier = 1.2f;
    
    [Tooltip("右鍵攻擊冷卻時間")]
    [Range(0.5f, 10f)]
    public float specialCooldown = 2f;
    
    [Tooltip("右鍵特殊攻擊的失衡力倍率")]
    [Range(0f, 5f)]
    public float specialStaggerMultiplier = 2f;
    
    [Tooltip("右鍵特殊攻擊是否強制擊飛")]
    public bool specialForceLaunch = false;

    /// <summary>
    /// 計算實際攻擊距離
    /// </summary>
    public float GetActualRange(int comboIndex = 0)
    {
        if (weaponType == null) return 1f;
        
        float comboMultiplier = 1f;
        if (comboIndex < comboRangeMultipliers.Length)
        {
            comboMultiplier = comboRangeMultipliers[comboIndex];
        }
        
        return weaponType.baseRange * rangeMultiplier * comboMultiplier;
    }

    /// <summary>
    /// 計算實際傷害
    /// </summary>
    public int GetActualDamage(int comboIndex = 0)
    {
        if (weaponType == null) return 10;
        
        float comboMultiplier = 1f;
        if (comboIndex < comboDamageMultipliers.Length)
        {
            comboMultiplier = comboDamageMultipliers[comboIndex];
        }
        
        return Mathf.RoundToInt(weaponType.baseDamage * damageMultiplier * comboMultiplier);
    }

    /// <summary>
    /// 計算實際攻擊冷卻
    /// </summary>
    public float GetActualCooldown()
    {
        if (weaponType == null) return 0.5f;
        return weaponType.AttackCooldown / speedMultiplier;
    }

    /// <summary>
    /// 計算實際判定大小
    /// </summary>
    public float GetActualHitboxSize()
    {
        if (weaponType == null) return 0.5f;
        return weaponType.hitboxSize * hitboxMultiplier;
    }

    /// <summary>
    /// 計算實際失衡力
    /// </summary>
    public float GetActualStaggerPower(int comboIndex = 0)
    {
        float comboMultiplier = 1f;
        if (comboIndex < comboStaggerMultipliers.Length)
        {
            comboMultiplier = comboStaggerMultipliers[comboIndex];
        }
        return staggerPower * comboMultiplier;
    }

    /// <summary>
    /// 計算特殊攻擊的失衡力
    /// </summary>
    public float GetSpecialStaggerPower()
    {
        return staggerPower * specialStaggerMultiplier;
    }

    /// <summary>
    /// 取得攻擊維度
    /// </summary>
    public AttackDimension GetAttackDimension(int comboIndex = 0)
    {
        // 如果有設定連段維度，使用連段維度
        if (comboDimensions != null && comboIndex < comboDimensions.Length && comboDimensions[comboIndex] != AttackDimension.None)
        {
            return comboDimensions[comboIndex];
        }
        
        // 否則使用預設維度
        return attackDimension;
    }
}

/// <summary>
/// 狀態效果類型
/// </summary>
public enum StatusEffectType
{
    None,           // 無
    Slow,           // 減速
    Stun,           // 暈眩
    Bleed,          // 流血
    Poison,         // 中毒
    Burn,           // 燃燒
    Freeze,         // 冰凍
    Knockback       // 擊退
}

/// <summary>
/// 特殊攻擊類型
/// </summary>
public enum SpecialAttackType
{
    Block,          // 防禦
    Counter,        // 反擊
    ChargeAttack,   // 蓄力攻擊
    RangedAttack,   // 遠程攻擊
    AreaAttack,     // 範圍攻擊
    Dash            // 衝刺攻擊
}
