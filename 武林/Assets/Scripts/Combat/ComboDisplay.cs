using UnityEngine;

/// <summary>
/// 連段顯示系統
/// 顯示當前連段數和相關資訊
/// </summary>
public class ComboDisplay : MonoBehaviour
{
    [Header("顯示設定")]
    [Tooltip("是否顯示連段資訊")]
    [SerializeField] private bool showComboInfo = true;
    
    [Tooltip("連段顯示持續時間")]
    [SerializeField] private float displayDuration = 2f;

    // 連段資料
    private int currentCombo;
    private int maxComboReached;
    private float comboDisplayTimer;
    private int totalDamageDealt;
    
    // 元件參考
    private PlayerCombat playerCombat;

    private void Awake()
    {
        playerCombat = GetComponent<PlayerCombat>();
    }

    private void OnEnable()
    {
        if (playerCombat != null)
        {
            playerCombat.OnHit += OnPlayerHit;
            playerCombat.OnComboReset += OnComboReset;
        }
    }

    private void OnDisable()
    {
        if (playerCombat != null)
        {
            playerCombat.OnHit -= OnPlayerHit;
            playerCombat.OnComboReset -= OnComboReset;
        }
    }

    private void Update()
    {
        if (comboDisplayTimer > 0)
        {
            comboDisplayTimer -= Time.deltaTime;
        }
    }

    /// <summary>
    /// 當玩家命中目標時
    /// </summary>
    private void OnPlayerHit(Collider2D[] hits)
    {
        currentCombo += hits.Length;
        maxComboReached = Mathf.Max(maxComboReached, currentCombo);
        comboDisplayTimer = displayDuration;
        
        // 計算造成的傷害（簡化版）
        foreach (var hit in hits)
        {
            // 這裡可以從 IDamageable 取得實際傷害
            totalDamageDealt += 10;
        }
    }

    /// <summary>
    /// 當連段重置時
    /// </summary>
    private void OnComboReset()
    {
        // 可以在這裡播放連段結束的效果
        if (currentCombo > 0)
        {
            Debug.Log($"連段結束！總連擊: {currentCombo}, 總傷害: {totalDamageDealt}");
        }
        
        currentCombo = 0;
        totalDamageDealt = 0;
    }

    private void OnGUI()
    {
        if (!showComboInfo) return;
        if (comboDisplayTimer <= 0 && currentCombo == 0) return;
        
        // 顯示連段資訊
        GUILayout.BeginArea(new Rect(Screen.width - 200, 10, 190, 100));
        GUILayout.BeginVertical("box");
        
        // 連段數字
        GUIStyle comboStyle = new GUIStyle(GUI.skin.label);
        comboStyle.fontSize = 24;
        comboStyle.fontStyle = FontStyle.Bold;
        
        if (currentCombo > 0)
        {
            GUILayout.Label($"{currentCombo} HITS!", comboStyle);
            GUILayout.Label($"傷害: {totalDamageDealt}");
        }
        
        GUILayout.Label($"最高連擊: {maxComboReached}");
        
        GUILayout.EndVertical();
        GUILayout.EndArea();
    }

    /// <summary>
    /// 重置最高連擊記錄
    /// </summary>
    [ContextMenu("重置最高連擊")]
    public void ResetMaxCombo()
    {
        maxComboReached = 0;
    }
}
