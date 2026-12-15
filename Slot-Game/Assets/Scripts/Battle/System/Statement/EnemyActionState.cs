using UnityEngine;

/// <summary>
/// エネミーアクションステート
/// 
/// 敵の行動状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/EnemyActionState_Create")]
public class EnemyActionState : BattleStateBase
{
    [SerializeField] private BattleParticipantManager participantManager; // 参加者マネージャー
    [SerializeField] private BattleEvent battleEvent; // バトルイベント

    /// @brief 状態突入を行います
    public override void Enter()
    {
        isEntered = true;
    }

    /// @brief 状態処理を行います
    public override BattleStateBase Tick()
    {
        if (!isEntered)
        {
            return null;
        }

        return ActEnemy();
    }

    /// @brief 状態離脱を行います
    public override void Exit()
    {
        isEntered = false;
    }

    /// @brief 攻撃する場合のターゲット確認を行います
    private BattleStateBase ActEnemy()
    {
        SimpleEnemyAI enemyAI;
        foreach(IBattleParticipant participant in participantManager.enemies)
        {

           if(!participant.TryGet<SimpleEnemyAI>(out  enemyAI))
            {
                continue;
            }
           
           if(enemyAI.CanAction)
            {
                enemyAI.ExecuteAction();
                break;
            }
        }

        return nextState;
    }
}
