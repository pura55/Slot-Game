using UnityEngine;

/// <summary>
/// プレイヤーアクションステート
/// 
/// プレイヤーの行動状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/PlayerActionState_Create")]
public class PlayerActionState : BattleStateBase
{
    #region Config
    [SerializeField] private BattleParticipantManager participantManager; // 参加者マネージャー
    [SerializeField] private BattleEvent battleEvent; // バトルイベント
    #endregion

    #region State
    private bool isFinished; // 終了フラグ
    #endregion

    /// @brief 状態突入を行います
    public override void Enter()
    {
        isEntered = true;

        isFinished = false;

        BattleStateObserver.PlayerBattleState = CharacterBattleState.TURN;

        participantManager.player.OnActionFinished += OnActed;

        Debug.Log("プレイヤーのターンを開始します。");
    }

    /// @brief 状態処理を行います
    public override BattleStateBase Tick()
    {
        if (!isEntered)
        {
            return null;
        }

        if (isFinished)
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
        Debug.Log("プレイヤーのターンを終了します。");
        BattleStateObserver.PlayerBattleState = CharacterBattleState.IDLE;

        participantManager.player.OnActionFinished -= OnActed;
    }

    /// @brief フラグを行動済みにします
    private void OnActed() => isFinished = true;
}
