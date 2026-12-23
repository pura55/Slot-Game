using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;

/// <summary>
/// ステージマネージャー
/// 
/// ステージの管理を行います
/// </summary>
public class StageManager : MonoBehaviour
{
    #region Config
    [Header("StagePrefabs")]
    [SerializeField] private List<GameObject> stages; // Stage
    [SerializeField] private List<GameObject> stageBackGrounds; // 背景

    [Header("Components")]
    [SerializeField] private BattleFader battleFader; // バトルフェーダー

    [Header("Event")]
    [SerializeField] private BattleEvent battleEvent; // イベント

    [Header("Settings")]
    [SerializeField] private GameObject player; // プレイヤー 
    [SerializeField] private Vector3 floorGeneratePosition = new Vector3(0, 0, 0f);
    [SerializeField] private Vector3 playerGeneratePosition = new Vector3(-7, 0f, 0f);
    [SerializeField] private float nextStageInterval = 1f; // 次のステージまでの間隔

    [SerializeField] private StageProgressTracker stageTracker; // ステージトラッカー
    #endregion

    #region State
    private List<GameObject> gameObjects = new(); // 生成したステージや背景、プレイヤーの参照
    private Transform stageTransform;
    #endregion

    private void OnEnable()
    {
        battleEvent.OnRecordPosition += RecordStagePosition;
    }

    private void OnDisable()
    {
        battleEvent.OnRecordPosition -= RecordStagePosition;
    }

    void Start()
    {
        if (stageTracker.CurrentWaveNumber == 0)
        {
            stageTracker.RecordPosition(floorGeneratePosition);
        }

        GenerateStage();
        battleFader.OrderFadeOut();
    }

    /// @brief 次のステージへ遷移する処理を行います
    public void ChangeNextStage()
    {
        battleFader.OrderFadeIn();

        stageTracker.RecordPosition(floorGeneratePosition);

        StartCoroutine(WaitNextStage());
    }

    /// @brief ステージ遷移の待機をします
    IEnumerator WaitNextStage()
   {
        yield return new WaitForSeconds(nextStageInterval);

        battleEvent.WonBoss();

        int stageCountUp = stageTracker.CurrentStage + 1;

        stageTracker.RecordStage(stageCountUp);

        // 次のステージが存在しない場合最初のステージに遷移します
        if (stages.Count <= stageTracker.CurrentStage)
        {
            stageTracker.ResetStage();
        }

        // 逆順で安全にオブジェクトのリストを削除します
        // @brief リストの中身が空になるまで処理を実行
        // @param i カウントから1を減算して指数を求めます
        for (int i = gameObjects.Count - 1; i >= 0; i--)
        {
            GameObject destroyObject = gameObjects[i];
            gameObjects.Remove(destroyObject);
            Destroy(destroyObject);
        }

        stageTracker.RecordPosition(floorGeneratePosition);
        GenerateStage();

        battleFader.OrderFadeOut();
   }

    /// @brief ステージを生成します
    /// @param stageNum ステージ番号
    /// @param isComeBack 特殊ステージから帰還した場合のフラグ
    private void GenerateStage()
    {

        GameObject backGround = SceneSpawn.Spawn(stageBackGrounds[stageTracker.CurrentStage], 
                                            stageBackGrounds[stageTracker.CurrentStage].transform.position, 
                                            stageBackGrounds[stageTracker.CurrentStage].transform.rotation,
                                            this);
        GameObject stage = SceneSpawn.Spawn(stages[stageTracker.CurrentStage], stageTracker.CurrentPosition, Quaternion.identity, this);
        WaveGenerator generator = stage.GetComponent<WaveGenerator>();
        StageMovement stageMovement = stage.GetComponent<StageMovement>();

        gameObjects.Add(backGround);
        gameObjects.Add(stage);

        stageTransform = stage.transform;

        GeneratePlayer(stageMovement);
    }

    /// @brief プレイヤーを生成します
    private void GeneratePlayer(StageMovement stageMovement)
    {
        GameObject generatePlayer = SceneSpawn.Spawn(player, playerGeneratePosition, Quaternion.identity, this);
        PlayerManager playerManager = generatePlayer.GetComponent<PlayerManager>();
        playerManager.Movement = stageMovement;
        gameObjects.Add(generatePlayer);
    }

    private void  RecordStagePosition()
    {
        stageTracker?.RecordPosition(stageTransform.position);
    }
}