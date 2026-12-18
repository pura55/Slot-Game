using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// ターンエンドステート
/// 
/// 敵の行動状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/AtResultState_Create")]
public class AtResultState : CheckResultState
{
    #region State
    private int currentTurn = 2;
    private bool isFinished = false;
    #endregion



    public override void Enter()
    {
        
    }

    /// @brief 状態処理を行います
    public override BattleStateBase Tick()
    {
        return CheckResult();
    }

    public override void Exit()
    {
    }

    /// @brief 結果の確認を行います
    protected override BattleStateBase CheckResult()
    {
        if (participantManager == null)
        {
            Debug.LogError("参加者マネージャーがありません");
            return null;
        }

        if (CheckEnemiesDead())
        {
            return winBattle;
        }

        if (isFinished)
        {
            return enemyAction;
        }

        return playerAction;
    }
}
