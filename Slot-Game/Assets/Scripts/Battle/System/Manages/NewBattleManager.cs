using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 新バトルマネージャー
/// </summary>
public class NewBattleManager : MonoBehaviour
{
    #region Config
    [Header("State")]
    [SerializeField] private BattleStateMachine battleStateMachine; // ステートマシーン
    [SerializeField] private List<BattleStateBase> battleStates; // 各ステート

    [Header("Event")]
    [SerializeField] private BattleEvent battleEvent; // バトルイベント

    [Header("ParticipantManager")]
    [SerializeField] private BattleParticipantManager participantManager; // 参加者管理マネジャー

    [Header("UI")]
    [SerializeField] private BattleFader battleFader; // バトルフェーダー
    [SerializeField] private GameObject DeadText; // 死亡時のテキスト
    [SerializeField] private float reloadTime = 1f; // リロードまでの時間
    [SerializeField] private float fadeInTime = 1f; // フェードインの時間
    #endregion

    #region State
    private bool isBoss = false;
    #endregion

    private void Start()
    {
    }

    private void BattleReset()
    {
        StartCoroutine(WaitRestartStage());
    }

    /// @brief ステージの再スタート待機
    IEnumerator WaitRestartStage()
    {
        battleFader.OrderFadeIn();

        yield return new WaitForSeconds(fadeInTime);

        //foreach (IBattleable enemy in JoinEnemies)
        //{
        //    enemy.ObjectReset();
        //}

        isBoss = false;

        //joinPlayer.ObjectReset();
        //PlayerLeaveBattle();

        battleStateMachine.ResetState();

        yield return new WaitForSeconds(reloadTime);

        DeadText.SetActive(false);

        battleFader.OrderFadeOut();

        Debug.Log("ステージを再スタートします");
    }
}