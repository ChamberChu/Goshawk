using UnityEngine;

/// <summary>
/// 單次攻擊的資料
/// </summary>
[System.Serializable]
public class AttackData
{
    [Header("攻擊形狀")]
    [Tooltip("攻擊判定形狀")]
    public AttackShape shape = AttackShape.DefaultArc;
    
    [Header("基礎數值")]
    [Tooltip("基礎傷害")]
    public float damage = 10f;
    
    [Tooltip("真氣消耗")]
    public float zhenQiCost = 5f;
    
    // 向後相容的屬性
    public float range
    {
        get => shape.range;
        set => shape.range = value;
    }
    
    public float angle
    {
        get => shape.arcAngle;
        set => shape.arcAngle = value;
    }
    
    [Header("時間設定")]
    [Tooltip("前搖時間（按下到判定）")]
    public float windupTime = 0.1f;
    
    [Tooltip("判定持續時間")]
    public float activeTime = 0.15f;
    
    [Tooltip("後搖時間（判定結束到可再次攻擊）")]
    public float recoveryTime = 0.2f;
    
    [Header("特殊效果")]
    [Tooltip("擊退力道")]
    public float knockback = 1f;
    
    [Tooltip("破防值")]
    public float guardBreak = 5f;
    
    [Tooltip("可攻擊的維度層")]
    public DimensionMask targetDimensions = DimensionMask.Ground | DimensionMask.LowAir;
    
    /// <summary>
    /// 總攻擊時間
    /// </summary>
    public float TotalTime => windupTime + activeTime + recoveryTime;
    
    /// <summary>
    /// 預設拳法攻擊（扇形）
    /// </summary>
    public static AttackData DefaultFist => new AttackData
    {
        shape = new AttackShape
        {
            shapeType = AttackShapeType.Arc,
            range = 1.5f,
            arcAngle = 60f
        },
        damage = 10f,
        zhenQiCost = 3f,
        windupTime = 0.08f,
        activeTime = 0.12f,
        recoveryTime = 0.15f,
        knockback = 0.5f,
        guardBreak = 3f,
        targetDimensions = DimensionMask.Ground | DimensionMask.LowAir
    };
    
    /// <summary>
    /// 預設槍法攻擊（矩形刺擊）
    /// </summary>
    public static AttackData DefaultSpear => new AttackData
    {
        shape = new AttackShape
        {
            shapeType = AttackShapeType.Rectangle,
            range = 3.5f,
            width = 0.6f
        },
        damage = 18f,
        zhenQiCost = 6f,
        windupTime = 0.15f,
        activeTime = 0.1f,
        recoveryTime = 0.25f,
        knockback = 1f,
        guardBreak = 8f,
        targetDimensions = DimensionMask.All
    };
    
    /// <summary>
    /// 預設棍法攻擊（圓形橫掃）
    /// </summary>
    public static AttackData DefaultStaff => new AttackData
    {
        shape = new AttackShape
        {
            shapeType = AttackShapeType.Circle,
            range = 2.5f
        },
        damage = 12f,
        zhenQiCost = 8f,
        windupTime = 0.2f,
        activeTime = 0.2f,
        recoveryTime = 0.3f,
        knockback = 2f,
        guardBreak = 10f,
        targetDimensions = DimensionMask.Ground | DimensionMask.LowAir
    };
    
    /// <summary>
    /// 預設索兵攻擊（環形）
    /// </summary>
    public static AttackData DefaultChain => new AttackData
    {
        shape = new AttackShape
        {
            shapeType = AttackShapeType.Ring,
            range = 3f,
            innerRadius = 1.2f
        },
        damage = 14f,
        zhenQiCost = 7f,
        windupTime = 0.25f,
        activeTime = 0.25f,
        recoveryTime = 0.2f,
        knockback = 1.5f,
        guardBreak = 6f,
        targetDimensions = DimensionMask.All
    };
    
    /// <summary>
    /// 預設指法攻擊（點）
    /// </summary>
    public static AttackData DefaultFinger => new AttackData
    {
        shape = new AttackShape
        {
            shapeType = AttackShapeType.Point,
            range = 1.2f,
            pointRadius = 0.25f
        },
        damage = 5f,
        zhenQiCost = 2f,
        windupTime = 0.05f,
        activeTime = 0.08f,
        recoveryTime = 0.1f,
        knockback = 0f,
        guardBreak = 1f,
        targetDimensions = DimensionMask.All
    };
    
    /// <summary>
    /// 預設掌法攻擊（錐形）
    /// </summary>
    public static AttackData DefaultPalm => new AttackData
    {
        shape = new AttackShape
        {
            shapeType = AttackShapeType.Cone,
            range = 2.5f,
            coneStartWidth = 0.8f,
            coneEndWidth = 2f
        },
        damage = 20f,
        zhenQiCost = 10f,
        windupTime = 0.2f,
        activeTime = 0.15f,
        recoveryTime = 0.25f,
        knockback = 3f,
        guardBreak = 12f,
        targetDimensions = DimensionMask.All
    };
    
    /// <summary>
    /// 預設暗器攻擊（線形）
    /// </summary>
    public static AttackData DefaultHidden => new AttackData
    {
        shape = new AttackShape
        {
            shapeType = AttackShapeType.Line,
            range = 6f,
            lineWidth = 0.3f
        },
        damage = 8f,
        zhenQiCost = 4f,
        windupTime = 0.1f,
        activeTime = 0.05f,
        recoveryTime = 0.15f,
        knockback = 0.2f,
        guardBreak = 2f,
        targetDimensions = DimensionMask.All
    };
}

/// <summary>
/// 維度層遮罩
/// </summary>
[System.Flags]
public enum DimensionMask
{
    None = 0,
    Ground = 1 << 0,    // 地
    LowAir = 1 << 1,    // 躍
    HighAir = 1 << 2,   // 翔
    All = Ground | LowAir | HighAir
}
