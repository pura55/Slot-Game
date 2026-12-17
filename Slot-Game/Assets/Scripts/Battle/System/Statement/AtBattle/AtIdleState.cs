using UnityEngine;

/// <summary>
/// ＡＴアイドルステート
/// 
/// AＴ待機状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/AtIdleState_Create")]
public class AtIdleState : IdleState
{

    /// @brief 状態突入を行います
    public override void Enter()
    {
        isStartRequested = false;

        ParticipantReset();

        battleEvent.OnBattleStart += OnStartRequested;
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
        battleEvent.OnBattleStart -= OnStartRequested;
    }
}