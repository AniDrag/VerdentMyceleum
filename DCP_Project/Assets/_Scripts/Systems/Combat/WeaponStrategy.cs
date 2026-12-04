using UnityEngine;

public abstract class WeaponStrategy : ScriptableObject
{
   public abstract void Trigger(GameObject user);
    public abstract void Setup(Weapon weaponData);

}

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