using UnityEngine;
using System.Threading;

/// <summary>
/// バトルスタートステート
/// 
/// バトル開始状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/BattleStartState_Create")]
public class BattleStartState : BattleStateBase
{
    #region Config
    [SerializeField] private BattleEvent battleEvent; // バトルイベント
    [SerializeField] private BattleParticipantManager participantManager; // 参加者マネージャー
    [SerializeField] private float waitStart = 2f; // スタート待機時間
    #endregion

    #region State
    private float startedAt; // 状態開始時間
    #endregion

    /// @brief 状態突入を行います
    public override void Enter()
    {
        isEntered = true;
        startedAt = Time.time;
        participantManager.player.Ready();

        CheckTarget();

        Debug.Log("バトル準備に入ります！");
    }

    /// @brief 状態処理を行います
    public override BattleStateBase Tick()
    {
        if (!isEntered)
        {
            return null;
        }

        if(WaitForStart())
        {
            return nextState;
        }
        else
        {
            return null;
        }
    }

    /// @brief 状態離脱を行います
    public override void Exit()
    {
        participantManager.player.StartBattle();
        foreach (IBattleParticipant enemy in participantManager.enemies)
        {
            enemy.StartBattle();
        }
        isEntered = false;
    }

    /// @brief スタートを待機します
    private bool WaitForStart()
    {
        if(waitStart <= Time.time - startedAt)
        {
            return true;
        }
        else
        {
            return false;
        }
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
