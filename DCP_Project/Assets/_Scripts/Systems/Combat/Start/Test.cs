using System.Diagnostics;
public enum InputType
{
    Primary,
    Secondary,
    Reload,
    Block,
    Inspect,
    Aim
}

public enum InputPhase
{
    Pressed,
    Held,
    Released,
    Canceled
}

public interface IPlayerInput
{
    void InputSignal(InputType pInputType);
}
public class Controller : Monobehaviour, IPlayerInput
{
    private Weapon weapon;
    private GameObject owner;
    // well use uitys input system here
    void Update()
    {
        weapon.
    }

    public void InputSignal(InputType pInputType)
    {
        Weapon.InputSignal(pInputType);
    }
}

public class Weapon : ScriptableObject
{
    [field:SerializeField] public string weaponName;
    [field: SerializeField] private List<ActionSet> actionSets;
    private Deictionary<InputType, ActionStrategy> currentActionSet;

    private int swapCount = 0;
    private void Awake() {
        if(ActionSets.Count <= 0)
        {
            Debug.LogError("No action set inside Action sets, Please assign at least one");
            return;
        }
        currentActionSet = new();
        foreach(TriggerStrategy strategy in actionSets[swapCount])
        {
            currentActionSet.Add(strategy.strategyType, strategy);
        }
    }
    public void InputSignal(GameObject owner, InputType actionType, InputPhase phase)
    {
        currentActionSet[actionType].HandelSignal();
    }
}

[System.Serializable]
public class ActionSet
{
     [field: SerializeField] public List<TriggerStrategy> Strategies { get; private set; } = new();
}

[CreateAssetMenu(fileName = "Trigger Strategy", menuName = "AniDrag/Weapon/TriggerStrategie", order = 0)]
public class TriggerStrategy : ScruptableObject
{
     [field: SerializeField] public InputType StrategyType { get; private set; }
    [field: SerializeField] public ActionStrategy Action { get; private set; }

    public abstract void ActionTrigger(GameObject pOwner, InputPhase pPhase);

    protected void Execute(GameObject pOwner, float pStrength = 1f)
    {
        Action.Execute(pOwner, pStrength);
    }
}


[CreateAssetMenu(menuName = "Weapon/Triggers/Single")]
public class SingleTrigger : TriggerStrategy
{
    public override void ActionTrigger(GameObject pOwner, InputPhase pPhase)
    {
        if (pPhase == InputPhase.Pressed)
        {
            Execute(pOwner);
        }
    }
}




[CreateAssetMenu(fileName = "ActionStrategy", menuName = "AniDrag/Weapon/ActionStrategie")]
public abstract class ActionStrategy : ScriptableObject
{
    public abstract void Execute(GameObject pOwner, float pStrength);
}