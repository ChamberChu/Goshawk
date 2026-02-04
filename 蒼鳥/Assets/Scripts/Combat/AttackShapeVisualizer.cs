using UnityEngine;

/// <summary>
/// 攻擊形狀視覺化
/// 支援所有 AttackShapeType
/// </summary>
public class AttackShapeVisualizer : MonoBehaviour
{
    [Header("要顯示的形狀")]
    public AttackShape shape = AttackShape.DefaultArc;
    
    [Header("視覺設定")]
    [SerializeField] private bool showShape = true;
    [SerializeField] private Color shapeColor = new Color(1f, 0.3f, 0.3f, 0.5f);
    [SerializeField] private int segments = 24;
    
    // 網格元件
    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;
    private Mesh mesh;
    private Material material;

    private void Awake()
    {
        CreateMeshComponents();
    }

    private void CreateMeshComponents()
    {
        GameObject visualObj = new GameObject("ShapeVisual");
        visualObj.transform.SetParent(transform);
        visualObj.transform.localPosition = Vector3.up * 0.05f;
        visualObj.transform.localRotation = Quaternion.identity;
        
        meshFilter = visualObj.AddComponent<MeshFilter>();
        meshRenderer = visualObj.AddComponent<MeshRenderer>();
        
        mesh = new Mesh();
        mesh.name = "AttackShapeMesh";
        meshFilter.mesh = mesh;
        
        material = new Material(Shader.Find("Sprites/Default"));
        material.color = shapeColor;
        meshRenderer.material = material;
    }

    private void Update()
    {
        if (!showShape)
        {
            meshRenderer.enabled = false;
            return;
        }
        
        meshRenderer.enabled = true;
        material.color = shapeColor;
        UpdateMesh();
    }

    private void UpdateMesh()
    {
        switch (shape.shapeType)
        {
            case AttackShapeType.Arc:
                GenerateArcMesh();
                break;
            case AttackShapeType.Circle:
                GenerateCircleMesh();
                break;
            case AttackShapeType.Rectangle:
                GenerateRectangleMesh();
                break;
            case AttackShapeType.Line:
                GenerateLineMesh();
                break;
            case AttackShapeType.Ring:
                GenerateRingMesh();
                break;
            case AttackShapeType.Cone:
                GenerateConeMesh();
                break;
            case AttackShapeType.Point:
                GeneratePointMesh();
                break;
        }
    }

    private void GenerateArcMesh()
    {
        float halfAngle = shape.arcAngle * 0.5f;
        
        Vector3[] vertices = new Vector3[segments + 2];
        int[] triangles = new int[segments * 3];
        
        vertices[0] = Vector3.zero;
        
        for (int i = 0; i <= segments; i++)
        {
            float t = (float)i / segments;
            float angle = Mathf.Lerp(-halfAngle, halfAngle, t);
            float rad = angle * Mathf.Deg2Rad;
            
            vertices[i + 1] = new Vector3(
                Mathf.Sin(rad) * shape.range,
                0,
                Mathf.Cos(rad) * shape.range
            );
        }
        
        for (int i = 0; i < segments; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }
        
        ApplyMesh(vertices, triangles);
    }

    private void GenerateCircleMesh()
    {
        Vector3[] vertices = new Vector3[segments + 2];
        int[] triangles = new int[segments * 3];
        
        vertices[0] = Vector3.zero;
        
        for (int i = 0; i <= segments; i++)
        {
            float angle = (float)i / segments * 360f;
            float rad = angle * Mathf.Deg2Rad;
            
            vertices[i + 1] = new Vector3(
                Mathf.Sin(rad) * shape.range,
                0,
                Mathf.Cos(rad) * shape.range
            );
        }
        
        for (int i = 0; i < segments; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }
        
        ApplyMesh(vertices, triangles);
    }

    private void GenerateRectangleMesh()
    {
        float halfWidth = shape.width * 0.5f;
        
        Vector3[] vertices = new Vector3[4];
        int[] triangles = new int[6];
        
        vertices[0] = new Vector3(-halfWidth, 0, 0);
        vertices[1] = new Vector3(halfWidth, 0, 0);
        vertices[2] = new Vector3(halfWidth, 0, shape.range);
        vertices[3] = new Vector3(-halfWidth, 0, shape.range);
        
        triangles[0] = 0; triangles[1] = 2; triangles[2] = 1;
        triangles[3] = 0; triangles[4] = 3; triangles[5] = 2;
        
        ApplyMesh(vertices, triangles);
    }

