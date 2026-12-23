using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// ルーズテート
/// 
/// 敗北状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/LoseState_Create")]
public class LoseState : BattleStateBase
{
    #region Config
    // ステージトラッカー
    [SerializeField] private StageProgressTracker stageTracker;
    #endregion

    #region State
    protected bool isFinished = true;
    #endregion

    /// @brief 状態突入を行います
    public override void Enter()
    {
        isFinished = false;

        battleEvent.OnLost += OnFinishedLose;

        battleEvent.PlayerLose();
    }

    /// @brief 状態処理を行います
    public override BattleStateBase Tick()
    {
        if (isFinished)
        {
            return ResetObjects();
        }

        return null;
    }

    /// @brief 状態離脱を行います
    public override void Exit()
    {
        Debug.Log("バトルを終了します");

        battleEvent.OnLost -= OnFinishedLose;
    }

    /// @brief キャラクターやステージをリセットします
    private BattleStateBase ResetObjects()
    {
        int currentEnemyCount = participantManager.enemies.Count;

        for (int i = currentEnemyCount; 0 < i; i--)
        {
            participantManager.enemies[i - 1].Battleable.ObjectReset();
        }

        // プレイヤーのスポーンエフェクトの関係上、
        // 先にステージのリセットを行います
        battleEvent.StageReset();

        participantManager.player.Battleable.ObjectReset();

        stageTracker.ResetWaveNumber();

        return nextState;
    }

    /// @brief 勝利状態の終了フラグを設定します
    public void OnFinishedLose() => isFinished = true;
}
