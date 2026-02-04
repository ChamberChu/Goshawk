using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 3D 玩家跳躍系統
/// 實現維度跳躍（格鬥遊戲式，不是平台跳躍）
/// 使用視覺子物件表現高度，實際碰撞體保持在地面
/// </summary>
public class Player3DJump : MonoBehaviour
{
    [Header("跳躍設定")]
    [Tooltip("跳躍高度")]
    [SerializeField] private float jumpHeight = 2f;
    
    [Tooltip("跳躍持續時間")]
    [SerializeField] private float jumpDuration = 0.5f;
    
    [Tooltip("跳躍時的移動速度倍率")]
    [SerializeField] private float airMoveMultiplier = 0.8f;
    
    [Header("視覺設定")]
    [Tooltip("角色視覺模型（會隨跳躍升高）")]
    [SerializeField] private Transform visualModel;

    [Header("狀態")]
    [SerializeField] private bool isGrounded = true;
    [SerializeField] private bool isJumping = false;
    
    // 內部變數
    private float jumpTimer;
    private float currentHeight;
    private float originalVisualY; // 儲存 Visual 原本的 Y 位置
    
    // 元件參考
    private Rigidbody rb;
    private Player3DMovement movement;

    // 公開屬性
    public bool IsGrounded => isGrounded;
    public bool IsJumping => isJumping;
    public float CurrentHeight => currentHeight;
    
    /// <summary>
    /// 當前維度層（0=地面, 1=低空, 2=高空）
    /// 使用 HeightConstants 的閾值判定
    /// </summary>
    public int CurrentLayer => HeightConstants.GetDimensionLayer(currentHeight);

    // 事件
    public System.Action OnJumpStart;
    public System.Action OnJumpPeak;
    public System.Action OnLand;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        movement = GetComponent<Player3DMovement>();
        
        // 如果沒有設定視覺模型，嘗試找第一個子物件
        if (visualModel == null && transform.childCount > 0)
        {
            visualModel = transform.GetChild(0);
            Debug.Log($"自動找到視覺模型: {visualModel.name}");
        }
        
        if (visualModel == null)
        {
            Debug.LogWarning("Player3DJump: 沒有設定 Visual Model！跳躍時不會有視覺高度變化。");
        }
        else
        {
            // 儲存原本的 Y 位置
            originalVisualY = visualModel.localPosition.y;
        }
    }

    private void Update()
    {
        HandleJumpInput();
        UpdateJump();
    }

    /// <summary>
    /// 處理跳躍輸入
    /// </summary>
    private void HandleJumpInput()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        // Space 跳躍
        if (keyboard.spaceKey.wasPressedThisFrame && isGrounded)
        {
            StartJump();
        }
    }

    /// <summary>
    /// 開始跳躍
    /// </summary>
    private void StartJump()
    {
        isJumping = true;
        isGrounded = false;
        jumpTimer = 0f;
        
        OnJumpStart?.Invoke();
        
        Debug.Log("跳躍開始！進入空中維度");
    }

    /// <summary>
    /// 更新跳躍狀態
    /// </summary>
    private void UpdateJump()
    {
        if (!isJumping) return;

        jumpTimer += Time.deltaTime;
        float progress = jumpTimer / jumpDuration;

        if (progress >= 1f)
        {
            // 落地
            Land();
            return;
        }

        // 拋物線高度計算
        // 使用 sin 曲線讓跳躍更自然
        currentHeight = Mathf.Sin(progress * Mathf.PI) * jumpHeight;

        // 應用高度到視覺模型（如果有設定）
        if (visualModel != null)
        {
            Vector3 localPos = visualModel.localPosition;
            localPos.y = originalVisualY + currentHeight;
            visualModel.localPosition = localPos;
        }
    }

    /// <summary>
    /// 落地
    /// </summary>
    private void Land()
    {
        isJumping = false;
        isGrounded = true;
        currentHeight = 0f;
        
        // 重置視覺模型位置到原本的高度
        if (visualModel != null)
        {
            Vector3 localPos = visualModel.localPosition;
            localPos.y = originalVisualY;
            visualModel.localPosition = localPos;
        }
        
        OnLand?.Invoke();
        
        Debug.Log("落地！回到地面維度");
    }

    /// <summary>
    /// 強制加速落地（攻擊後使用）
    /// </summary>
    public void AccelerateLanding(float multiplier = 2f)
    {
        if (!isJumping) return;
        
        // 加速跳躍進度
        jumpTimer += Time.deltaTime * multiplier;
    }

    /// <summary>
    /// 取得空中移動速度倍率
    /// </summary>
    public float GetAirMoveMultiplier()
    {
        return isGrounded ? 1f : airMoveMultiplier;
    }

    private void OnGUI()
    {
        // 顯示維度狀態
        GUILayout.BeginArea(new Rect(10, 10, 200, 100));
        GUILayout.BeginVertical("box");
        
        string layerName = CurrentLayer switch
        {
            0 => "地（Ground）",
            1 => "躍（Low Air）",
            2 => "翔（High Air）",
            _ => "未知"
        };
        
        GUILayout.Label($"維度: {layerName}");
        GUILayout.Label($"高度: {currentHeight:F2}");
        
        GUILayout.EndVertical();
        GUILayout.EndArea();
    }

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;
        
        // 顯示地面位置（影子）
        if (isJumping)
        {
            Gizmos.color = new Color(0, 0, 0, 0.3f);
            Vector3 shadowPos = transform.position;
            shadowPos.y = 0.01f;
            Gizmos.DrawWireSphere(shadowPos, 0.5f);
        }
    }
}
