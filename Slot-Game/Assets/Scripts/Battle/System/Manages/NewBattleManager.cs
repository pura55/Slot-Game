using System.Collections;
using UnityEngine;

/// <summary>
/// 新バトルマネージャー
/// </summary>
public class NewBattleManager : MonoBehaviour
{
    #region Config
    [Header("State")]
    [SerializeField] private BattleStateMachine battleStateMachine; // ステートマシーン
    [SerializeField] private StageManager stageManager; // ステージマネージャー

    [Header("Event")]
    [SerializeField] private BattleEvent battleEvent; // バトルイベント
    [SerializeField] private LoadEvent loadEvent; // ロードイベント

    [Header("ParticipantManager")]
    [SerializeField] private BattleParticipantManager participantManager; // 参加者管理マネジャー

    [Header("UI")]
    [SerializeField] private BattleFader battleFader; // バトルフェーダー
    [SerializeField] private GameObject DeadText; // 死亡時のテキスト
    [SerializeField] private float reloadTime = 1f; // リロードまでの時間
    [SerializeField] private float fadeInTime = 1f; // フェードインの時間
    #endregion

    private void OnEnable()
    {
        battleEvent.OnLose += BattleReset;
        battleEvent.OnWinBoss += NextStage;
        loadEvent.OnLoadAtScene += LoadAtScene;
    }

    private void OnDisable()
    {
        battleEvent.OnLose -= BattleReset;
        battleEvent.OnWinBoss -= NextStage;
        loadEvent.OnLoadAtScene -= LoadAtScene;
    }

    /// @brief Atシーンを読み込みます
    private void LoadAtScene()
    {
        SceneLoader.Instance.Switch("AtScene", "BattleScene");
    }

    /// @brief 次のステージへ遷移します
    private void NextStage()
    {
        stageManager.ChangeNextStage();
    }

    /// @brief バトルをリセットします
    private void BattleReset()
    {
        StartCoroutine(WaitRestartStage());
    }

    /// @brief ステージの再スタート待機
    IEnumerator WaitRestartStage()
    {
        battleFader.OrderFadeIn();

        yield return new WaitForSeconds(fadeInTime);

        battleEvent.PlayerLost();

        foreach (IBattleParticipant enemy in participantManager.enemies)
        {
            enemy.Battleable.ObjectReset();
        }

        participantManager.player.Battleable.ObjectReset();
        participantManager.player.LeaveBattle();

        battleStateMachine.ResetState();

        yield return new WaitForSeconds(reloadTime);

        DeadText.SetActive(false);

        battleFader.OrderFadeOut();

        Debug.Log("ステージを再スタートします");
    }
}