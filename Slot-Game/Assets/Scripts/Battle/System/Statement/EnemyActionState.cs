using UnityEngine;

/// <summary>
/// エネミーアクションステート
/// 
/// 敵の行動状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/EnemyActionState_Create")]
public class EnemyActionState : BattleStateBase
{
    #region Config
    [SerializeField] private BattleParticipantManager participantManager; // 参加者マネージャー
    [SerializeField] private BattleEvent battleEvent; // バトルイベント
    #endregion

    #region State
    private IBattleParticipant actor; // 行動する敵
    private bool isFinished; // ターン終了フラグ
    #endregion

    /// @brief 状態突入を行います
    public override void Enter()
    {
        isFinished = false;
        battleEvent.ShowState(BattleState.ENEMY_ACTION);
        actor = PickEnemy();

        // 敵を取得できない場合はターン終了
        if(actor == null)
        {
            isFinished = true;
            return;
        }

        // 行動を開始
        actor.OnActionFinished += OnActed;
        SimpleEnemyAI enemyAI;

        // 行動者が見つからない場合はターン終了
        if (!actor.TryGet<SimpleEnemyAI>(out enemyAI))
        {
            isFinished = true;
            return;
        }

        enemyAI.ExecuteAction();
    }

    /// @brief 状態処理を行います
    public override BattleStateBase Tick()
    {
        if (isFinished)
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
        actor.OnActionFinished -= OnActed;
        actor = null;
        isEntered = false;
    }

    /// @brief 行動する敵を選びます
    private IBattleParticipant PickEnemy()
    {
        SimpleEnemyAI enemyAI;
        foreach (IBattleParticipant participant in participantManager.enemies)
        {
            if (!participant.TryGet<SimpleEnemyAI>(out enemyAI))
            {
                continue;
            }

            if (enemyAI.CanAction)
            {
                return participant;
            }
        }

        return null;
    }

    /// @brief フラグを行動済みにします
    private void OnActed() => isFinished = true;
}
