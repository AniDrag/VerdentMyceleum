using System;
using UnityEngine;

public abstract class WeaponStrategy : ScriptableObject
{
    public abstract RunTimeWeaponStratgy Build(GameObject pOwner, Transform[] pDamageTransforms);
}

public abstract class RunTimeWeaponStratgy : MonoBehaviour
{
    public Action<float> ConsumeResource;

    public abstract void Pressed(GameObject pUser);
    public abstract void Held(GameObject pUser);
    public abstract void Released(GameObject pUser);
    public abstract void Canceled(GameObject pUser);
    public abstract void Setup(Weapon pWeaponData);
}

[System.Serializable]
public class AnimationSet
{
    public AnimationClip Anticipation;
    public AnimationClip Main;
    public AnimationClip Recovery;
}
// an animation set, A mele atack buildr?
public class MeleeWeaponStrategy : WeaponStrategy
{
    public float damage = 10f; // Needs to be injected
    public float attackRange = 2f;
    public float windupTime = 0.5f; // Time before the attack is executed
    public float attackTime = 0.2f; // Time the attack takes to execute
    public float recoveryTime = 1f; // Time before the next attack can be initiated / the animation recovery time
    public int combos = 1; // Number of attacks in a combo
    // public meleHitBoxLogic hitboxLogic; // Reference to the hitbox logic script// also a strategy?

    private GameObject owner;
    private Weapon weaponData;

    private float attackContinueBuffer = 0.2f; // Buffer time to continue the attack combo
    private float lastAttackTime = -Mathf.Infinity; // Time of the last attack
    public override void Trigger(GameObject user)
    {
        // Implement melee weapon logic here
        Debug.Log($"{user.name} attacks with Melee Weapon!");
        AttackTrigger();

    }
    public override void Setup(Weapon weaponData)
    {
        // Implement setup logic for melee weapon here
        Debug.Log($"Setting up Melee Weapon with damage: {damage}, range: {attackRange}");
    }

    private void AttackTrigger() {
        //Attack step get, Buffer time akak last attack time, ? add phase to this if we holding the triggrt down.
        if(Time.time - lastAttackTime < attackContinueBuffer)
        {
            // Continue the combo
            Debug.Log("Continuing combo attack!");
        }
        else
        {
            // Start a new attack
            Debug.Log("Starting new attack!");
        }    
    }
}


public class ChargedWeaponRuntimeStrategy : MonoBehaviour
{
    private ChargeWeaponStrategy data;

    //-------------------------------------
    // Transforms
    //-------------------------------------
    private Transform point;//origin its own origin ,get on the wapon.
    private Transform chargePoint; // get from damageTransforms multiple barrels, if its a multi hitbox enable dissable whatever


    //-------------------------------------
    //Audio
    // ------------------------------------
    private AudioSource chargeSource;
    private AudioSource sfxSource;
    private AudioClip chargeClip;
    private AudioClip fireClip;
    private AudioClip particleAppearClip;

    //-------------------------------------
    // Other params
    // ------------------------------------

    private readonly List<GameObject> chargeCircles = new();

    private bool isEquipped;
    private bool isCharging;

    private float chargeTime = 0;
    public override void Setup(Weapon pWeaponData)
    {
        // Reserved for weapon-level data injection.
        // Currently all required configuration comes from data.
    }

    public void Initialize(ChargeWeaponStrategy pData, Transform[] pDamageTransforms)
    {
        data = pData;
        point = transform;

        chargePoint = pDamageTransforms != null && pDamageTransforms.Length > 0 && pDamageTransforms[0] != null
            ? pDamageTransforms[0] : point;

        chargeSource = CreateAudioSource();
        sfxSource = CreateAudioSource();
    }
    public override void Pressed(GameObject user)
    {
        if (!isCharging)
        {
            ClearCharge();
        }

        BeginCharge();
    }
    public override void Held(GameObject user)
    {            
        if (!isCharging)
        {
            return;
        }
            
        chargeTime = GetChargeAmount();

        float charge01 = GetCharge01();

        UpdateChargeSound(charge01);
        SpawnParticles(charge01);
    }

