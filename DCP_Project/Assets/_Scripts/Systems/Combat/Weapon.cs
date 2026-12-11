using System.Collections.Generic;
using UnityEngine;

public class Weapon : ScriptableObject 
{
    [SerializeField] private string weaponName;
    /**
    We need weapon Damage Data prefab
    THen Amunition behaviour? So I press Primary action? Action.ConsumeResource -> ResourceStrategy.Consumeresource(PrimaryAction.ActionCost); IS a bool if passses I attack
    TriggerAction(PrimaryAction.ActionType, ActionPhase phase, GameObject user) -> WeaponStrategy.Trigger(user) -> WeaponStrategy.WeaponActionType.PrimaryAction
    */

    [System.Serializable]
    class  WeaponStrategyEntry
    {
        [SerializeField] private WeaponStrategy strategy;
        [SerializeField] private WeaponActionType strategyType;
    }

    [SerializeField] private List<WeaponStrategyEntry> strategiesList;
    private Dictionary<WeaponActionType, RunTimeWeaponStratgy> strategies;

    private void SetupEnjectors()
    {
        foreach (WeaponStrategyEntry entry in strategiesList)
        {
            strategies.Add(entry.strategyType, entry.strategy.Build(owner, damageTransforms ));
            entry.strategy.Setup(this);
            //missing on consume resource entry
        }
    }
    public void TriggerAction(WeaponActionType actionType, ActionPhase phase, GameObject user)
    {
        if (!strategies.ContainsKey(actionType))
        {
            Debug.LogWarning($"Weapon {weaponName} does not have a strategy for action type {actionType}");
            return;
        }

        var strategy = strategies[actionType];

        switch (phase)
        {
            case ActionPhase.Pressed:
                strategy.Pressed(user);
                break;
            case ActionPhase.Held:
                strategy.Held(user);
                break;
            case ActionPhase.Released:
                strategy.Released(user);
                break;
            case ActionPhase.Canceled:
                strategy.Canceled(user);
                break;
            default:
                Debug.LogWarning($"Unknown action phase: {phase}");
                break;
        }
    }
}

public enum ActionPhase
{
    Pressed,
    Held,
    Released,
    Canceled
}
