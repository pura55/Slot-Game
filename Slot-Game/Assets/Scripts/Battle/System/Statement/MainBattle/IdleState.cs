using UnityEngine;

/// <summary>
/// アイドルステート
/// 
/// 待機状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/IdleState_Create")]
public class IdleState : BattleStateBase
{

    #region State
    protected bool isStartRequested; // 開始リクエストが来たかどうか
    #endregion

    /// @brief 状態突入を行います
    public override void Enter()
    {
        isStartRequested = false;

        ParticipantReset();

        battleEvent.OnPrepareBattle += OnStartRequested;
    }

    /// @brief 状態処理を行います
    public override BattleStateBase Tick()
    {
        if(isStartRequested)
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
        battleEvent.OnPrepareBattle -= OnStartRequested;
    }

    /// @brief スターとのリクエストを行います
    protected void OnStartRequested() => isStartRequested = true;
    
    /// @brief 参加者のリセットを行います
    protected void ParticipantReset()
    {
        participantManager.ClearEnemies();
        participantManager.ResetBossFlag();
    }
}