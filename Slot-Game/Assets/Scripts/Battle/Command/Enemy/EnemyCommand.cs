using System.Collections.Generic;
using System.Threading;
using UnityEngine;

/// <summary>
/// 敵のコマンド
/// </summary>
[CreateAssetMenu(menuName = "Command/EnemyCommand_Create")]
public class EnemyCommand : CommandBase
{
    #region Config
    public EnemyCommandType enemyCommandType; // 行動の種類
    #endregion

    /// @brief コマンドを実行します
    public override void Execute(IBattleParticipant user, List<IBattleParticipant> target)
    {
        // ターゲットの参照先が存在しない場合処理を抜けます
        if (target.Count < 1)
        {
            Debug.Log("コマンド実行対象が存在しません");
            return;
        }

        CommandDelayAsync(user, target, Application.exitCancellationToken);
    }

    /// @brief コマンド発生の遅延を待機します
    protected override async void CommandDelayAsync(IBattleParticipant user, List<IBattleParticipant> target, CancellationToken token)
    {
        await Awaitable.WaitForSecondsAsync(commandDelay, token);

        // このコマンドに付属している効果を反映します
        foreach (CommandEffect effect in commandEffects)
        {
            effect.ApplyEffect(user, target);
        }

        user.ActionFinished();

        BattleStateObserver.EnemyBattleState = CharacterBattleState.IDLE;
    }
}
