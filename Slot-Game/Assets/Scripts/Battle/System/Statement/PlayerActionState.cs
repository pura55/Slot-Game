using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// プレイヤーアクションステート
/// 
/// プレイヤーの行動状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "PlayerActionState_Create")]
public class PlayerActionState : ScriptableObject, IBattleState
{
    /// @brief 状態突入を行います
    public void Enter()
    {

    }

    /// @brief 状態処理を行います
    public void Tick()
    {
    }

    /// @brief 状態離脱を行います
    public void Exit()
    {

    }
}
