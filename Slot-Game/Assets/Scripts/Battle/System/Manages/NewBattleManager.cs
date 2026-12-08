using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 新バトルマネージャー
/// </summary>
public class NewBattleManager : MonoBehaviour
{
    #region Config
    [Header("State")]
    [SerializeField] private BattleStateMachine battleStateMachine; // ステートマシーン
    [SerializeField] private List<BattleStateBase> battleStates; // 各ステート

    [Header("Event")]
    [SerializeField] private BattleEvent battleEvent; // バトルイベント

    [Header("ParticipantManager")]
    [SerializeField] private BattleParticipantManager participantManager; // 参加者管理マネジャー
    #endregion

    private void OnEnable()
    {
        battleEvent.OnBattleStart += StartBattle;
    }

    private void OnDisable()
    {
        battleEvent.OnBattleStart -= StartBattle;
    }

    private void Start()
    {
        IdleBattle();
    }

    /// @brief バトルの待機をします
    private void IdleBattle()
    {
        battleStateMachine.ChangeState(NextState(BattleState.IDLE));
    }

    /// @brief バトルをスタートします
　　private void StartBattle()
    {
        if(battleStateMachine.CurrentState.State != BattleState.IDLE)
        {
            return;
        }

        battleStateMachine.ChangeState(NextState(BattleState.START));
    }

    /// @brief プレイヤーのターンを開始します
    private void ActPlayer()
    {
        battleStateMachine.ChangeState(NextState(BattleState.PLAYER_ACTION));
    }

    /// @brief 敵のターンを開始します
    private void ActEnemy()
    {
        battleStateMachine.ChangeState(NextState(BattleState.ENEMY_ACTION));
    }

    /// @brief ターンを終了します
    private void TurnEnd()
    {
        battleStateMachine.ChangeState(NextState(BattleState.TURN_END));
    }

    /// @brief 保有する次のバトル状態を返します
    /// @param nextState 次の状態
    private BattleStateBase NextState(BattleState nextState)
    {
        for(int i = 0; i < battleStates.Count; i++)
        {
            if(battleStates[i].State != nextState)
            {
                continue;
            }

            return battleStates[i];
        }

        Debug.LogError("ステートがありません");
        return null;
    }
}
