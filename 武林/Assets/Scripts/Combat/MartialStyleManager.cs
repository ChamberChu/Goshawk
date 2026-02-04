using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 武功套路管理器
/// 處理武功套路的裝備、切換和狀態管理
/// </summary>
public class MartialStyleManager : MonoBehaviour
{
    [Header("裝備槽（1234）")]
    [Tooltip("槽位 1 的武功")]
    [SerializeField] private MartialStyleSO slot1;
    
    [Tooltip("槽位 2 的武功")]
    [SerializeField] private MartialStyleSO slot2;
    
    [Tooltip("槽位 3 的武功")]
    [SerializeField] private MartialStyleSO slot3;
    
    [Tooltip("槽位 4 的武功")]
    [SerializeField] private MartialStyleSO slot4;

    [Header("切換設定")]
    [Tooltip("同類武器切換延遲")]
    [SerializeField] private float sameCategorySwitchDelay = 0.05f;
    
    [Tooltip("不同武器切換延遲")]
    [SerializeField] private float differentCategorySwitchDelay = 0.3f;

    [Header("除錯")]
    [SerializeField] private bool showDebugInfo = true;

    // 公開屬性
    /// <summary>
    /// 當前使用的武功套路
    /// </summary>
    public MartialStyleSO CurrentStyle { get; private set; }
    
    /// <summary>
    /// 當前槽位索引（0-3）
    /// </summary>
    public int CurrentSlotIndex { get; private set; }
    
    /// <summary>
    /// 是否正在切換中（硬直）
    /// </summary>
    public bool IsSwitching { get; private set; }
    
    /// <summary>
    /// 切換剩餘時間
    /// </summary>
    public float SwitchTimeRemaining { get; private set; }

    // 事件
    public System.Action<MartialStyleSO, int> OnStyleChanged; // 新套路, 槽位索引
    public System.Action OnSwitchStart;
    public System.Action OnSwitchComplete;

    // 內部變數
    private MartialStyleSO[] slots;

