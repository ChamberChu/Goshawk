using UnityEngine;

/// <summary>
/// 攻擊特效生成器
/// 在攻擊時生成視覺特效
/// </summary>
public class AttackEffectSpawner : MonoBehaviour
{
    [Header("特效設定")]
    [Tooltip("攻擊揮擊特效預製體")]
    [SerializeField] private GameObject slashEffectPrefab;
    
    [Tooltip("命中特效預製體")]
    [SerializeField] private GameObject hitEffectPrefab;
    
    [Tooltip("特效持續時間")]
    [SerializeField] private float effectDuration = 0.3f;

    [Header("揮擊特效設定")]
    [Tooltip("揮擊特效與玩家的距離")]
    [SerializeField] private float slashOffset = 0.5f;
    
    [Tooltip("揮擊特效縮放")]
    [SerializeField] private Vector3 slashScale = Vector3.one;

    // 元件參考
    private PlayerCombat playerCombat;
    private PlayerAiming playerAiming;

    private void Awake()
    {
        playerCombat = GetComponent<PlayerCombat>();
        playerAiming = GetComponent<PlayerAiming>();
    }

    private void OnEnable()
    {
        if (playerCombat != null)
        {
            playerCombat.OnAttack += OnPlayerAttack;
            playerCombat.OnHit += OnPlayerHit;
        }
    }

    private void OnDisable()
    {
        if (playerCombat != null)
        {
            playerCombat.OnAttack -= OnPlayerAttack;
            playerCombat.OnHit -= OnPlayerHit;
        }
    }

    /// <summary>
    /// 當玩家攻擊時
    /// </summary>
    private void OnPlayerAttack(Vector2 direction, float range, int comboIndex)
    {
        SpawnSlashEffect(direction, range);
    }

    /// <summary>
    /// 當玩家命中目標時
    /// </summary>
    private void OnPlayerHit(Collider2D[] hits)
    {
        // 在每個命中位置生成特效
        foreach (var hit in hits)
        {
            SpawnHitEffect(hit.transform.position);
        }
        
        // 觸發打擊感
        if (HitFeedbackManager.Instance != null)
        {
            // 根據命中數量決定強度
            float intensity = Mathf.Min(1f, hits.Length * 0.5f);
            HitFeedbackManager.Instance.TriggerHitFeedback(intensity);
        }
    }

    /// <summary>
    /// 生成揮擊特效
    /// </summary>
    private void SpawnSlashEffect(Vector2 direction, float range)
    {
        if (slashEffectPrefab == null)
        {
            // 如果沒有預製體，使用簡單的線條特效
            SpawnSimpleSlashEffect(direction, range);
            return;
        }
        
        // 計算特效位置
        Vector3 spawnPos = transform.position + (Vector3)(direction * slashOffset);
        
        // 計算旋轉角度
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.Euler(0, 0, angle);
        
        // 生成特效
        GameObject effect = Instantiate(slashEffectPrefab, spawnPos, rotation);
        effect.transform.localScale = slashScale;
        
        // 自動銷毀
        Destroy(effect, effectDuration);
    }

    /// <summary>
    /// 生成簡單揮擊特效（無預製體時使用）
    /// </summary>
    private void SpawnSimpleSlashEffect(Vector2 direction, float range)
    {
        // 創建一個簡單的特效物件
        GameObject effect = new GameObject("SlashEffect");
        effect.transform.position = transform.position + (Vector3)(direction * slashOffset);
        
        // 添加 Line Renderer 來顯示揮擊軌跡
        LineRenderer line = effect.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.startWidth = 0.1f;
        line.endWidth = 0.05f;
        line.startColor = new Color(1f, 1f, 1f, 0.8f);
        line.endColor = new Color(1f, 1f, 1f, 0f);
        
        // 使用預設材質
        line.material = new Material(Shader.Find("Sprites/Default"));
        
        // 設定線條位置
        Vector3 start = transform.position;
        Vector3 end = start + (Vector3)(direction * range);
        line.SetPosition(0, start);
        line.SetPosition(1, end);
        
        // 添加淡出效果
        SlashEffectFade fade = effect.AddComponent<SlashEffectFade>();
        fade.Initialize(effectDuration);
        
        Destroy(effect, effectDuration);
    }

    /// <summary>
    /// 生成命中特效
    /// </summary>
    private void SpawnHitEffect(Vector3 position)
    {
        if (hitEffectPrefab == null)
        {
            // 如果沒有預製體，使用簡單的粒子效果
            SpawnSimpleHitEffect(position);
            return;
        }
        
        GameObject effect = Instantiate(hitEffectPrefab, position, Quaternion.identity);
        Destroy(effect, effectDuration);
    }

    /// <summary>
    /// 生成簡單命中特效（無預製體時使用）
    /// </summary>
    private void SpawnSimpleHitEffect(Vector3 position)
    {
        // 創建一個簡單的命中效果
        GameObject effect = new GameObject("HitEffect");
        effect.transform.position = position;
        
        // 添加 Sprite Renderer
        SpriteRenderer sr = effect.AddComponent<SpriteRenderer>();
        sr.color = new Color(1f, 0.8f, 0f, 1f); // 金色
        sr.sortingOrder = 100;
        
        // 使用內建的圓形
        // 注意：這裡使用程式生成的簡單圖形
        Texture2D tex = new Texture2D(32, 32);
        for (int x = 0; x < 32; x++)
        {
            for (int y = 0; y < 32; y++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(16, 16));
                if (dist < 12)
                {
                    float alpha = 1f - (dist / 12f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
                else
                {
                    tex.SetPixel(x, y, Color.clear);
                }
            }
        }
        tex.Apply();
        sr.sprite = Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32f);
        
        // 添加縮放動畫
        HitEffectAnimation anim = effect.AddComponent<HitEffectAnimation>();
        anim.Initialize(effectDuration);
        
        Destroy(effect, effectDuration);
    }
}

/// <summary>
/// 揮擊特效淡出效果
/// </summary>
public class SlashEffectFade : MonoBehaviour
{
    private float duration;
    private float timer;
    private LineRenderer lineRenderer;

    public void Initialize(float dur)
    {
        duration = dur;
        timer = 0f;
        lineRenderer = GetComponent<LineRenderer>();
    }

    private void Update()
    {
        if (lineRenderer == null) return;
        
        timer += Time.deltaTime;
        float alpha = 1f - (timer / duration);
        
        Color startColor = lineRenderer.startColor;
        Color endColor = lineRenderer.endColor;
        
        startColor.a = alpha * 0.8f;
        endColor.a = alpha * 0.2f;
        
        lineRenderer.startColor = startColor;
        lineRenderer.endColor = endColor;
    }
}

/// <summary>
/// 命中特效動畫
/// </summary>
public class HitEffectAnimation : MonoBehaviour
{
    private float duration;
    private float timer;
    private SpriteRenderer spriteRenderer;
    private Vector3 startScale;

    public void Initialize(float dur)
    {
        duration = dur;
        timer = 0f;
        spriteRenderer = GetComponent<SpriteRenderer>();
        startScale = Vector3.one * 0.3f;
        transform.localScale = startScale;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        float progress = timer / duration;
        
        // 擴大並淡出
        float scale = 0.3f + (progress * 0.7f);
        transform.localScale = Vector3.one * scale;
        
        if (spriteRenderer != null)
        {
            Color c = spriteRenderer.color;
            c.a = 1f - progress;
            spriteRenderer.color = c;
        }
    }
}
