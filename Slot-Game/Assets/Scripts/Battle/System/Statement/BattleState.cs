using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// バトル状態
/// </summary>
public enum BattleState
{ 
    IDLE,      // 待機
    RUNNING,   // 実行
    FINISHING        // 終了
}

/// <summary>
/// 状態の入力
/// </summary>
public enum BattleStateInput

{ 
    START,     // 開始
    END
}

public abstract class BattleStateBase : ScriptableObject , IBattleState
{
    public abstract void Enter();

    public abstract void Tick();

    public abstract void Exit();
}