    private void GenerateLineMesh()
    {
        float halfWidth = shape.lineWidth * 0.5f;
        
        Vector3[] vertices = new Vector3[4];
        int[] triangles = new int[6];
        
        vertices[0] = new Vector3(-halfWidth, 0, 0);
        vertices[1] = new Vector3(halfWidth, 0, 0);
        vertices[2] = new Vector3(halfWidth, 0, shape.range);
        vertices[3] = new Vector3(-halfWidth, 0, shape.range);
        
        triangles[0] = 0; triangles[1] = 2; triangles[2] = 1;
        triangles[3] = 0; triangles[4] = 3; triangles[5] = 2;
        
        ApplyMesh(vertices, triangles);
    }

    private void GenerateRingMesh()
    {
        int vertCount = (segments + 1) * 2;
        Vector3[] vertices = new Vector3[vertCount];
        int[] triangles = new int[segments * 6];
        
        for (int i = 0; i <= segments; i++)
        {
            float angle = (float)i / segments * 360f;
            float rad = angle * Mathf.Deg2Rad;
            
            float sin = Mathf.Sin(rad);
            float cos = Mathf.Cos(rad);
            
            vertices[i * 2] = new Vector3(sin * shape.innerRadius, 0, cos * shape.innerRadius);
            vertices[i * 2 + 1] = new Vector3(sin * shape.range, 0, cos * shape.range);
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

    private void GenerateConeMesh()
    {
        float halfStartWidth = shape.coneStartWidth * 0.5f;
        float halfEndWidth = shape.coneEndWidth * 0.5f;
        
        int vertCount = (segments + 1) * 2;
        Vector3[] vertices = new Vector3[vertCount];
        int[] triangles = new int[segments * 6];
        
        for (int i = 0; i <= segments; i++)
        {
            float t = (float)i / segments;
            float currentStartWidth = Mathf.Lerp(-halfStartWidth, halfStartWidth, t);
            float currentEndWidth = Mathf.Lerp(-halfEndWidth, halfEndWidth, t);
            
            vertices[i * 2] = new Vector3(currentStartWidth, 0, 0);
            vertices[i * 2 + 1] = new Vector3(currentEndWidth, 0, shape.range);
        }
        
        for (int i = 0; i < segments; i++)
        {
            int idx = i * 6;
            int v0 = i * 2;
            int v1 = i * 2 + 1;
            int v2 = i * 2 + 2;
            int v3 = i * 2 + 3;
            
            triangles[idx] = v0;
            triangles[idx + 1] = v1;
            triangles[idx + 2] = v2;
            triangles[idx + 3] = v2;
            triangles[idx + 4] = v1;
            triangles[idx + 5] = v3;
        }
        
        ApplyMesh(vertices, triangles);
    }

    private void GeneratePointMesh()
    {
        // 在目標位置畫一個小圓
        Vector3 center = new Vector3(0, 0, shape.range);
        int pointSegments = 16;
        
        Vector3[] vertices = new Vector3[pointSegments + 2];
        int[] triangles = new int[pointSegments * 3];
        
        vertices[0] = center;
        
        for (int i = 0; i <= pointSegments; i++)
        {
            float angle = (float)i / pointSegments * 360f;
            float rad = angle * Mathf.Deg2Rad;
            
            vertices[i + 1] = center + new Vector3(
                Mathf.Sin(rad) * shape.pointRadius,
                0,
                Mathf.Cos(rad) * shape.pointRadius
            );
        }
        
        for (int i = 0; i < pointSegments; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }
        
        ApplyMesh(vertices, triangles);
    }

    private void ApplyMesh(Vector3[] vertices, int[] triangles)
    {
        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
    }

    /// <summary>
    /// 設定形狀
    /// </summary>
    public void SetShape(AttackShape newShape)
    {
        shape = newShape;
    }

    /// <summary>
    /// 設定顏色
    /// </summary>
    public void SetColor(Color color)
    {
        shapeColor = color;
        if (material != null) material.color = color;
    }

    /// <summary>
    /// 顯示/隱藏
    /// </summary>
    public void SetVisible(bool visible)
    {
        showShape = visible;
    }

    private void OnDestroy()
    {
        if (material != null) Destroy(material);
        if (mesh != null) Destroy(mesh);
    }
}
