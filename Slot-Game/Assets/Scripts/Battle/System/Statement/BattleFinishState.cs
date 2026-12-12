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

    }

    /// @brief 状態処理を行います
    public override void Tick()
    {

    }

    /// @brief 状態離脱を行います
    public override void Exit()
    {
        participantManager.player.LeaveBattle();
    }
}
