public abstract class WeaponResource : ScriptableObject
{
    public abstract void ConsumeResource(GameObject user, float amount);
    public abstract bool HasEnoughResource(GameObject user, float amount);
}

public class EnergyResource : WeaponResource
{
    [SerializeField] private float maxEnergy = 100f;
    [SerializeField] private float currentEnergy = 100f;

    public override void ConsumeResource(GameObject user, float amount)
    {
        user.GetComponent<Stats>().GetStat() -= amount;
        currentEnergy -= amount;
        currentEnergy = Mathf.Clamp(currentEnergy, 0f, maxEnergy);
    }

    public override bool HasEnoughResource(GameObject user, float amount)
    {
        return currentEnergy >= amount;
    }
}

//reference insert a ResourceStrategy to get the construction data in to a List,
//SO if we need a resource on the player we build a stat resurce refrence to the player here and on consume call it here as well.
//
//public class RuntimeResource