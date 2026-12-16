using UnityEngine;

/// <summary>
/// バトル状態
/// </summary>
public enum BattleState
{ 
    IDLE,      // 待機
    FINISHING,        // 終了
    START, // 開始
    PLAYER_ACTION, // プレイヤーの行動
    ENEMY_ACTION, // 敵の行動
    CHECK_RESULT, // 結果確認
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

    [SerializeField] protected BattleParticipantManager participantManager; // 参加者管理者
    [SerializeField] protected BattleEvent battleEvent; // バトルイベント
    #endregion

    #region State
    protected bool isEntered = false; // 遷移完了フラグ
    #endregion

    #region Property
    public BattleState State { get { return stateType; } }
    #endregion
}

