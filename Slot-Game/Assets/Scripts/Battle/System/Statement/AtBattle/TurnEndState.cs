using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// ターンエンドステート
/// 
/// 敵の行動状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/TurnEndState_Create")]
public class TurnEndState : BattleStateBase
{
    #region Config
    [SerializeField] private BattleStateBase finishBattle;
    #endregion

    #region State
    private int currentTurn = 2;
    #endregion

    /// @brief 状態突入を行います
    public override void Enter()
    {
    }

    /// @brief 状態処理を行います
    public override BattleStateBase Tick()
    {

        return CheckTurn();
    }

    /// @brief 状態離脱を行います
    public override void Exit()
    {
    }

    private BattleStateBase CheckTurn()
    {
        if(currentTurn >= 0)
        {
            return nextState;
        }

        return finishBattle;
    }
}
