using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [Header("Tremor Leve")]
    [SerializeField] private float lightDuration = 0.05f;
    [SerializeField] private float lightMagnitude = 0.015f;

    [Header("Tremor Pesado")]
    [SerializeField] private float heavyDuration = 0.2f;
    [SerializeField] private float heavyMagnitude = 0.08f;

    [Header("Sincronia com Martelo")]
    [SerializeField] private float impactDelay = 0.08f;
    [SerializeField] private float doubleHitInterval = 0.22f;

    private Vector3 originalLocalPos;
    private Coroutine activeShake;

    private void Awake()
    {
        originalLocalPos = transform.localPosition;
    }

    public void ShakeLight(bool doubleHit = false)
    {
        RestartShake(doubleHit
            ? DoubleLightRoutine()
            : ShakeRoutine(lightDuration, lightMagnitude, 0f));
    }

    public void ShakeHeavy()
    {
        RestartShake(ShakeRoutine(heavyDuration, heavyMagnitude, impactDelay));
    }

    public void ShakeDefeat()
    {
        RestartShake(ShakeRoutine(heavyDuration * 1.8f, heavyMagnitude * 1.6f, impactDelay));
    }

    public void StopShake()
    {
        if (activeShake != null)
        {
            StopCoroutine(activeShake);
            activeShake = null;
        }

        transform.localPosition = originalLocalPos;
    }

    private void RestartShake(IEnumerator routine)
    {
        if (!SettingsUI.IsShakeEnabled)
            return;

        if (activeShake != null)
        {
            StopCoroutine(activeShake);
            transform.localPosition = originalLocalPos;
        }
        activeShake = StartCoroutine(routine);
    }

    private IEnumerator DoubleLightRoutine()
    {
        yield return ShakeRoutine(lightDuration, lightMagnitude, impactDelay);
        float secondDelay = Mathf.Max(0f, doubleHitInterval - lightDuration);
        yield return ShakeRoutine(lightDuration, lightMagnitude, secondDelay);
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude, float delay)
    {
        if (delay > 0f)
            yield return new WaitForSeconds(delay);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            float damper = 1f - (elapsed / duration);
            Vector2 offset = Random.insideUnitCircle * (magnitude * damper);
            transform.localPosition = originalLocalPos + new Vector3(offset.x, offset.y, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalLocalPos;
        activeShake = null;
    }
}