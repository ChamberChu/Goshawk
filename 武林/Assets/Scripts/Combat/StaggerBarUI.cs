using UnityEngine;

/// <summary>
/// 失衡條 UI
/// 顯示角色的失衡值
/// </summary>
public class StaggerBarUI : MonoBehaviour
{
    [Header("顯示設定")]
    [Tooltip("失衡條的寬度")]
    [SerializeField] private float barWidth = 1f;
    
    [Tooltip("失衡條的高度")]
    [SerializeField] private float barHeight = 0.1f;
    
    [Tooltip("失衡條與角色的垂直偏移")]
    [SerializeField] private float verticalOffset = 0.8f;
    
    [Tooltip("失衡條背景顏色")]
    [SerializeField] private Color backgroundColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);
    
    [Tooltip("失衡條填充顏色")]
    [SerializeField] private Color fillColor = new Color(1f, 0.8f, 0f, 1f);
    
    [Tooltip("接近臨界時的顏色")]
    [SerializeField] private Color criticalColor = new Color(1f, 0.3f, 0f, 1f);
    
    [Tooltip("接近臨界的閾值（百分比）")]
    [SerializeField] private float criticalThreshold = 0.7f;

    [Header("隱藏設定")]
    [Tooltip("空閒時隱藏失衡條的時間")]
    [SerializeField] private float hideDelay = 2f;
    
    [Tooltip("是否在滿值時閃爍")]
    [SerializeField] private bool flashOnFull = true;
    
    [Tooltip("閃爍速度")]
    [SerializeField] private float flashSpeed = 10f;

    // 內部變數
    private CharacterStatsComponent statsComponent;
    private SpriteRenderer backgroundRenderer;
    private SpriteRenderer fillRenderer;
    private Transform barContainer;
    private float hideTimer;
    private float lastStaggerValue;
    private bool isVisible;

    private void Awake()
    {
        statsComponent = GetComponent<CharacterStatsComponent>();
        CreateBarVisuals();
    }

    private void OnEnable()
    {
        if (statsComponent != null)
        {
            statsComponent.OnStaggerChanged += OnStaggerChanged;
            statsComponent.OnStaggerTriggered += OnStaggerTriggered;
        }
    }

    private void OnDisable()
    {
        if (statsComponent != null)
        {
            statsComponent.OnStaggerChanged -= OnStaggerChanged;
            statsComponent.OnStaggerTriggered -= OnStaggerTriggered;
        }
    }

    private void Update()
    {
        UpdateVisibility();
        UpdateBarFill();
        UpdateBarPosition();
    }

    /// <summary>
    /// 建立失衡條視覺元件
    /// </summary>
    private void CreateBarVisuals()
    {
        // 建立容器
        barContainer = new GameObject("StaggerBar").transform;
        barContainer.SetParent(transform);
        barContainer.localPosition = new Vector3(0, verticalOffset, 0);
        barContainer.localScale = Vector3.one;

        // 建立背景
        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(barContainer);
        bg.transform.localPosition = Vector3.zero;
        bg.transform.localScale = new Vector3(barWidth, barHeight, 1);
        
        backgroundRenderer = bg.AddComponent<SpriteRenderer>();
        backgroundRenderer.sprite = CreateSquareSprite();
        backgroundRenderer.color = backgroundColor;
        backgroundRenderer.sortingOrder = 99;

        // 建立填充條
        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(barContainer);
        fill.transform.localPosition = new Vector3(-barWidth / 2f, 0, 0);
        fill.transform.localScale = new Vector3(0, barHeight, 1);
        
        fillRenderer = fill.AddComponent<SpriteRenderer>();
        fillRenderer.sprite = CreateSquareSprite();
        fillRenderer.color = fillColor;
        fillRenderer.sortingOrder = 100;

        // 設定填充條的 pivot 在左邊
        // （透過位置和縮放來實現）

        // 初始隱藏
        SetBarVisible(false);
    }

    /// <summary>
    /// 建立簡單的方形 Sprite
    /// </summary>
    private Sprite CreateSquareSprite()
    {
        Texture2D tex = new Texture2D(4, 4);
        for (int x = 0; x < 4; x++)
        {
            for (int y = 0; y < 4; y++)
            {
                tex.SetPixel(x, y, Color.white);
            }
        }
        tex.Apply();
        tex.filterMode = FilterMode.Point;
        
        return Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0f, 0.5f), 4f);
    }

    /// <summary>
    /// 失衡值變化時
    /// </summary>
    private void OnStaggerChanged(float newValue)
    {
        if (newValue > lastStaggerValue)
        {
            // 失衡值增加，顯示失衡條
            SetBarVisible(true);
            hideTimer = hideDelay;
        }
        lastStaggerValue = newValue;
    }

    /// <summary>
    /// 觸發擊飛時
    /// </summary>
    private void OnStaggerTriggered()
    {
        // 觸發擊飛時隱藏失衡條
        SetBarVisible(false);
    }

    /// <summary>
    /// 更新可見性
    /// </summary>
    private void UpdateVisibility()
    {
        if (!isVisible) return;

        hideTimer -= Time.deltaTime;
        if (hideTimer <= 0 && statsComponent.CurrentStagger <= 0)
        {
            SetBarVisible(false);
        }
    }

    /// <summary>
    /// 更新填充條
    /// </summary>
    private void UpdateBarFill()
    {
        if (!isVisible || statsComponent == null || fillRenderer == null) return;

        float percent = statsComponent.StaggerPercent;
        
        // 更新填充條大小
        Vector3 scale = fillRenderer.transform.localScale;
        scale.x = barWidth * percent;
        fillRenderer.transform.localScale = scale;

        // 更新顏色
        Color targetColor = percent >= criticalThreshold ? criticalColor : fillColor;
        
        // 接近臨界時閃爍
        if (flashOnFull && percent >= criticalThreshold)
        {
            float flash = (Mathf.Sin(Time.time * flashSpeed) + 1f) / 2f;
            targetColor = Color.Lerp(fillColor, criticalColor, flash);
        }
        
        fillRenderer.color = targetColor;
    }

    /// <summary>
    /// 更新失衡條位置（跟隨角色）
    /// </summary>
    private void UpdateBarPosition()
    {
        if (barContainer == null) return;
        
        // 失衡條跟隨角色，但不旋轉
        barContainer.rotation = Quaternion.identity;
    }

    /// <summary>
    /// 設定失衡條可見性
    /// </summary>
    private void SetBarVisible(bool visible)
    {
        isVisible = visible;
        if (barContainer != null)
        {
            barContainer.gameObject.SetActive(visible);
        }
    }

    private void OnDestroy()
    {
        if (barContainer != null)
        {
            Destroy(barContainer.gameObject);
        }
    }
}
