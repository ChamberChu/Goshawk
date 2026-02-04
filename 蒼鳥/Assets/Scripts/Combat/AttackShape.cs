using UnityEngine;

/// <summary>
/// 攻擊形狀類型
/// </summary>
public enum AttackShapeType
{
    /// <summary>扇形 - 刀劍揮砍</summary>
    Arc,
    
    /// <summary>圓形 - 旋風、AOE</summary>
    Circle,
    
    /// <summary>矩形 - 刺擊、槍法</summary>
    Rectangle,
    
    /// <summary>線形 - 劍氣、暗器軌跡</summary>
    Line,
    
    /// <summary>環形 - 索兵甩動</summary>
    Ring,
    
    /// <summary>錐形 - 掌風、氣功</summary>
    Cone,
    
    /// <summary>點 - 指法點穴</summary>
    Point
}

/// <summary>
/// 攻擊形狀定義
/// </summary>
[System.Serializable]
public class AttackShape
{
    [Header("形狀類型")]
    public AttackShapeType shapeType = AttackShapeType.Arc;
    
    [Header("通用參數")]
    [Tooltip("主要距離/半徑")]
    public float range = 2f;
    
    [Header("扇形參數 (Arc)")]
    [Tooltip("扇形角度")]
    [Range(0, 360)]
    public float arcAngle = 90f;
    
    [Header("矩形參數 (Rectangle)")]
    [Tooltip("矩形寬度")]
    public float width = 1f;
    
    [Header("線形參數 (Line)")]
    [Tooltip("線條寬度")]
    public float lineWidth = 0.3f;
    
    [Header("環形參數 (Ring)")]
    [Tooltip("內圈半徑")]
    public float innerRadius = 1f;
    
    [Header("錐形參數 (Cone)")]
    [Tooltip("起始寬度")]
    public float coneStartWidth = 0.5f;
    [Tooltip("結束寬度")]
    public float coneEndWidth = 2f;
    
    [Header("點參數 (Point)")]
    [Tooltip("點的判定半徑")]
    public float pointRadius = 0.3f;

    /// <summary>
    /// 檢查一個點是否在攻擊範圍內
    /// </summary>
    /// <param name="origin">攻擊者位置</param>
    /// <param name="forward">攻擊方向</param>
    /// <param name="targetPos">目標位置</param>
    public bool ContainsPoint(Vector3 origin, Vector3 forward, Vector3 targetPos)
    {
        // 將座標壓平到 XZ 平面
        origin.y = 0;
        targetPos.y = 0;
        forward.y = 0;
        forward.Normalize();

        Vector3 toTarget = targetPos - origin;
        float distance = toTarget.magnitude;

        switch (shapeType)
        {
            case AttackShapeType.Arc:
                return CheckArc(forward, toTarget, distance);
                
            case AttackShapeType.Circle:
                return distance <= range;
                
            case AttackShapeType.Rectangle:
                return CheckRectangle(forward, toTarget);
                
            case AttackShapeType.Line:
                return CheckLine(forward, toTarget, distance);
                
            case AttackShapeType.Ring:
                return distance >= innerRadius && distance <= range;
                
            case AttackShapeType.Cone:
                return CheckCone(forward, toTarget, distance);
                
            case AttackShapeType.Point:
                Vector3 pointPos = origin + forward * range;
                return Vector3.Distance(pointPos, targetPos) <= pointRadius;
                
            default:
                return false;
        }
    }

    private bool CheckArc(Vector3 forward, Vector3 toTarget, float distance)
    {
        if (distance > range) return false;
        if (distance < 0.01f) return true; // 在原點上
        
        float angle = Vector3.Angle(forward, toTarget);
        return angle <= arcAngle * 0.5f;
    }

    private bool CheckRectangle(Vector3 forward, Vector3 toTarget)
    {
        // 將 toTarget 轉換到以 forward 為 Z 軸的本地座標
        Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
        
        float forwardDist = Vector3.Dot(toTarget, forward);
        float rightDist = Mathf.Abs(Vector3.Dot(toTarget, right));
        
        return forwardDist >= 0 && forwardDist <= range && rightDist <= width * 0.5f;
    }

    private bool CheckLine(Vector3 forward, Vector3 toTarget, float distance)
    {
        if (distance > range) return false;
        
        // 計算到線的垂直距離
        Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
        float perpDist = Mathf.Abs(Vector3.Dot(toTarget, right));
        float forwardDist = Vector3.Dot(toTarget, forward);
        
        return forwardDist >= 0 && perpDist <= lineWidth * 0.5f;
    }

    private bool CheckCone(Vector3 forward, Vector3 toTarget, float distance)
    {
        if (distance > range) return false;
        
        // 根據距離計算當前位置的寬度
        float t = distance / range;
        float currentWidth = Mathf.Lerp(coneStartWidth, coneEndWidth, t);
        
        Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
        float forwardDist = Vector3.Dot(toTarget, forward);
        float rightDist = Mathf.Abs(Vector3.Dot(toTarget, right));
        
        return forwardDist >= 0 && rightDist <= currentWidth * 0.5f;
    }

    /// <summary>
    /// 預設形狀：扇形（刀劍）
    /// </summary>
    public static AttackShape DefaultArc => new AttackShape
    {
        shapeType = AttackShapeType.Arc,
        range = 2f,
        arcAngle = 90f
    };

    /// <summary>
    /// 預設形狀：圓形（旋風）
    /// </summary>
    public static AttackShape DefaultCircle => new AttackShape
    {
        shapeType = AttackShapeType.Circle,
        range = 2f
    };

    /// <summary>
    /// 預設形狀：矩形（刺擊）
    /// </summary>
    public static AttackShape DefaultRectangle => new AttackShape
    {
        shapeType = AttackShapeType.Rectangle,
        range = 3f,
        width = 0.8f
    };

    /// <summary>
    /// 預設形狀：線形（劍氣）
    /// </summary>
    public static AttackShape DefaultLine => new AttackShape
    {
        shapeType = AttackShapeType.Line,
        range = 5f,
        lineWidth = 0.5f
    };

    /// <summary>
    /// 預設形狀：環形（索兵）
    /// </summary>
    public static AttackShape DefaultRing => new AttackShape
    {
        shapeType = AttackShapeType.Ring,
        range = 3f,
        innerRadius = 1.5f
    };

    /// <summary>
    /// 預設形狀：錐形（掌風）
    /// </summary>
    public static AttackShape DefaultCone => new AttackShape
    {
        shapeType = AttackShapeType.Cone,
        range = 4f,
        coneStartWidth = 0.5f,
        coneEndWidth = 3f
    };

    /// <summary>
    /// 預設形狀：點（指法）
    /// </summary>
    public static AttackShape DefaultPoint => new AttackShape
    {
        shapeType = AttackShapeType.Point,
        range = 1.5f,
        pointRadius = 0.3f
    };
}
