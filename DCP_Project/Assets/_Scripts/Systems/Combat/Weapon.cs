using System.Collections.Generic;
using UnityEngine;

public class Weapon : ScriptableObject 
{

    [SerializeField] private List<WeaponStrategyEntry> strategies;
}
[System.Serializable]
public class  WeaponStrategyEntry
{
    [SerializeField] private WeaponStrategy strategy;
    [SerializeField] private WeaponActionType type;
}

public enum WeaponActionType
{
    PrimaryAttack,
    SecondaryAttack,
    Block,
    Reload,
    Aim,
    Inspect,
    SwapMode,

}