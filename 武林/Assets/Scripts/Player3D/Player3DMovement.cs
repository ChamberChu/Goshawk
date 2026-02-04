using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 3D 玩家移動控制器
/// WASD 移動，滑鼠決定面向（攻擊時）
/// </summary>
public class Player3DMovement : MonoBehaviour
{
    [Header("移動設定")]
    [Tooltip("移動速度")]
    [SerializeField] private float moveSpeed = 8f;
    
    [Tooltip("轉向速度（度/秒）")]
    [SerializeField] private float rotationSpeed = 720f;

    [Header("元件參考")]
    private Rigidbody rb;
    private Camera mainCamera;

    // 輸入
    private Vector2 moveInput;
    
    // 公開屬性
    public Vector3 MoveDirection { get; private set; }
    public bool IsMoving => moveInput.magnitude > 0.1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        mainCamera = Camera.main;

        if (rb == null)
        {
            Debug.LogError("Player3DMovement: 需要 Rigidbody 元件！");
        }
    }

    private void Update()
    {
        HandleInput();
        UpdateRotation();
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

        moveInput = Vector2.zero;

        if (keyboard.wKey.isPressed) moveInput.y += 1f;
        if (keyboard.sKey.isPressed) moveInput.y -= 1f;
        if (keyboard.dKey.isPressed) moveInput.x += 1f;
        if (keyboard.aKey.isPressed) moveInput.x -= 1f;

        // 將 2D 輸入轉換為 3D 世界方向（相對於攝影機）
        if (moveInput.magnitude > 0.1f)
        {
            // 取得攝影機的前方和右方（忽略 Y 軸）
            Vector3 camForward = mainCamera.transform.forward;
            Vector3 camRight = mainCamera.transform.right;
            
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            // 計算世界空間的移動方向
            MoveDirection = (camForward * moveInput.y + camRight * moveInput.x).normalized;
        }
        else
        {
            MoveDirection = Vector3.zero;
        }
    }

    /// <summary>
    /// 更新角色旋轉（面向移動方向）
    /// </summary>
    private void UpdateRotation()
    {
        // 只有在移動時才轉向
        if (MoveDirection.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(MoveDirection, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }

    /// <summary>
    /// 應用移動（物理）
    /// </summary>
    private void ApplyMovement()
    {
        if (rb == null) return;

        Vector3 velocity = MoveDirection * moveSpeed;
        velocity.y = rb.linearVelocity.y; // 保持垂直速度（重力）
        
        rb.linearVelocity = velocity;
    }

    private void OnDrawGizmosSelected()
    {
        // 顯示移動方向
        if (Application.isPlaying && MoveDirection.magnitude > 0.1f)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawRay(transform.position, MoveDirection * 2f);
        }
    }
}
