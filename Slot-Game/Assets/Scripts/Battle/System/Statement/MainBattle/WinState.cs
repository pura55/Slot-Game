using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// ウィンステート
/// 
/// 勝利状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/WinState_Create")]
public class WinState : BattleStateBase
{
    #region Config
    // ステージトラッカー
    [SerializeField] private StageProgressTracker stageTracker;
    #endregion

    #region State
    protected bool isFinished;
    #endregion

    /// @brief 状態突入を行います
    public override void Enter()
    {
        isFinished = false;

        if(!participantManager.WasBossBattle)
        {
            isFinished = true;
            return;
        }

        battleEvent.OnWonBoss += OnFinishedWin;
        battleEvent.WinBoss();
        stageTracker.ResetWaveNumber();
    }

    /// @brief 状態処理を行います
    public override BattleStateBase Tick()
    {
        if(isFinished)
        {
            return nextState;
        }

        return null;
    }

    /// @brief 状態離脱を行います
    public override void Exit()
    {
        Debug.Log("バトルを終了します");
        battleEvent.OnWonBoss -= OnFinishedWin;
    }

    /// @brief 勝利状態の終了フラグを設定します
    protected void OnFinishedWin() => isFinished = true;
}
