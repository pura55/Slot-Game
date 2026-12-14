using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// ターンリダクションエフェクト
/// 
/// ターンを減少させるコマンド効果
/// </summary>
[CreateAssetMenu(menuName = "Command/Effect/TurnReductionEffect_Create")]
public class TurnReductionEffect : CommandEffect
{
    [SerializeField] private int reductionTurn = 1; // 減少ターン

    public override void ApplyEffect(IBattleParticipant user, List<IBattleParticipant> targets)
    {
        foreach (IBattleParticipant target in targets)
        {
            if(target == null)
            {
                continue;
            }

            SimpleEnemyAI enemyAI;

            if (target.TryGet<SimpleEnemyAI>(out enemyAI))
            {
                enemyAI.ReduceTurn(reductionTurn);
            }
        }
    }
}
