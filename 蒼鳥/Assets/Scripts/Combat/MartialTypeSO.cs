using UnityEngine;

/// <summary>
/// 武學類型基礎數值
/// 定義每種武學類型的 8 維度點數分配
/// </summary>
[CreateAssetMenu(fileName = "New MartialType", menuName = "武林/武學類型")]
public class MartialTypeSO : ScriptableObject
{
    [Header("基本資訊")]
    [Tooltip("類型分類")]
    public MartialCategory category;
    
    [Tooltip("顯示名稱")]
    public string displayName;
    
    [Tooltip("類型描述")]
    [TextArea(2, 4)]
    public string description;
    
    [Header("數值分配（總計應為 100）")]
    [Range(5, 30)]
    [Tooltip("攻擊距離 - 打多遠")]
    public int range = 15;
    
    [Range(5, 30)]
    [Tooltip("攻擊頻率 - 打多快")]
    public int speed = 15;
    
    [Range(5, 30)]
    [Tooltip("單擊傷害 - 一下多痛")]
    public int damage = 15;
    
    [Range(5, 20)]
    [Tooltip("真氣效率 - 消耗多省（高=省）")]
    public int efficiency = 15;
    
    [Range(0, 20)]
    [Tooltip("對空能力 - 能否打到空中敵人")]
    public int antiAir = 10;
    
    [Range(0, 20)]
    [Tooltip("控制能力 - 暈眩/定身/擊退等")]
    public int control = 10;
    
    [Range(0, 20)]
    [Tooltip("破防能力 - 破盾/破霸體")]
    public int guardBreak = 10;
    
    [Range(0, 20)]
    [Tooltip("連段潛力 - 連技延展性")]
    public int combo = 10;
    
    [Header("特殊設定")]
    [Tooltip("是否需要武器")]
    public bool requiresWeapon = false;
    
    [Tooltip("武學大類")]
    public MartialType martialType = MartialType.Unarmed;
    
    [Tooltip("是否有彈藥限制（暗器、弓箭）")]
    public bool hasAmmo = false;
    
    [Tooltip("彈藥上限")]
    public int maxAmmo = 0;
    
    [Tooltip("是否需要蓄力（弓箭）")]
    public bool requiresCharge = false;

    /// <summary>
    /// 計算總點數
    /// </summary>
    public int TotalPoints => range + speed + damage + efficiency + antiAir + control + guardBreak + combo;
    
    /// <summary>
    /// 檢查點數是否平衡（100 ± 5）
    /// </summary>
    public bool IsBalanced => TotalPoints >= 95 && TotalPoints <= 105;

    /// <summary>
    /// 取得平衡狀態描述
    /// </summary>
    public string BalanceStatus
    {
        get
        {
            int total = TotalPoints;
            if (total < 95) return $"偏弱 ({total}/100)";
            if (total > 105) return $"偏強 ({total}/100)";
            return $"平衡 ({total}/100)";
        }
    }

    private void OnValidate()
    {
        // 在 Inspector 修改時檢查平衡
        if (!IsBalanced)
        {
            Debug.LogWarning($"[{displayName}] 點數不平衡！{BalanceStatus}");
        }
    }
}
