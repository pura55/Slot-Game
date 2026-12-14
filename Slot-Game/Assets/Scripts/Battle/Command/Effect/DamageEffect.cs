using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ダメージを与えるコマンド効果
/// </summary>
[CreateAssetMenu(menuName = "Command/Effect/DamageEffect_Create")]
public class DamageEffect : CommandEffect
{
    #region Config
    [SerializeField] private int damageAmount = 10; // ダメージ量
    #endregion

    #region State
    public int DamageAmount { set { damageAmount = value; } }
    #endregion

    public override void ApplyEffect(IBattleParticipant user, List<IBattleParticipant> targets)
    {
        foreach (IBattleParticipant target in targets)
        {
            if (target == null)
            {
                continue;
            }

            IDamageable damageable = target.Damageable;
            damageable.Damaged(damageAmount);
        }
    }
}
