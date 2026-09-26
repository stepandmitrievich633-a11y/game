using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Полоска HP над врагом (World Space Canvas).
/// </summary>
public class HealthBar : MonoBehaviour
{
    public Image fillImage;
    public Color fullColor  = Color.green;
    public Color emptyColor = Color.red;

    private int maxHP;
    private Camera cam;

    private void Start() => cam = Camera.main;

    private void LateUpdate()
    {
        // Всегда смотрит на камеру
        if (cam) transform.LookAt(transform.position + cam.transform.rotation * Vector3.forward,
                                   cam.transform.rotation * Vector3.up);
    }

    public void SetMaxHP(int hp)
    {
        maxHP = hp;
        SetHP(hp);
    }

    public void SetHP(int hp)
    {
        if (fillImage == null) return;
        float t = maxHP > 0 ? (float)hp / maxHP : 0;
        fillImage.fillAmount = t;
        fillImage.color = Color.Lerp(emptyColor, fullColor, t);
    }
}
