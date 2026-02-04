using UnityEngine;

/// <summary>
/// 攻擊範圍視覺化
/// 在 Game 視窗中顯示攻擊扇形範圍，攻擊時會向外擴散
/// </summary>
[RequireComponent(typeof(PlayerAttack))]
public class AttackVisualizer : MonoBehaviour
{
    [Header("視覺設定")]
    [Tooltip("是否顯示攻擊範圍")]
    [SerializeField] private bool showAttackRange = true;
    
    [Tooltip("待機時顯示預覽（關閉則只有攻擊時才顯示）")]
    [SerializeField] private bool showPreview = false;
    
    [Header("顏色設定")]
    [SerializeField] private Color previewColor = new Color(1f, 1f, 0f, 0.2f);
    [SerializeField] private Color windupColor = new Color(1f, 0.8f, 0f, 0.6f);
    [SerializeField] private Color activeColor = new Color(1f, 0.2f, 0f, 0.8f);
    [SerializeField] private Color recoveryColor = new Color(0.5f, 0.5f, 0.5f, 0.2f);
    
    [Header("動畫設定")]
    [SerializeField] private int arcSegments = 20;
    [Tooltip("擴散動畫的曲線")]
    [SerializeField] private AnimationCurve expandCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    
    // 元件參考
    private PlayerAttack playerAttack;
    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;
    
    // 網格資料
    private Mesh arcMesh;
    private Material arcMaterial;
    
    // 動畫狀態
    private float currentRange = 0f;
    private float targetRange = 0f;
    private float maxRange = 2f;
    private float currentAngle = 60f;
    private AttackState lastState = AttackState.Ready;

    private void Awake()
    {
        playerAttack = GetComponent<PlayerAttack>();
        
        // 監聽攻擊事件
        playerAttack.OnAttackStart += OnAttackStart;
        playerAttack.OnAttackEnd += OnAttackEnd;
        
        // 建立視覺化用的子物件
        CreateVisualizer();
    }
    
    private void OnDestroy()
    {
        if (playerAttack != null)
        {
            playerAttack.OnAttackStart -= OnAttackStart;
            playerAttack.OnAttackEnd -= OnAttackEnd;
        }
        
        if (arcMaterial != null) Destroy(arcMaterial);
        if (arcMesh != null) Destroy(arcMesh);
    }
    
    private void OnAttackStart(AttackData data)
    {
        // 記錄這次攻擊的參數
        maxRange = data.range;
        currentAngle = data.angle;
        currentRange = 0f; // 從 0 開始擴散
        targetRange = maxRange;
    }
    
    private void OnAttackEnd()
    {
        // 攻擊結束，縮回去
        targetRange = 0f;
    }

    private void CreateVisualizer()
    {
        // 建立扇形網格的子物件
        GameObject arcObj = new GameObject("AttackArc");
        arcObj.transform.SetParent(transform);
        arcObj.transform.localPosition = Vector3.up * 0.1f; // 稍微抬高避免 Z-fighting
        arcObj.transform.localRotation = Quaternion.identity;
        
        meshFilter = arcObj.AddComponent<MeshFilter>();
        meshRenderer = arcObj.AddComponent<MeshRenderer>();
        
        // 建立材質
        arcMaterial = new Material(Shader.Find("Sprites/Default"));
        arcMaterial.color = previewColor;
        meshRenderer.material = arcMaterial;
        
        // 建立網格
        arcMesh = new Mesh();
        arcMesh.name = "AttackArcMesh";
        meshFilter.mesh = arcMesh;
    }

    private void Update()
    {
        if (!showAttackRange)
        {
            meshRenderer.enabled = false;
            return;
        }

        UpdateAnimation();
        UpdateArcMesh();
        UpdateColor();
    }

