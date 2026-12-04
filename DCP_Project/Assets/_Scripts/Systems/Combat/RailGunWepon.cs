using UnityEngine;

[CreateAssetMenu(menuName = "Weapons/Strategies/Charged Weapon")]
public class ChargeWeaponStrategy : WeaponStrategy
{
    #region Serialized Fields

    [field: Header("Prefabs")]
    [field: SerializeField] 
    public GameObject ParticlePrefab { get; private set; }

    [field: SerializeField] 
    public GameObject BulletPrefab { get; private set; }

    [field: Header("Weapon Parameters")]
    [field: SerializeField, Min(0.01f)] 
    public float MaxChargeTime { get; private set; } = 10f;

    [field: SerializeField] 
    public float BulletSpeed { get; private set; } = 100f;

    [field: Header("Particle Parameters")]
    [field: SerializeField, Min(1)] 
    public int MaxParticles { get; private set; } = 5;

    [field: SerializeField] 
    public float ParticleSpacing { get; private set; } = 0.03f;

    [field: SerializeField] 
    public float ScaleFactor { get; private set; } = 0.01f;

    [field: Header("Damage")]
    [field: SerializeField] 
    public float PhysicalDamage { get; private set; } = 10f;

    [field: SerializeField] 
    public float FireDamage { get; private set; } = 5f;

    [field: Header("Audio Clips")]
    [field: SerializeField] 
    public AudioClip ChargeClip { get; private set; }

    [field: SerializeField] 
    public AudioClip FireClip { get; private set; }

    [field: SerializeField] 
    public AudioClip ParticleAppearClip { get; private set; }

    [field: Header("Charge Sound Progression")]
    [field: SerializeField, Range(0f, 1f)] 
    public float StartVolume { get; private set; } = 0.15f;

    [field: SerializeField, Range(0f, 1f)] 
    public float EndVolume { get; private set; } = 1f;

    [field: SerializeField, Range(0.1f, 3f)] 
    public float StartPitch { get; private set; } = 1f;

    [field: SerializeField, Range(0.1f, 3f)] 
    public float EndPitch { get; private set; } = 1f;

    [field: Header("Other Sound Volumes")]
    [field: SerializeField, Range(0f, 1f)] 
    public float FireVolume { get; private set; } = 1f;

    [field: SerializeField, Range(0f, 1f)] 
    public float ParticleVolume { get; private set; } = 0.4f;

    #endregion

    public override RunTimeWeaponStratgy Build(GameObject pOwner, Transform[] pDamageTransforms)
    {
        ChargedWeaponRuntimeStrategy runtime = pOwner.AddComponent<ChargedWeaponRuntimeStrategy>();

        runtime.Initialize(this, pDamageTransforms);

        return runtime;
    }
}