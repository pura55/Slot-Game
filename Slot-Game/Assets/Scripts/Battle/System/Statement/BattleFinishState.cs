using UnityEngine;

/// <summary>
/// バトルスタートステート
/// 
/// バトル開始状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/BattleFinishState_Create")]
public class BattleFinishState : BattleStateBase
{
    [SerializeField] private BattleParticipantManager participantManager;
    /// @brief 状態突入を行います
    public override void Enter()
    {
        isEntered = true;
    }

    /// @brief 状態処理を行います
    public override BattleStateBase Tick()
    {
        if (!isEntered)
        {
            return null;
        }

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
