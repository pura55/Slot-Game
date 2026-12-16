using UnityEngine;

/// <summary>
/// バトルフィニッシュステート
/// 
/// バトル終了状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/BattleFinishState_Create")]
public class BattleFinishState : BattleStateBase
{
    /// @brief 状態突入を行います
    public override void Enter()
    {
        isEntered = true;
        battleEvent.ShowState(BattleState.IDLE);
    }

    /// @brief 状態処理を行います
    public override BattleStateBase Tick()
    {
        return nextState;
    }

    /// @brief 状態離脱を行います
    public override void Exit()
    {
        Debug.Log("バトルを終了します");
        participantManager.player.LeaveBattle();
        isEntered = false;
    }
}
