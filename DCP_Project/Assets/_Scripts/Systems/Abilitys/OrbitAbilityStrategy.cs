using System.ComponentModel.DataAnnotations;
using System.Numerics;

[CreateAssetMenu(fileName = "Orbit Ability Strategy", menuName = "AniDrag/Abilities/ShieldAbility")]
public class OrbitAbilityStrategy : AbilityStrategy
{
    public GameObject prefab;
    public float duration = 5f;
    public float heightOffset = 0.1f;
    public int count = 3;
    public float radious = 1f;
    
    [Tooltip("Rotations per second")]
    [Range(0.01f,10f)]public float rotationSpeed = 1;
    public override void Cast(GameObject user)
    {
        // Implement shield ability logic here
        Debug.Log($"{user.name} casts Orbit Ability!");
        SpawnInRadious(user.transform);
    }
    private void SpawnInRadious(Transform originPoint)
    {
        float angelStep = 360 / count;

        for (int i = 0; i <count; i++)
        {
            float angel = i * angelStep * MathF.Deg2Rad;

            Vector3 offset = new Vector3( MathF.Cos(angel), * radious, heightOffset, MathF.Sin(angel) * radious);

            var orbitPrefabInstance = Instantiate( prefab, originPoint.position + offset, Quaternion.Identity, originPoint);

            Destroy(orbitPrefabInstance ,duration);
        }

    }
}

// Swords orbiting around, SPawn 4 swords that track target
