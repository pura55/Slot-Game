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

    }

　　private void StartBattle()
    {
        battleStateMachine.ChangeState(NextState(BattleState.START));
    }

    private void ActPlayer()
    {
        battleStateMachine.ChangeState(NextState(BattleState.PLAYER_ACTION));
    }

    private void ActEnemy()
    {
        battleStateMachine.ChangeState(NextState(BattleState.ENEMY_ACTION));
    }

    private void TurnEnd()
    {
        battleStateMachine.ChangeState(NextState(BattleState.TURN_END));
    }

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
