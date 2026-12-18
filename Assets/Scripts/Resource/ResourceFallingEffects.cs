using System.Collections;
using UnityEngine;

public class ResourceFallingEffects : MonoBehaviour
{
    [Header("Impact Effects")]
    [SerializeField] private ParticleSystem _impactParticles;

    [Header("Shrink")]
    [SerializeField] private float _shrinkDuration = 0.15f;
    [SerializeField] private Vector2 _shrinkRange = new Vector2(0.1f, 0.3f);

    private Coroutine _shrinkCoroutine;

    public void ResetEffects(Vector3 spawnScale)
    {
        StopShrinkCoroutine();
        transform.localScale = spawnScale;
    }

    public void PlayImpactEffect(Vector3 position, Vector3 impactVelocity, Vector3 impactNormal)
    {
        PlayParticles(position, impactVelocity, impactNormal);

        float shrinkAmount = Random.Range(_shrinkRange.x, _shrinkRange.y);
        StopShrinkCoroutine();
        _shrinkCoroutine = StartCoroutine(ShrinkResource(shrinkAmount));
    }

    private void StopShrinkCoroutine()
    {
        if (_shrinkCoroutine != null)
        {
            StopCoroutine(_shrinkCoroutine);
            _shrinkCoroutine = null;
        }
    }

    private void PlayParticles(Vector3 position, Vector3 impactVelocity, Vector3 impactNormal)
    {
        if (_impactParticles == null)
        {
            return;
        }

        Vector3 reflectedDirection = Vector3.Reflect(
            impactVelocity.normalized,
            impactNormal.normalized
        ).normalized;

        if (reflectedDirection.sqrMagnitude < 0.001f)
        {
            reflectedDirection = impactNormal.normalized;
        }

        position += impactNormal.normalized * 0.05f;

        ParticleSystem particles = Instantiate(
            _impactParticles,
            position,
            Quaternion.LookRotation(reflectedDirection)
        );

        var main = particles.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        particles.Play();

        float duration = main.duration + main.startLifetime.constantMax;
        Destroy(particles.gameObject, duration);
    }

    private IEnumerator ShrinkResource(float shrinkAmount)
    {
        Vector3 startScale = transform.localScale;
        Vector3 targetScale = startScale * (1f - shrinkAmount);
        float elapsed = 0f;

        while (elapsed < _shrinkDuration)
        {
            elapsed += Time.deltaTime;
            transform.localScale = Vector3.Lerp(startScale, targetScale, elapsed / _shrinkDuration);
            yield return null;
        }

        transform.localScale = targetScale;
        _shrinkCoroutine = null;
    }
}
