using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileAbility", menuName = "AniDrag/Abilities/ProjectileAbility")]
public class AbilityProjectileStrategy : AbilityStrategy
{
    public GameObject projectilePrefab;
    public float speed = 10f;
    public float projectileLifetime = 5f;
    public int projectileCount = 1; // Number of projectiles to spawn
    public override void Cast(GameObject user)
    {
        // Implement projectile ability logic here
        Debug.Log($"{user.name} casts Projectile Ability!");
        for (int i = 0; i < projectileCount; i++)
        {
            var projectileInstance = Instantiate(projectilePrefab, user.transform.position, Quaternion.identity);
            Rigidbody rb = projectileInstance.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = user.transform.forward * speed;
            }
            Destroy(projectileInstance, projectileLifetime);
        }
    }
}