    public override void Relessed(GameObject user)
    {
        if (!isCharging)
        {
            return;
        }

        float charge01 =GetCharge01();

        ResetCharge();
        
        Fire(pUser, charge01);
    }
#region  Private API

    private AudioSource CreateAudioSource()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();

        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 1f;

        return source;
    }
    
    #region  Charge Settings

    private float GetCharge01()
    {
        return Mathf.Clamp01(chargeTime / Mathf.Max(data.MaxChargeTime, 0.01f));
    }
    private float GetChargeAmount()
    {
        return Mathf.Min(chargeTime + Time.deltaTime, data.MaxChargeTime);
    }

    void BeginCharge()
    {
        isCharging = true;
        chargeTime = 0f;

        if (chargeSource != null && chargeClip != null)
        {
            chargeSource.clip = chargeClip;
            chargeSource.loop = false;
            chargeSource.volume = startVolume;
            chargeSource.pitch = startPitch;
            chargeSource.Play();
        }
    }

    void UpdateChargeSound(float charge01)
    {
        if (chargeSource == null)
            return;

        chargeSource.volume = Mathf.Lerp(
            startVolume,
            endVolume,
            charge01
        );

        chargeSource.pitch = Mathf.Lerp(
            startPitch,
            endPitch,
            charge01
        );
    }

    void ClearCharge() // change name to newtral Particle effects or what not
    {
        isCharging = false;
        chargeTime = 0f;

        if (chargeSource != null)
            chargeSource.Stop();

        foreach (GameObject circle in chargeCircles)
        {
            if (circle != null)
                Destroy(circle);
        }

        chargeCircles.Clear();
    }

    private void ResetCharge()
    {
        isCharging = false;
        chargeTime = 0f;

        if (chargeSource != null)
            chargeSource.Stop();

        ClearParticles();
    }

    

#endregion


    void SpawnParticle(float charge01)
    {
        int wantedParticles = Mathf.FloorToInt( charge01 * maxParticles);

        bool spawnedAny = false;

        while (chargeCircles.Count < wantedParticles)
        {
            int index = chargeCircles.Count;

            GameObject particle = Instantiate(particlePrefab, chargePoint);

            particle.transform.localPosition = -Vector3.forward * particleSpacing * index;

            particle.transform.localRotation = Quaternion.identity;

            particle.transform.localScale *= 1f + scaleFactor * Random.Range(.4f,5f);

            chargeCircles.Add(particle);
            spawnedAny = true;
        }

        if (spawnedAny)
        {
            PlaySfx(particleAppearClip, circleVolume);
        }
    }

    void Fire(float charge01)
    {
        GameObject bullet = Instantiate(
            bulletPrefab,
            point.position,
            point.rotation
        );
        bullet.TryGetComponent<Projectile>(out var projectile);
        if (projectile == null)
        {
            Debug.LogError("Bullet prefab does not have a Projectile component.");
            return;
        }
        projectile.Launch(
            new DamageData(gameObject)
            .AddDamage(10f * charge01, DamageType.Physical)
            .AddDamage(5f * charge01, DamageType.Fire),
            point.forward,
            bulletSpeed,
            charge01
        );
        ConsumeResource?.Invoke(ResourcePerShot);

        PlaySfx(fireClip, fireVolume);
    }

    void PlaySfx(AudioClip clip, float volume)
    {
        if (sfxSource != null && clip != null)
            sfxSource.PlayOneShot(clip, volume);
    }

   

    void OnDisable()
    {
        if (equipRutine != null)
        {
            StopCoroutine(equipRutine);
            equipRutine = null;
        }

        ClearCharge();

        if (sfxSource != null)
            sfxSource.Stop();
    }
#endregion

}


