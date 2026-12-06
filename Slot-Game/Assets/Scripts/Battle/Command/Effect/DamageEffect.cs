using System.Collections.Generic;
using System.Threading;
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

    public override void ApplyEffect(GameObject user, List<GameObject> targets)
    {
        foreach (GameObject target in targets)
        {
            if (target == null)
            {
                continue;
            }

            IDamageable damageable = target.GetComponent<IDamageable>();

            damageable.Damaged(damageAmount);
        }
    }
}
