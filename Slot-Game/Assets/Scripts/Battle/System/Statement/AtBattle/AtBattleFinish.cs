using UnityEngine;

/// <summary>
/// class explanation
/// </summary>
[CreateAssetMenu (menuName = "BattleState/At_BattleFinish")]
public class AtBattleFinish : BattleFinishState
{
    // setting values: (ex)[SerializeField]
    #region Config
    [SerializeField] private LoadEvent loadEvent; // ロードイベント
    #endregion

    // member values
    #region State
    #endregion

    #region Public Methods
    /// @brief 状態突入を行います
    public override void Enter()
    {
        
    }

    /// @brief 状態処理を行います
    public override BattleStateBase Tick()
    {
        return nextState;
    }

    /// @brief 状態離脱を行います
    public override void Exit()
    {
        Debug.Log("バトルを終了します");
        participantManager.player.LeaveBattle();
        loadEvent.StartLoadBattleScene();
    }
    #endregion

    #region Private Methods
    #endregion
}