    private void UpdateAnimation()
    {
        // 取得攻擊資料（用於預覽）
        var attackField = typeof(PlayerAttack).GetField("currentAttack", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var attackData = attackField?.GetValue(playerAttack) as AttackData;
        
        if (attackData != null)
        {
            maxRange = attackData.range;
            currentAngle = attackData.angle;
        }

        // 根據狀態決定動畫
        switch (playerAttack.State)
        {
            case AttackState.Ready:
                // 待機：如果開啟預覽，顯示完整範圍；否則縮到 0
                targetRange = showPreview ? maxRange : 0f;
                // 快速收縮
                currentRange = Mathf.Lerp(currentRange, targetRange, Time.deltaTime * 15f);
                break;
                
            case AttackState.Windup:
                // 前搖：快速擴張到一半
                targetRange = maxRange * 0.3f;
                currentRange = Mathf.Lerp(currentRange, targetRange, Time.deltaTime * 20f);
                break;
                
            case AttackState.Active:
                // 判定中：瞬間擴張到最大
                currentRange = Mathf.Lerp(currentRange, maxRange, Time.deltaTime * 30f);
                break;
                
            case AttackState.Recovery:
                // 後搖：慢慢縮回
                targetRange = 0f;
                currentRange = Mathf.Lerp(currentRange, targetRange, Time.deltaTime * 8f);
                break;
        }
        
        // 確保範圍不會太小時還顯示
        if (currentRange < 0.1f && playerAttack.State == AttackState.Ready && !showPreview)
        {
            currentRange = 0f;
        }
    }

    private void UpdateArcMesh()
    {
        // 是否顯示
        bool shouldShow = currentRange > 0.05f;
        meshRenderer.enabled = shouldShow;
        
        if (!shouldShow) return;

        // 取得攻擊資料來獲取形狀類型
        var attackField = typeof(PlayerAttack).GetField("currentAttack", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var attackData = attackField?.GetValue(playerAttack) as AttackData;
        
        AttackShapeType shapeType = attackData?.shape?.shapeType ?? AttackShapeType.Arc;
        
        // 根據形狀類型生成網格
        switch (shapeType)
        {
            case AttackShapeType.Arc:
                GenerateArcMesh(currentRange, currentAngle);
                break;
            case AttackShapeType.Circle:
                GenerateCircleMesh(currentRange);
                break;
            case AttackShapeType.Rectangle:
                GenerateRectangleMesh(currentRange, attackData?.shape?.width ?? 0.8f);
                break;
            case AttackShapeType.Line:
                GenerateLineMesh(currentRange, attackData?.shape?.lineWidth ?? 0.4f);
                break;
            case AttackShapeType.Ring:
                GenerateRingMesh(currentRange, attackData?.shape?.innerRadius ?? currentRange * 0.4f);
                break;
            case AttackShapeType.Cone:
                GenerateConeMesh(currentRange, 
                    attackData?.shape?.coneStartWidth ?? 0.5f,
                    attackData?.shape?.coneEndWidth ?? currentRange * 0.8f);
                break;
            case AttackShapeType.Point:
                GeneratePointMesh(currentRange, attackData?.shape?.pointRadius ?? 0.3f);
                break;
            default:
                GenerateArcMesh(currentRange, currentAngle);
                break;
        }
    }
    
    private void GenerateArcMesh(float range, float angle)
    {
        float halfAngle = angle * 0.5f;
        Vector3[] vertices = new Vector3[arcSegments + 2];
        int[] triangles = new int[arcSegments * 3];
        
        vertices[0] = Vector3.zero;
        
        for (int i = 0; i <= arcSegments; i++)
        {
            float t = (float)i / arcSegments;
            float a = Mathf.Lerp(-halfAngle, halfAngle, t);
            float rad = a * Mathf.Deg2Rad;
            
            vertices[i + 1] = new Vector3(Mathf.Sin(rad) * range, 0, Mathf.Cos(rad) * range);
        }
        
        for (int i = 0; i < arcSegments; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }
        
        ApplyMesh(vertices, triangles);
    }
    
    private void GenerateCircleMesh(float range)
    {
        Vector3[] vertices = new Vector3[arcSegments + 2];
        int[] triangles = new int[arcSegments * 3];
        
        vertices[0] = Vector3.zero;
        
        for (int i = 0; i <= arcSegments; i++)
        {
            float angle = (float)i / arcSegments * 360f;
            float rad = angle * Mathf.Deg2Rad;
            vertices[i + 1] = new Vector3(Mathf.Sin(rad) * range, 0, Mathf.Cos(rad) * range);
        }
        
        for (int i = 0; i < arcSegments; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }
        
        ApplyMesh(vertices, triangles);
    }
    
    private void GenerateRectangleMesh(float range, float width)
    {
        float halfWidth = width * 0.5f;
        float animatedRange = range;
        float animatedWidth = halfWidth * (range / maxRange);
        
        Vector3[] vertices = new Vector3[4];
        int[] triangles = new int[6];
        
        vertices[0] = new Vector3(-animatedWidth, 0, 0);
        vertices[1] = new Vector3(animatedWidth, 0, 0);
        vertices[2] = new Vector3(animatedWidth, 0, animatedRange);
        vertices[3] = new Vector3(-animatedWidth, 0, animatedRange);
        
        triangles[0] = 0; triangles[1] = 2; triangles[2] = 1;
        triangles[3] = 0; triangles[4] = 3; triangles[5] = 2;
        
        ApplyMesh(vertices, triangles);
    }
    
    private void GenerateLineMesh(float range, float width)
    {
        GenerateRectangleMesh(range, width);
    }
    
    private void GenerateRingMesh(float range, float innerRadius)
    {
        float animatedInner = innerRadius * (range / maxRange);
        int segments = arcSegments;
        int vertCount = (segments + 1) * 2;
        
        Vector3[] vertices = new Vector3[vertCount];
        int[] triangles = new int[segments * 6];
        
        for (int i = 0; i <= segments; i++)
        {
            float angle = (float)i / segments * 360f;
            float rad = angle * Mathf.Deg2Rad;
            
            float sin = Mathf.Sin(rad);
            float cos = Mathf.Cos(rad);
            
            vertices[i * 2] = new Vector3(sin * animatedInner, 0, cos * animatedInner);
            vertices[i * 2 + 1] = new Vector3(sin * range, 0, cos * range);
        }
        
        for (int i = 0; i < segments; i++)
        {
            int idx = i * 6;
            int v0 = i * 2;
            int v1 = i * 2 + 1;
            int v2 = i * 2 + 2;
            int v3 = i * 2 + 3;
            
            triangles[idx] = v0;
            triangles[idx + 1] = v2;
            triangles[idx + 2] = v1;
            triangles[idx + 3] = v1;
            triangles[idx + 4] = v2;
            triangles[idx + 5] = v3;
        }
        
        ApplyMesh(vertices, triangles);
    }
    
    private void GenerateConeMesh(float range, float startWidth, float endWidth)
    {
        float t = range / maxRange;
        float animatedStartWidth = startWidth * t * 0.5f;
        float animatedEndWidth = endWidth * t * 0.5f;
        
        Vector3[] vertices = new Vector3[4];
        int[] triangles = new int[6];
        
        vertices[0] = new Vector3(-animatedStartWidth, 0, 0);
        vertices[1] = new Vector3(animatedStartWidth, 0, 0);
        vertices[2] = new Vector3(animatedEndWidth, 0, range);
        vertices[3] = new Vector3(-animatedEndWidth, 0, range);
        
        triangles[0] = 0; triangles[1] = 2; triangles[2] = 1;
        triangles[3] = 0; triangles[4] = 3; triangles[5] = 2;
        
        ApplyMesh(vertices, triangles);
    }
    
    private void GeneratePointMesh(float range, float radius)
    {
        Vector3 center = new Vector3(0, 0, range);
        float animatedRadius = radius * (range / maxRange);
        int segments = 16;
        
        Vector3[] vertices = new Vector3[segments + 2];
        int[] triangles = new int[segments * 3];
        
        vertices[0] = center;
        
        for (int i = 0; i <= segments; i++)
        {
            float angle = (float)i / segments * 360f;
            float rad = angle * Mathf.Deg2Rad;
            vertices[i + 1] = center + new Vector3(Mathf.Sin(rad) * animatedRadius, 0, Mathf.Cos(rad) * animatedRadius);
        }
        
        for (int i = 0; i < segments; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }
        
        ApplyMesh(vertices, triangles);
    }
    
    private void ApplyMesh(Vector3[] vertices, int[] triangles)
    {
        arcMesh.Clear();
        arcMesh.vertices = vertices;
        arcMesh.triangles = triangles;
        arcMesh.RecalculateNormals();
    }

    private void UpdateColor()
    {
        Color targetColor = playerAttack.State switch
        {
            AttackState.Ready => previewColor,
            AttackState.Windup => windupColor,
            AttackState.Active => activeColor,
            AttackState.Recovery => recoveryColor,
            _ => previewColor
        };
        
        // 根據範圍調整透明度
        float alpha = targetColor.a * (currentRange / Mathf.Max(maxRange, 0.1f));
        targetColor.a = Mathf.Clamp(alpha, 0.1f, targetColor.a);
        
        arcMaterial.color = targetColor;
    }

    /// <summary>
    /// 切換顯示
    /// </summary>
    public void ToggleVisibility()
    {
        showAttackRange = !showAttackRange;
    }

    /// <summary>
    /// 切換預覽
    /// </summary>
    public void TogglePreview()
    {
        showPreview = !showPreview;
    }
}
