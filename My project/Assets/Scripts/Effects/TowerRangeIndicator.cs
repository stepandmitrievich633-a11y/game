using UnityEngine;

/// <summary>
/// Отображает радиус башни кругом на земле.
/// Использует LineRenderer.
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class TowerRangeIndicator : MonoBehaviour
{
    [Header("Circle Settings")]
    public int   segments   = 48;
    public float lineWidth  = 0.08f;
    public Color rangeColor = new Color(1f, 1f, 0f, 0.5f);

    private LineRenderer lr;

    private void Awake()
    {
        lr = GetComponent<LineRenderer>();
        lr.useWorldSpace = false;
        lr.loop          = true;
        lr.startWidth    = lineWidth;
        lr.endWidth      = lineWidth;

        var mat = new Material(Shader.Find("Sprites/Default"));
        lr.material = mat;
        lr.startColor = rangeColor;
        lr.endColor   = rangeColor;
        lr.enabled = false;
    }

    public void ShowRange(float radius)
    {
        lr.enabled = true;
        lr.positionCount = segments;
        for (int i = 0; i < segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;
            lr.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, 0.05f, Mathf.Sin(angle) * radius));
        }
    }

    public void HideRange() => lr.enabled = false;
}
