using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// ‰ñ•œŒø‰Ê‚ð—^‚¦‚éƒRƒ}ƒ“ƒh
/// </summary>
[CreateAssetMenu(menuName = "Command/Effect/HealEffect_Create")]
public class HealEffect : CommandEffect
{
    public  int healAmount = 50; // ‰ñ•œ—Ê

    public override void ApplyEffect(IBattleParticipant user, List<IBattleParticipant> targets)
    {
        IHealable healable;
        
        if (user.TryGet<IHealable>(out healable))
        {
            healable.Healed(healAmount);
        }
    }
}
