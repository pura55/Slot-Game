using UnityEngine;

/// <summary>
/// バトル状態
/// </summary>
public enum BattleState
{ 
    IDLE,      // 待機
    FINISHING,        // 終了
    START,
    PLAYER_ACTION,
    ENEMY_ACTION,
    TURN_END
}

/// <summary>
/// バトルステートの基底クラス
/// </summary>
public abstract class BattleStateBase : ScriptableObject, IBattleState
{
    public abstract void Enter();

    public abstract BattleStateBase Tick();

    public abstract void Exit();

    #region Config
    [SerializeField] protected BattleState stateType; // ステートの種類

    [SerializeField] protected BattleStateBase nextState; // 次のステート
    #endregion

    #region State
    protected bool isEntered = false; // 遷移完了フラグ
    #endregion

    #region Property
    public BattleState State { get { return stateType; } }
    #endregion
}

