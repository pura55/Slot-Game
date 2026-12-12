using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// バトルスタートステート
/// 
/// バトル開始状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/IdleState_Create")]
public class IdleState : BattleStateBase
{
    #region State
    public event Action OnRegister; // バトル登録を行います
    #endregion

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
        OnRegister?.Invoke();
    }
}