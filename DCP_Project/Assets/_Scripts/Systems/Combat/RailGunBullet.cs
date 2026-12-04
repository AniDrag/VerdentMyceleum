using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ExplosiveProjectile : Projectile
{
    [Header("Explosion")]
    [SerializeField] private float minExplosionRadius = 1f;
    [SerializeField] private float maxExplosionRadius = 8f;
    [SerializeField] private float explosionImpulse = 20f;
    [SerializeField] private LayerMask explosionLayers = ~0;
    [SerializeField] private GameObject explosionPrefab;

    [Header("Explosion Sound")]
    [SerializeField] private AudioClip explosionClip;
    [SerializeField, Range(0f, 1f)] private float explosionVolume = 1f;
    [SerializeField] private float soundMinDistance = 5f;
    [SerializeField] private float soundMaxDistance = 150f;

    [Header("Bullet")]
    [SerializeField] private float lifetime = 5f;

    private float explosionRadius;
    private bool exploded;

    public void Launch(DamageData damageData,Vector3 direction, float speed, float charge01 = 1f)
    {
        explosionRadius = Mathf.Lerp(
            minExplosionRadius,
            maxExplosionRadius,
            Mathf.Clamp01(charge01)
        );

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;

        rb.AddForce(
            direction.normalized * speed,
            ForceMode.VelocityChange
        );

        Destroy(gameObject, lifetime);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (exploded) return;
        exploded = true;

        Vector3 position = collision.GetContact(0).point;

        PlayExplosionSound(position);

        if (explosionPrefab != null)
        {
            GameObject effect = Instantiate(
                explosionPrefab,
                position,
                Quaternion.identity
            );

            effect.transform.localScale *= explosionRadius;
            Destroy(effect, 5f);
        }

        Collider[] hits = Physics.OverlapSphere(
            position,
            explosionRadius,
            explosionLayers,
            QueryTriggerInteraction.Ignore
        );

        var affectedBodies = new HashSet<Rigidbody>();

        foreach (Collider hit in hits)
        {
            Rigidbody body = hit.attachedRigidbody;

            if (body != null && affectedBodies.Add(body))
            {
                body.AddExplosionForce(
                    explosionImpulse,
                    position,
                    explosionRadius,
                    0f,
                    ForceMode.Impulse
                );
            }
        }

        Destroy(gameObject);
    }

    void PlayExplosionSound(Vector3 position)
    {
        if (explosionClip == null) return;

        // Separate object so destroying the bullet won't stop the sound.
        GameObject soundObject = new GameObject("Explosion Sound");
        soundObject.transform.position = position;

        AudioSource source = soundObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.clip = explosionClip;
        source.volume = explosionVolume;
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = Mathf.Max(0.01f, soundMinDistance);
        source.maxDistance = Mathf.Max(
            source.minDistance + 0.01f,
            soundMaxDistance
        );

        source.Play();

        Destroy(soundObject, explosionClip.length + 0.1f);
    }
}