    private void Awake()
    {
        // 初始化槽位陣列
        slots = new MartialStyleSO[] { slot1, slot2, slot3, slot4 };
        
        // 設定初始武功（使用第一個非空槽位）
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null)
            {
                CurrentStyle = slots[i];
                CurrentSlotIndex = i;
                break;
            }
        }
    }

    private void Update()
    {
        HandleSwitchInput();
        UpdateSwitchTimer();
    }

    /// <summary>
    /// 處理切換輸入
    /// </summary>
    private void HandleSwitchInput()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;
        
        // 如果正在切換中，不接受新的切換指令
        if (IsSwitching) return;
        
        // 檢測 1234 按鍵
        if (keyboard.digit1Key.wasPressedThisFrame)
        {
            SwitchToSlot(0);
        }
        else if (keyboard.digit2Key.wasPressedThisFrame)
        {
            SwitchToSlot(1);
        }
        else if (keyboard.digit3Key.wasPressedThisFrame)
        {
            SwitchToSlot(2);
        }
        else if (keyboard.digit4Key.wasPressedThisFrame)
        {
            SwitchToSlot(3);
        }
    }

    /// <summary>
    /// 切換到指定槽位
    /// </summary>
    /// <param name="slotIndex">槽位索引（0-3）</param>
    public void SwitchToSlot(int slotIndex)
    {
        // 檢查索引有效性
        if (slotIndex < 0 || slotIndex >= slots.Length)
        {
            Debug.LogWarning($"無效的槽位索引: {slotIndex}");
            return;
        }
        
        // 檢查槽位是否有武功
        MartialStyleSO targetStyle = slots[slotIndex];
        if (targetStyle == null)
        {
            Debug.Log($"槽位 {slotIndex + 1} 沒有裝備武功！");
            return;
        }
        
        // 如果是同一個槽位，不切換
        if (slotIndex == CurrentSlotIndex)
        {
            return;
        }
        
        // 計算切換延遲
        float switchDelay = CalculateSwitchDelay(CurrentStyle, targetStyle);
        
        // 開始切換
        StartSwitch(targetStyle, slotIndex, switchDelay);
    }

    /// <summary>
    /// 計算切換延遲時間
    /// </summary>
    private float CalculateSwitchDelay(MartialStyleSO from, MartialStyleSO to)
    {
        // 如果沒有當前武功，無延遲
        if (from == null || from.weaponType == null)
        {
            return 0f;
        }
        
        // 如果目標武功沒有武器類型，使用預設延遲
        if (to == null || to.weaponType == null)
        {
            return differentCategorySwitchDelay;
        }
        
        // 同類武器快速切換
        if (from.weaponType.IsSameCategory(to.weaponType))
        {
            return sameCategorySwitchDelay;
        }
        
        // 不同類武器使用目標武器的切換延遲
        return to.weaponType.switchDelay > 0 ? to.weaponType.switchDelay : differentCategorySwitchDelay;
    }

    // 暫存切換目標
    private MartialStyleSO pendingStyle;
    private int pendingSlotIndex;

    /// <summary>
    /// 開始切換
    /// </summary>
    private void StartSwitch(MartialStyleSO targetStyle, int slotIndex, float delay)
    {
        pendingStyle = targetStyle;
        pendingSlotIndex = slotIndex;
        IsSwitching = true;
        SwitchTimeRemaining = delay;
        
        OnSwitchStart?.Invoke();
        
        if (showDebugInfo)
        {
            string fromName = CurrentStyle?.styleName ?? "無";
            Debug.Log($"切換武功: {fromName} → {targetStyle.styleName}（延遲: {delay:F2}s）");
        }
        
        // 如果沒有延遲，直接完成切換
        if (delay <= 0)
        {
            CompleteSwitch(targetStyle, slotIndex);
        }
    }

    /// <summary>
    /// 更新切換計時器
    /// </summary>
    private void UpdateSwitchTimer()
    {
        if (!IsSwitching) return;
        
        SwitchTimeRemaining -= Time.deltaTime;
        
        if (SwitchTimeRemaining <= 0)
        {
            CompleteSwitch(pendingStyle, pendingSlotIndex);
        }
    }

    /// <summary>
    /// 完成切換
    /// </summary>
    private void CompleteSwitch(MartialStyleSO targetStyle, int slotIndex)
    {
        CurrentStyle = targetStyle;
        CurrentSlotIndex = slotIndex;
        IsSwitching = false;
        SwitchTimeRemaining = 0;
        
        OnSwitchComplete?.Invoke();
        OnStyleChanged?.Invoke(CurrentStyle, CurrentSlotIndex);
        
        if (showDebugInfo)
        {
            Debug.Log($"武功切換完成: {CurrentStyle.styleName}（槽位 {CurrentSlotIndex + 1}）");
        }
    }

    /// <summary>
    /// 設定槽位武功
    /// </summary>
    public void SetSlot(int slotIndex, MartialStyleSO style)
    {
        if (slotIndex < 0 || slotIndex >= slots.Length) return;
        
        slots[slotIndex] = style;
        
        // 更新 Inspector 中的引用
        switch (slotIndex)
        {
            case 0: slot1 = style; break;
            case 1: slot2 = style; break;
            case 2: slot3 = style; break;
            case 3: slot4 = style; break;
        }
    }

    /// <summary>
    /// 取得槽位武功
    /// </summary>
    public MartialStyleSO GetSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= slots.Length) return null;
        return slots[slotIndex];
    }

    private void OnGUI()
    {
        if (!showDebugInfo) return;
        
        // 顯示當前武功資訊
        GUILayout.BeginArea(new Rect(10, 10, 300, 150));
        GUILayout.BeginVertical("box");
        
        GUILayout.Label("=== 武功套路 ===");
        
        for (int i = 0; i < slots.Length; i++)
        {
            string styleName = slots[i]?.styleName ?? "(空)";
            string indicator = (i == CurrentSlotIndex) ? "► " : "  ";
            GUILayout.Label($"{indicator}[{i + 1}] {styleName}");
        }
        
        if (IsSwitching)
        {
            GUILayout.Label($"切換中... {SwitchTimeRemaining:F2}s");
        }
        
        GUILayout.EndVertical();
        GUILayout.EndArea();
    }
}
