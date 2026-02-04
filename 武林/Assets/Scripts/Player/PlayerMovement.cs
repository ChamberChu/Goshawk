using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 玩家移動控制器
/// 包含基本移動、跳躍、滑行閃避
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [Header("移動設定")]
    [Tooltip("角色移動速度")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("跳躍設定")]
    [Tooltip("跳躍高度（視覺效果）")]
    [SerializeField] private float jumpHeight = 1f;
    
    [Tooltip("跳躍持續時間")]
    [SerializeField] private float jumpDuration = 0.4f;
    
    [Tooltip("跳躍時的移動速度倍率")]
    [SerializeField] private float jumpMoveMultiplier = 0.8f;

    [Header("滑行設定")]
    [Tooltip("滑行距離")]
    [SerializeField] private float dashDistance = 3f;
    
    [Tooltip("滑行持續時間")]
    [SerializeField] private float dashDuration = 0.2f;
    
    [Tooltip("滑行冷卻時間")]
    [SerializeField] private float dashCooldown = 0.5f;
    
    [Tooltip("滑行時是否無敵")]
    [SerializeField] private bool dashInvincible = true;

    [Header("視覺效果")]
    [Tooltip("角色精靈子物件（用於跳躍視覺效果，可留空）")]
    [SerializeField] private Transform spriteChild;
    
    [Tooltip("影子物件（可選）")]
    [SerializeField] private Transform shadowTransform;
    
    [Tooltip("跳躍時的縮放倍率")]
    [SerializeField] private float jumpScaleMultiplier = 1.1f;

    // 公開屬性
    public bool IsGrounded { get; private set; } = true;
    public bool IsJumping { get; private set; }
    public bool IsDashing { get; private set; }
    public bool IsInvincible { get; private set; }
    public Vector2 MoveInput => moveInput;
    public Vector2 FacingDirection { get; private set; } = Vector2.right;

    // 事件
    public System.Action OnJumpStart;
    public System.Action OnJumpEnd;
    public System.Action OnDashStart;
    public System.Action OnDashEnd;

    // 內部變數
    private Vector2 moveInput;
    private Rigidbody2D rb;
    
    // 跳躍狀態
    private float jumpTimer;
    private Vector3 originalSpriteScale;
    private SpriteRenderer spriteRenderer;
    
    // 滑行狀態
    private float dashTimer;
    private float dashCooldownTimer;
    private Vector2 dashDirection;
    private Vector2 dashStartPosition;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        
        if (rb == null)
        {
            Debug.LogError("PlayerMovement: 需要 Rigidbody2D 元件！");
        }
        
        // 取得 SpriteRenderer（用於跳躍視覺效果）
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        
        // 儲存原始縮放
        originalSpriteScale = transform.localScale;
    }

    private void Update()
    {
        HandleInput();
        UpdateJump();
        UpdateDash();
        UpdateCooldowns();
    }

    private void FixedUpdate()
    {
        ApplyMovement();
    }

    /// <summary>
    /// 處理輸入
    /// </summary>
    private void HandleInput()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;
        
        // 移動輸入
        moveInput = Vector2.zero;
        
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
            moveInput.y += 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
            moveInput.y -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            moveInput.x += 1f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            moveInput.x -= 1f;
        
        // 更新面向方向
        if (moveInput.magnitude > 0.1f)
        {
            FacingDirection = moveInput.normalized;
        }
        
        // 跳躍輸入（空白鍵）
        if (keyboard.spaceKey.wasPressedThisFrame)
        {
            TryJump();
        }
        
        // 滑行輸入（Shift）
        if (keyboard.leftShiftKey.wasPressedThisFrame || keyboard.rightShiftKey.wasPressedThisFrame)
        {
            TryDash();
        }
    }

    /// <summary>
    /// 應用移動
    /// </summary>
    private void ApplyMovement()
    {
        if (rb == null) return;
        
        // 滑行中使用固定方向和速度
        if (IsDashing)
        {
            float dashSpeed = dashDistance / dashDuration;
            rb.linearVelocity = dashDirection * dashSpeed;
            return;
        }
        
        // 正常移動（跳躍時速度降低）
        float speedMultiplier = IsJumping ? jumpMoveMultiplier : 1f;
        rb.linearVelocity = moveInput.normalized * moveSpeed * speedMultiplier;
    }

    #region 跳躍系統

    /// <summary>
    /// 嘗試跳躍
    /// </summary>
    private void TryJump()
    {
        if (IsJumping || IsDashing) return;
        
        StartJump();
    }

    /// <summary>
    /// 開始跳躍
    /// </summary>
    private void StartJump()
    {
        IsJumping = true;
        IsGrounded = false;
        jumpTimer = jumpDuration;
        
        OnJumpStart?.Invoke();
    }

    /// <summary>
    /// 更新跳躍狀態
    /// </summary>
    private void UpdateJump()
    {
        if (!IsJumping) return;
        
        jumpTimer -= Time.deltaTime;
        
        // 計算跳躍進度（0 到 1 再到 0，拋物線）
        float progress = 1f - (jumpTimer / jumpDuration);
        float heightCurve = 4f * progress * (1f - progress); // 拋物線公式
        
        // 如果有設定精靈子物件，做 Y 軸位移（推薦！有傾斜視角感）
        if (spriteChild != null)
        {
            Vector3 childPos = Vector3.zero;
            childPos.y = jumpHeight * heightCurve;
            spriteChild.localPosition = childPos;
            
            // 子物件也做縮放
            float scaleMultiplier = 1f + (jumpScaleMultiplier - 1f) * heightCurve;
            spriteChild.localScale = Vector3.one * scaleMultiplier;
        }
        else
        {
            // 沒有子物件時，只做縮放效果
            float scaleMultiplier = 1f + (jumpScaleMultiplier - 1f) * heightCurve;
            transform.localScale = originalSpriteScale * scaleMultiplier;
        }
        
        // 影子效果（影子縮小表示高度）
        if (shadowTransform != null)
        {
            float shadowScale = 1f - (heightCurve * 0.3f);
            shadowTransform.localScale = new Vector3(shadowScale, shadowScale, 1f);
        }
        
        // 跳躍結束
        if (jumpTimer <= 0)
        {
            EndJump();
        }
    }

    /// <summary>
    /// 結束跳躍
    /// </summary>
    private void EndJump()
    {
        IsJumping = false;
        IsGrounded = true;
        
        // 重置視覺效果
        if (spriteChild != null)
        {
            spriteChild.localPosition = Vector3.zero;
            spriteChild.localScale = Vector3.one;
        }
        else
        {
            transform.localScale = originalSpriteScale;
        }
        
        if (shadowTransform != null)
        {
            shadowTransform.localScale = Vector3.one;
        }
        
        OnJumpEnd?.Invoke();
    }

    #endregion

    #region 滑行系統

    /// <summary>
    /// 嘗試滑行
    /// </summary>
    private void TryDash()
    {
        if (IsDashing || IsJumping) return;
        if (dashCooldownTimer > 0) return;
        
        StartDash();
    }

    /// <summary>
    /// 開始滑行
    /// </summary>
    private void StartDash()
    {
        IsDashing = true;
        dashTimer = dashDuration;
        dashStartPosition = transform.position;
        
        // 決定滑行方向
        if (moveInput.magnitude > 0.1f)
        {
            dashDirection = moveInput.normalized;
        }
        else
        {
            dashDirection = FacingDirection;
        }
        
        // 設定無敵狀態
        if (dashInvincible)
        {
            IsInvincible = true;
        }
        
        OnDashStart?.Invoke();
    }

    /// <summary>
    /// 更新滑行狀態
    /// </summary>
    private void UpdateDash()
    {
        if (!IsDashing) return;
        
        dashTimer -= Time.deltaTime;
        
        if (dashTimer <= 0)
        {
            EndDash();
        }
    }

    /// <summary>
    /// 結束滑行
    /// </summary>
    private void EndDash()
    {
        IsDashing = false;
        IsInvincible = false;
        dashCooldownTimer = dashCooldown;
        
        // 停止移動
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
        
        OnDashEnd?.Invoke();
    }

    #endregion

    /// <summary>
    /// 更新冷卻
    /// </summary>
    private void UpdateCooldowns()
    {
        if (dashCooldownTimer > 0)
        {
            dashCooldownTimer -= Time.deltaTime;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        
        // 顯示面向方向
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position + (Vector3)FacingDirection);
    }
}
