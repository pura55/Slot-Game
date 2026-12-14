using UnityEngine;

/// <summary>
/// プレイヤーアクションステート
/// 
/// プレイヤーの行動状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/PlayerActionState_Create")]
public class PlayerActionState : BattleStateBase
{
    #region Config
    [SerializeField] private BattleParticipantManager participantManager; // 参加者マネージャー
    [SerializeField] private BattleEvent battleEvent; // バトルイベント
    #endregion

    #region State
    private bool isFinished; // 終了フラグ
    #endregion

    /// @brief 状態突入を行います
    public override void Enter()
    {
        CheckTarget();
        isEntered = true;

        isFinished = false;

        BattleStateObserver.PlayerBattleState = CharacterBattleState.TURN;

        participantManager.player.OnActionFinished += OnActed;
    }

    /// @brief 状態処理を行います
    public override BattleStateBase Tick()
    {
        if (!isEntered)
        {
            return null;
        }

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
        CheckTarget();

        participantManager.player.OnActionFinished -= OnActed;
    }

    /// @brief 攻撃する場合のターゲット確認を行います
    private void CheckTarget()
    {
        if (participantManager.enemies.Count == 0)
        {
            Debug.Log("勝ちました!");
            battleEvent.EventBattleEnd();
            //if (isBoss)
            //{
            //    stageManager.ChangeNextStage();
            //    isBoss = false;
            //}
            return;
        }

        if (participantManager.player.Battleable.EffectTargets.Count == 
            participantManager.enemies.Count)
        {
            return;
        }
        participantManager.player.Battleable.EffectTargets.Clear();
        //participantManager.player.Battleable.EffectTargets = new List<IBattleable>();

        foreach (IBattleParticipant participant in participantManager.enemies)
        {
            participantManager.player.Battleable.EffectTargets.Add(participant.Battleable);
        }
    }

    /// @brief フラグを行動済みにします
    private void OnActed() => isFinished = true;
}
