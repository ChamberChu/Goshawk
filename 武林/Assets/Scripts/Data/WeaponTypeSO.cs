using UnityEngine;

/// <summary>
/// 武器類型資料（ScriptableObject）
/// 定義每種武器的基礎屬性
/// </summary>
[CreateAssetMenu(fileName = "New Weapon Type", menuName = "武俠/武器類型")]
public class WeaponTypeSO : ScriptableObject
{
    [Header("基本資訊")]
    [Tooltip("武器名稱")]
    public string weaponName = "新武器";
    
    [Tooltip("武器類別")]
    public WeaponCategory category = WeaponCategory.Fist;
    
    [Tooltip("武器圖示")]
    public Sprite icon;
    
    [Tooltip("武器描述")]
    [TextArea(2, 4)]
    public string description = "";

    [Header("攻擊屬性")]
    [Tooltip("基礎攻擊距離")]
    [Range(0.5f, 10f)]
    public float baseRange = 1.5f;
    
    [Tooltip("基礎攻擊傷害")]
    [Range(1, 100)]
    public int baseDamage = 10;
    
    [Tooltip("攻擊速度（每秒可攻擊次數）")]
    [Range(0.5f, 10f)]
    public float attackSpeed = 2f;

    [Header("判定設定")]
    [Tooltip("判定形狀")]
    public HitboxShape hitboxShape = HitboxShape.Circle;
    
    [Tooltip("判定大小（圓形為半徑，矩形為寬度）")]
    [Range(0.1f, 3f)]
    public float hitboxSize = 0.5f;
    
    [Tooltip("扇形角度（僅 Arc 形狀使用）")]
    [Range(30f, 180f)]
    public float arcAngle = 90f;
    
    [Tooltip("矩形長度（僅 Rectangle 形狀使用）")]
    [Range(0.5f, 5f)]
    public float rectangleLength = 1f;

    [Header("切換設定")]
    [Tooltip("從其他武器切換到此武器的硬直時間")]
    [Range(0f, 1f)]
    public float switchDelay = 0.3f;

    /// <summary>
    /// 計算攻擊冷卻時間
    /// </summary>
    public float AttackCooldown => 1f / attackSpeed;

    /// <summary>
    /// 判斷是否與另一個武器同類別（可快速切換）
    /// </summary>
    public bool IsSameCategory(WeaponTypeSO other)
    {
        if (other == null) return false;
        return category == other.category;
    }
}
