using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

/// <summary>
/// 戰鬥測試控制器
/// 在遊戲中快速切換武學類型，測試平衡
/// </summary>
public class CombatTestController : MonoBehaviour
{
    [Header("武學類型（拖入 ScriptableObject）")]
    [Tooltip("可切換的武學類型列表")]
    [SerializeField] private List<MartialTypeSO> martialTypes = new List<MartialTypeSO>();
    
    [Header("平衡配置")]
    [Tooltip("全局平衡配置")]
    [SerializeField] private CombatBalanceConfig balanceConfig;
    
    [Header("當前狀態")]
    [SerializeField] private int currentIndex = 0;
    [SerializeField] private MartialTypeSO currentType;
    
    // 元件參考
    private PlayerAttack playerAttack;
    
    // 計算後的數值（顯示用）
    private MartialStats currentStats;

    private void Awake()
    {
        playerAttack = GetComponent<PlayerAttack>();
    }

    private void Start()
    {
        // 如果有武學類型，套用第一個
        if (martialTypes.Count > 0)
        {
            ApplyMartialType(0);
        }
    }

    private void Update()
    {
        HandleInput();
    }

    /// <summary>
    /// 處理切換輸入
    /// </summary>
    private void HandleInput()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        // 數字鍵 1-9 切換武學
        for (int i = 0; i < 9 && i < martialTypes.Count; i++)
        {
            Key key = Key.Digit1 + i;
            if (keyboard[key].wasPressedThisFrame)
            {
                ApplyMartialType(i);
                return;
            }
        }

        // Q/E 切換上一個/下一個
        if (keyboard.qKey.wasPressedThisFrame)
        {
            SwitchPrevious();
        }
        if (keyboard.eKey.wasPressedThisFrame)
        {
            SwitchNext();
        }

