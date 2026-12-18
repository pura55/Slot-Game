using UnityEngine;

/// <summary>
/// チェックリザルト
/// 
/// バトルの結果を確認します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/CheckResultState_Create")]
public class CheckResultState : BattleStateBase
{
    #region Config
    [Header("本ステートの遷移先は以下の項目で設定してください")]
    [SerializeField] protected BattleStateBase playerAction;
    [SerializeField] protected BattleStateBase enemyAction;
    [SerializeField] protected BattleStateBase winBattle;
    [Header("ATバトルでは敗北状態の設定はしないでください")]
    [SerializeField] private BattleStateBase loseBattle;
  
    #endregion


    public override void Enter()
    {

    }

    public override BattleStateBase Tick()
    {
        return CheckResult();
    }

    public override void Exit()
    {

    }

    /// @brief 結果の確認を行います
    protected virtual BattleStateBase CheckResult()
    {
        if(participantManager == null)
        {
            Debug.LogError("参加者マネージャーがありません");
            return null;
        }

        if(CheckEnemiesDead())
        {
            return winBattle;
        }

        if (participantManager.player.Battleable.IsDead)
        {
            return loseBattle;
        }

        if(CheckEnemiesAction())
        {
            return enemyAction;
        }

        return playerAction;
    }

    /// @brief 敵の死亡フラグを確認します
    protected bool CheckEnemiesDead()
    {
        // 敵の参加人数全員が倒れているか判定するため
        int currentEnemyCount = participantManager.enemies.Count;
        int deadCount = 0;

        for(int i = currentEnemyCount; 0 < i; i--)
        {
            if (!participantManager.enemies[i - 1].Battleable.IsDead)
            {
                continue;
            }
            participantManager.enemies[i - 1].LeaveBattle();
            deadCount++;
        }

        if(currentEnemyCount <= deadCount)
        {
            return true;
        }

        return false;
    }

    /// @brief 敵の行動フラグを確認します
    private bool CheckEnemiesAction()
    {
        bool isAct = false; // 行動フラグ
        foreach (IBattleParticipant enemy in participantManager.enemies)
        {
            SimpleEnemyAI enemyAI;
            if (!enemy.TryGet<SimpleEnemyAI>(out enemyAI))
            {
                continue;
            }

            if(!enemyAI.CanAction)
            {
                continue;
            }

            isAct = true;
        }

        return isAct;
    }
}
