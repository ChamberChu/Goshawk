using UnityEngine;

/// <summary>
/// 戰鬥維度追蹤器
/// 追蹤角色當前所在的維度（地、躍、翔）
/// </summary>
public class CombatLayerTracker : MonoBehaviour
{
    [Header("當前狀態")]
    [SerializeField] private CombatLayer currentLayer = CombatLayer.Ground;
    
    [Header("除錯")]
    [SerializeField] private bool showDebugInfo = true;

    // 公開屬性
    public CombatLayer CurrentLayer => currentLayer;
    
    /// <summary>
    /// 是否在地面
    /// </summary>
    public bool IsGrounded => currentLayer == CombatLayer.Ground;
    
    /// <summary>
    /// 是否在空中（低空或高空）
    /// </summary>
    public bool IsAirborne => currentLayer != CombatLayer.Ground;

    // 事件
    public System.Action<CombatLayer, CombatLayer> OnLayerChanged; // 舊維度, 新維度

    // 元件參考
    private PlayerMovement playerMovement;
    private LaunchController launchController;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        launchController = GetComponent<LaunchController>();
    }

    private void OnEnable()
    {
        // 訂閱跳躍事件
        if (playerMovement != null)
        {
            playerMovement.OnJumpStart += OnJumpStart;
            playerMovement.OnJumpEnd += OnJumpEnd;
        }
        
        // 訂閱擊飛事件
        if (launchController != null)
        {
            launchController.OnLaunchStart += OnLaunchStart;
            launchController.OnLaunchEnd += OnLaunchEnd;
        }
    }

    private void OnDisable()
    {
        if (playerMovement != null)
        {
            playerMovement.OnJumpStart -= OnJumpStart;
            playerMovement.OnJumpEnd -= OnJumpEnd;
        }
        
        if (launchController != null)
        {
            launchController.OnLaunchStart -= OnLaunchStart;
            launchController.OnLaunchEnd -= OnLaunchEnd;
        }
    }

    /// <summary>
    /// 設定當前維度
    /// </summary>
    public void SetLayer(CombatLayer newLayer)
    {
        if (currentLayer == newLayer) return;
        
        CombatLayer oldLayer = currentLayer;
        currentLayer = newLayer;
        
        OnLayerChanged?.Invoke(oldLayer, newLayer);
        
        if (showDebugInfo)
        {
            Debug.Log($"{gameObject.name} 維度變化: {CombatDimensionHelper.GetLayerName(oldLayer)} → {CombatDimensionHelper.GetLayerName(newLayer)}");
        }
    }

    /// <summary>
    /// 進入低空（普通跳躍）
    /// </summary>
    public void EnterLowAir()
    {
        SetLayer(CombatLayer.LowAir);
    }

    /// <summary>
    /// 進入高空（二段跳、輕功）
    /// </summary>
    public void EnterHighAir()
    {
        SetLayer(CombatLayer.HighAir);
    }

    /// <summary>
    /// 回到地面
    /// </summary>
    public void ReturnToGround()
    {
        SetLayer(CombatLayer.Ground);
    }

    // 事件處理
    private void OnJumpStart()
    {
        // 普通跳躍進入低空
        // TODO: 如果是二段跳，應該進入高空
        EnterLowAir();
    }

    private void OnJumpEnd()
    {
        ReturnToGround();
    }

    private void OnLaunchStart()
    {
        // 被擊飛時進入低空
        EnterLowAir();
    }

    private void OnLaunchEnd()
    {
        ReturnToGround();
    }

    private void OnGUI()
    {
        if (!showDebugInfo) return;
        
        // 只顯示玩家的維度資訊
        if (gameObject.CompareTag("Player"))
        {
            GUILayout.BeginArea(new Rect(10, 160, 150, 50));
            GUILayout.BeginVertical("box");
            GUILayout.Label($"維度: {CombatDimensionHelper.GetLayerName(currentLayer)}");
            GUILayout.EndVertical();
            GUILayout.EndArea();
        }
    }
}