        // R 重新載入當前類型（測試修改後）
        if (keyboard.rKey.wasPressedThisFrame)
        {
            ApplyMartialType(currentIndex);
            Debug.Log("重新載入武學類型！");
        }
    }

    /// <summary>
    /// 切換到上一個
    /// </summary>
    public void SwitchPrevious()
    {
        if (martialTypes.Count == 0) return;
        currentIndex = (currentIndex - 1 + martialTypes.Count) % martialTypes.Count;
        ApplyMartialType(currentIndex);
    }

    /// <summary>
    /// 切換到下一個
    /// </summary>
    public void SwitchNext()
    {
        if (martialTypes.Count == 0) return;
        currentIndex = (currentIndex + 1) % martialTypes.Count;
        ApplyMartialType(currentIndex);
    }

    /// <summary>
    /// 套用武學類型
    /// </summary>
    public void ApplyMartialType(int index)
    {
        if (index < 0 || index >= martialTypes.Count) return;
        
        currentIndex = index;
        currentType = martialTypes[index];
        
        if (currentType == null)
        {
            Debug.LogWarning("武學類型為空！");
            return;
        }

        // 計算實際數值
        if (balanceConfig != null)
        {
            currentStats = balanceConfig.CalculateStats(currentType);
        }
        else
        {
            currentStats = MartialStats.FromType(currentType);
        }

        // 建立 AttackData 並套用
        AttackData attackData = CreateAttackData(currentType, currentStats);
        playerAttack?.SetAttackData(attackData);

        Debug.Log($"切換至：{currentType.displayName}\n" +
                  $"距離:{currentStats.attackRange:F1} " +
                  $"冷卻:{currentStats.attackCooldown:F2}s " +
                  $"傷害:{currentStats.baseDamage:F0} " +
                  $"消耗:{currentStats.zhenQiCost:F0}");
    }

    /// <summary>
    /// 從武學類型建立攻擊資料
    /// </summary>
    private AttackData CreateAttackData(MartialTypeSO type, MartialStats stats)
    {
        // 根據武學類型決定攻擊形狀
        AttackShape shape = CreateShapeForCategory(type.category, stats.attackRange);

        // 計算攻擊時間分配
        float totalTime = stats.attackCooldown;
        float windupRatio = 0.25f;
        float activeRatio = 0.35f;
        float recoveryRatio = 0.40f;

        return new AttackData
        {
            shape = shape,
            damage = stats.baseDamage,
            zhenQiCost = stats.zhenQiCost,
            windupTime = totalTime * windupRatio,
            activeTime = totalTime * activeRatio,
            recoveryTime = totalTime * recoveryRatio,
            knockback = stats.guardBreakValue * 0.1f,
            guardBreak = stats.guardBreakValue,
            targetDimensions = DimensionMask.All
        };
    }

    /// <summary>
    /// 根據武學類型建立對應形狀
    /// </summary>
    private AttackShape CreateShapeForCategory(MartialCategory category, float range)
    {
        switch (category)
        {
            case MartialCategory.Fist:
                return new AttackShape
                {
                    shapeType = AttackShapeType.Arc,
                    range = range,
                    arcAngle = 75f
                };
                
            case MartialCategory.Finger:
                return new AttackShape
                {
                    shapeType = AttackShapeType.Point,
                    range = range,
                    pointRadius = 0.3f
                };
                
            case MartialCategory.Palm:
                return new AttackShape
                {
                    shapeType = AttackShapeType.Cone,
                    range = range,
                    coneStartWidth = 0.6f,
                    coneEndWidth = range * 0.8f
                };
                
            case MartialCategory.Leg:
                return new AttackShape
                {
                    shapeType = AttackShapeType.Arc,
                    range = range,
                    arcAngle = 100f
                };
                
            case MartialCategory.Sword:
                return new AttackShape
                {
                    shapeType = AttackShapeType.Arc,
                    range = range,
                    arcAngle = 90f
                };
                
            case MartialCategory.Saber:
                return new AttackShape
                {
                    shapeType = AttackShapeType.Arc,
                    range = range,
                    arcAngle = 100f
                };
                
            case MartialCategory.Dagger:
                return new AttackShape
                {
                    shapeType = AttackShapeType.Arc,
                    range = range,
                    arcAngle = 60f
                };
                
            case MartialCategory.Staff:
                return new AttackShape
                {
                    shapeType = AttackShapeType.Circle,
                    range = range
                };
                
            case MartialCategory.Spear:
                return new AttackShape
                {
                    shapeType = AttackShapeType.Rectangle,
                    range = range,
                    width = 0.6f
                };
                
            case MartialCategory.Chain:
                return new AttackShape
                {
                    shapeType = AttackShapeType.Ring,
                    range = range,
                    innerRadius = range * 0.4f
                };
                
            case MartialCategory.Hidden:
                return new AttackShape
                {
                    shapeType = AttackShapeType.Line,
                    range = range,
                    lineWidth = 0.4f
                };
                
            case MartialCategory.Bow:
                return new AttackShape
                {
                    shapeType = AttackShapeType.Line,
                    range = range,
                    lineWidth = 0.2f
                };
                
            default:
                return new AttackShape
                {
                    shapeType = AttackShapeType.Arc,
                    range = range,
                    arcAngle = 75f
                };
        }
    }

    private void OnGUI()
    {
        if (currentType == null) return;

        // 顯示當前武學資訊
        GUILayout.BeginArea(new Rect(Screen.width - 320, 10, 310, 300));
        GUILayout.BeginVertical("box");
        
        // 標題
        GUIStyle titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 16;
        titleStyle.fontStyle = FontStyle.Bold;
        GUILayout.Label($"【{currentType.displayName}】", titleStyle);
        GUILayout.Label(currentType.description);
        
        GUILayout.Space(5);
        
        // 點數分配
        GUILayout.Label($"─── 點數（{currentType.TotalPoints}/100）───");
        GUILayout.Label($"距離: {currentType.range}  速度: {currentType.speed}  傷害: {currentType.damage}");
        GUILayout.Label($"效率: {currentType.efficiency}  對空: {currentType.antiAir}  控制: {currentType.control}");
        GUILayout.Label($"破防: {currentType.guardBreak}  連段: {currentType.combo}");
        
        GUILayout.Space(5);
        
        // 實際數值
        GUILayout.Label("─── 實際數值 ───");
        GUILayout.Label($"攻擊距離: {currentStats.attackRange:F2} 單位");
        GUILayout.Label($"攻擊冷卻: {currentStats.attackCooldown:F2} 秒");
        GUILayout.Label($"基礎傷害: {currentStats.baseDamage:F1}");
        GUILayout.Label($"真氣消耗: {currentStats.zhenQiCost:F1}");
        
        GUILayout.Space(5);
        
        // 操作說明
        GUILayout.Label("─── 操作 ───");
        GUILayout.Label("1-9: 切換武學  Q/E: 上/下一個");
        GUILayout.Label("R: 重新載入  左鍵: 攻擊");
        
        GUILayout.EndVertical();
        GUILayout.EndArea();

        // 顯示武學列表
        GUILayout.BeginArea(new Rect(Screen.width - 320, 320, 310, 200));
        GUILayout.BeginVertical("box");
        GUILayout.Label("─── 武學列表 ───");
        
        for (int i = 0; i < martialTypes.Count && i < 12; i++)
        {
            var type = martialTypes[i];
            if (type == null) continue;
            
            string prefix = (i == currentIndex) ? "▶ " : "   ";
            string key = (i < 9) ? $"[{i + 1}]" : "   ";
            GUILayout.Label($"{prefix}{key} {type.displayName}");
        }
        
        GUILayout.EndVertical();
        GUILayout.EndArea();
    }
}
