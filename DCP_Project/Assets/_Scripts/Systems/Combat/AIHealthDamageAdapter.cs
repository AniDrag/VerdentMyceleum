using AniDrag.AI;
using UnityEngine;

/// <summary>Optional bridge from the existing AI combat API to generic character health.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(CharacterHealthComponent))]
public sealed class AIHealthDamageAdapter : MonoBehaviour, IAIDamageReceiver
{
    private IDamagable receiver;
    public void ReceiveDamage(in AIDamage damage)
    {
        if (!isActiveAndEnabled) return;
        if (receiver == null) receiver = GetComponent<CharacterHealthComponent>();
        if (receiver.CanTakeDamage()) receiver.TakeDamage(damage.Amount, damage.Source);
    }
}
