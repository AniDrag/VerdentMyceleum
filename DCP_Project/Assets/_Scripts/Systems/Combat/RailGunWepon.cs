using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RailGunWepon : MonoBehaviour
{
    [Header("Keycodes")]
    [SerializeField] private KeyCode FieringKey = KeyCode.Mouse0;
    [SerializeField] private KeyCode Equip = KeyCode.X;

    [Header("Transforms")]
    [SerializeField] private Transform point;
    [SerializeField] private Transform chargePoint;
    [SerializeField] private Transform arm;

    [Header("Prefabs")]
    [SerializeField] private GameObject circlePrefab;
    [SerializeField] private RailGunBullet bulletPrefab;

    [Header("Weapon Parameters")]
    [SerializeField, Min(0.01f)] private float equipSpeed = 60f;
    [SerializeField] private float chargeTime;
    [SerializeField, Min(0.01f)] private float maxChargeTime = 10f;
    [SerializeField, Min(1)] private int maxCircles = 5;
    [SerializeField] private float circleSpacing = 0.03f;
    [SerializeField] private float scaleFactor = 0.01f;
    [SerializeField] private float bulletSpeed = 100f;

    [Header("Audio Sources - Assign Two Different Sources")]
    [SerializeField] private AudioSource chargeSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip chargeClip;
    [SerializeField] private AudioClip fireClip;
    [SerializeField] private AudioClip circleAppearClip;

    [Header("Charge Sound Progression")]
    [SerializeField, Range(0f, 1f)] private float startVolume = 0.15f;
    [SerializeField, Range(0f, 1f)] private float endVolume = 1f;

    // Keep both at 1 to preserve the charge clip's timing.
    [SerializeField, Range(0.1f, 3f)] private float startPitch = 1f;
    [SerializeField, Range(0.1f, 3f)] private float endPitch = 1f;

    [Header("Other Sound Volumes")]
    [SerializeField, Range(0f, 1f)] private float fireVolume = 1f;
    [SerializeField, Range(0f, 1f)] private float circleVolume = 0.4f;

    private readonly List<GameObject> chargeCircles = new();

    private bool isEquipped;
    private bool isCharging;
    private Coroutine equipRutine;

    void Awake()
    {
        if (chargeSource != null)
        {
            chargeSource.playOnAwake = false;
            chargeSource.loop = false;
            chargeSource.Stop();
        }

        if (sfxSource != null)
        {
            sfxSource.playOnAwake = false;
            sfxSource.loop = false;
            sfxSource.Stop();
        }
    }

    void Update()
    {
        EquipWeapon();

        if (!isEquipped || equipRutine != null)
            return;

        FieringInput();
    }

    void EquipWeapon()
    {
        if (!Input.GetKeyDown(Equip))
            return;

        ClearCharge();
        isEquipped = !isEquipped;

        if (equipRutine != null)
        {
            StopCoroutine(equipRutine);
            equipRutine = null;
        }

        equipRutine = StartCoroutine(EquipWeaponCorutine());
    }

    private IEnumerator EquipWeaponCorutine()
    {
        // Let StartCoroutine assign the handle before finishing.
        yield return null;

        Quaternion target = Quaternion.Euler(
            isEquipped ? -90f : 0f,
            0f,
            0f
        );

        while (Quaternion.Angle(arm.localRotation, target) > 0.1f)
        {
            arm.localRotation = Quaternion.RotateTowards(
                arm.localRotation,
                target,
                Mathf.Max(equipSpeed, 0.01f) * Time.deltaTime
            );

            yield return null;
        }

        arm.localRotation = target;
        equipRutine = null;
    }

    void FieringInput()
    {
        if (Input.GetKey(FieringKey))
        {
            if (!isCharging)
                BeginCharge();

            chargeTime = Mathf.Min(
                chargeTime + Time.deltaTime,
                maxChargeTime
            );

            float charge01 = GetChargeAmount();

            UpdateChargeSound(charge01);
            SpawnCircles(charge01);
        }

        if (Input.GetKeyUp(FieringKey) && isCharging)
        {
            // Save the charge before clearing it.
            float charge01 = GetChargeAmount();

            ClearCharge();
            Fire(charge01);
        }
    }

    float GetChargeAmount()
    {
        return Mathf.Clamp01(
            chargeTime / Mathf.Max(maxChargeTime, 0.01f)
        );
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

    void SpawnCircles(float charge01)
    {
        int wantedCircles = Mathf.FloorToInt( charge01 * maxCircles);

        bool spawnedAny = false;

        while (chargeCircles.Count < wantedCircles)
        {
            int index = chargeCircles.Count;

            GameObject circle = Instantiate(circlePrefab, chargePoint
            );

            circle.transform.localPosition = -Vector3.forward * circleSpacing * index;

            circle.transform.localRotation = Quaternion.identity;

            circle.transform.localScale *= 1f + scaleFactor * Random.Range(.4f,5f);

            chargeCircles.Add(circle);
            spawnedAny = true;
        }

        if (spawnedAny)
            PlaySfx(circleAppearClip, circleVolume);
    }

    void Fire(float charge01)
    {
        RailGunBullet bullet = Instantiate(
            bulletPrefab,
            point.position,
            point.rotation
        );

        bullet.Launch(
            point.forward,
            bulletSpeed,
            charge01
        );

        PlaySfx(fireClip, fireVolume);
    }

    void PlaySfx(AudioClip clip, float volume)
    {
        if (sfxSource != null && clip != null)
            sfxSource.PlayOneShot(clip, volume);
    }

    void ClearCharge()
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
}