[CreateAssetMenu(fileName = "ShieldAbility", menuName = "AniDrag/Abilities/ShieldAbility")]
public class AreaOfEffectAbilityStrategy : AbilityStrategy
{
    public GameObject areaOfEffectPrefab;
    public float duration = 5f;
    public float heightOffset = 0.1f;
    public override void Cast(GameObject user)
    {
        // Implement shield ability logic here
        Debug.Log($"{user.name} casts Shield Ability!");
        var areaOfEffectInstance = Instantiate(areaOfEffectPrefab, user.transform.position, Quaternion.identity);
        Destroy(areaOfEffectInstance, duration);
    }
}
// Healing to allies, Shild bubble