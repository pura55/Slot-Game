using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// ルーズテート
/// 
/// 敗北状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/LoseState_Create")]
public class LoseState : BattleStateBase
{

    #region State
    private bool isFinished = true;
    #endregion

    /// @brief 状態突入を行います
    public override void Enter()
    {
        isFinished = false;

        battleEvent.OnLost += OnFinishedLose;

        battleEvent.PlayerLose();
    }

    /// @brief 状態処理を行います
    public override BattleStateBase Tick()
    {
        if (isFinished)
        {
            return nextState;
        }

        return null;
    }

    /// @brief 状態離脱を行います
    public override void Exit()
    {
        Debug.Log("バトルを終了します");

        battleEvent.OnLost -= OnFinishedLose;

        participantManager.player.LeaveBattle();
        isEntered = false;
    }

    /// @brief 勝利状態の終了フラグを設定します
    public void OnFinishedLose() => isFinished = true;
}
