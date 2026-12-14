using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

/// <summary>
/// バーチャルエフェクトを発生させるコマンド
/// </summary>
[CreateAssetMenu(menuName = "Command/Effect/VisualEffect_Create")]
public class VisualEffect : CommandEffect
{
    #region Config
    [SerializeField] private GameObject generateVisualEffect; // エフェクト
    #endregion

    public override void ApplyEffect(IBattleParticipant user, List<IBattleParticipant> targets)
    {
        foreach (IBattleParticipant target in targets)
        {
            if (target == null)
            {
                continue;
            }

            Vector3 targetPosition = target.Position;

            Instantiate(generateVisualEffect, targetPosition, Quaternion.identity);
        }
    }
}
