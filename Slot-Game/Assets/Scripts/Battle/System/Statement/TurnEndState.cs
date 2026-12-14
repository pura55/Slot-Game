using UnityEngine;

/// <summary>
/// ターンエンドステート
/// 
/// 敵の行動状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/TurnEndState_Create")]
public class TurnEndState : BattleStateBase
{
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

        return null;
    }

    /// @brief 状態離脱を行います
    public override void Exit()
    {
        isEntered = false;
    }
}
