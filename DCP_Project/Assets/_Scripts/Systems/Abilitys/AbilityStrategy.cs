using UnityEngine;

public abstract class AbilityStrategy : ScriptableObject
{
    public abstract void Cast(GameObject user);
}



public class BuffAbilityStrategy : AbilityStrategy
{
    //public Stat statToBuff;
    public float buffDuration = 5f;
    public float buffAmount = 1.5f; // Example: Increase speed by 50%
    public override void Cast(GameObject user)
    {
        // Implement buff ability logic here
        Debug.Log($"{user.name} casts Buff Ability!");
        // Example: Apply buff to the user (this is just a placeholder)
        // user.GetComponent<PlayerStats>().ApplyBuff(buffAmount, buffDuration);
        // Use the EventBus to spawn an event on Get Buffed and process it in the PlayerStats script
    }
}