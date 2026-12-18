using UnityEngine;

/// <summary>
/// ATプレイヤースアクション
/// 
/// ATバトルのプレイヤーの行動状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/At_PlayerAction_Create")]
public class AtPlayerAction : PlayerActionState
{
    /// @brief 状態突入を行います
    public override void Enter()
    {
        isFinished = false;

        BattleStateObserver.PlayerBattleState = CharacterBattleState.TURN;

        participantManager.player.OnActionFinished += OnActed;

        Debug.Log("プレイヤーのターンを開始します。");
    }

    /// @brief 状態処理を行います
    public override BattleStateBase Tick()
    {
        return base.Tick();
    }

    /// @brief 状態離脱を行います
    public override void Exit()
    {
        Debug.Log("プレイヤーのターンを終了します。");
        BattleStateObserver.PlayerBattleState = CharacterBattleState.IDLE;

        participantManager.player.OnActionFinished -= OnActed;
    }
}
