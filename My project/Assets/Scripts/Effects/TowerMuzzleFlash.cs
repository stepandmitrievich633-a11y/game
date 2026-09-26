using UnityEngine;
using System.Collections;

/// <summary>
/// Вспышка при выстреле башни. Прикрепи к точке выстрела.
/// </summary>
public class TowerMuzzleFlash : MonoBehaviour
{
    public ParticleSystem muzzleParticles;
    public Light          muzzleLight;
    public float          lightDuration = 0.05f;

    public void Flash()
    {
        muzzleParticles?.Play();
        if (muzzleLight != null) StartCoroutine(FlashLight());
    }

    private IEnumerator FlashLight()
    {
        muzzleLight.enabled = true;
        yield return new WaitForSeconds(lightDuration);
        muzzleLight.enabled = false;
    }
}
