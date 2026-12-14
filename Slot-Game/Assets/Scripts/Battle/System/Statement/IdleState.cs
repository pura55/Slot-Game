using UnityEngine;

/// <summary>
/// バトルスタートステート
/// 
/// バトル開始状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/IdleState_Create")]
public class IdleState : BattleStateBase
{
    #region Config
    [SerializeField] private BattleEvent battleEvent; // イベント
    [SerializeField] private BattleParticipantManager battleParticipantManager; // 参加者管理
    #endregion 

    #region State
    private bool isStartRequested; // 開始リクエストが来たかどうか
    #endregion

    /// @brief 状態突入を行います
    public override void Enter()
    {
        isEntered = true;
        isStartRequested = false;

        battleParticipantManager.ClearEnemies();

        battleEvent.OnBattleStart += OnStartRequested;
    }

    /// @brief 状態処理を行います
    public override BattleStateBase Tick()
    {
        if (!isEntered)
        {
            return null;
        }

        if(isStartRequested)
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
        battleEvent.OnBattleStart -= OnStartRequested;
    }

    /// @brief スターとのリクエストを行います
    private void OnStartRequested() => isStartRequested = true;
}