using UnityEngine;
using System.Collections.Generic;
using System.Threading;

/// <summary>
/// バトルスタートステート
/// 
/// バトル開始状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/BattleStartState_Create")]
public class BattleStartState : BattleStateBase
{
    [SerializeField] private BattleEvent battleEvent; // バトルイベント
    [SerializeField] private BattleParticipantManager participantManager; // 参加者マネージャー
    [SerializeField] private float waitStart = 2f; // スタート待機時間
    /// @brief 状態突入を行います
    public override void Enter()
    {
        Tick();
    }

    /// @brief 状態処理を行います
    public override void Tick()
    {
        Debug.Log("バトル準備に入ります！");
        participantManager.player.Ready();

        Debug.Log("バトル準備に入ります！");
        CheckTarget();

        Debug.Log("バトル準備に入ります！");
        WaitForStart(Application.exitCancellationToken);
    }

    /// @brief 状態離脱を行います
    public override void Exit()
    {
        participantManager.player.StartBattle();
        foreach (IBattleParticipant enemy in participantManager.enemies)
        {
            enemy.StartBattle();
        }
    }

    /// @brief スタートを待機します
    private async void WaitForStart(CancellationToken token)
    {
        await Awaitable.WaitForSecondsAsync(waitStart, token);

        battleEvent.EventPlayerAction();
    }

    /// @brief 攻撃する場合のターゲット確認を行います
    private void CheckTarget()
    {
        participantManager.player.Battleable.EffectTargets.Clear();

        foreach (IBattleParticipant participant in participantManager.enemies)
        {
            participantManager.player.Battleable.EffectTargets.Add(participant.Battleable);
        }

        foreach (IBattleParticipant participant in participantManager.enemies)
        {
            participant.Battleable.EffectTargets.Clear();
            participant.Battleable.EffectTargets.Add(participantManager.player.Battleable);
        }

    }
}
