using UnityEngine;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// ATバトルマネージャー
/// 
/// ATバトルを管理します
/// </summary>
public class AtBattleManager : MonoBehaviour
{
    // setting values: (ex)[SerializeField]
    #region Config
    [Header("Event")]
    [SerializeField] private BattleEvent battleEvent; // バトルイベント
    [SerializeField] private LoadEvent loadEvent; // ロードイベント

    [Header("ParticipantManager")]
    [SerializeField] private BattleParticipantManager participantManager; // 参加者管理マネジャー

    [Header("Characters")]
    [SerializeField] private EnemyPrefabData enemyPrefabData; // 敵プレハブのデータ
    [SerializeField] private GameObject player; // プレイヤー
    [SerializeField] private Transform playerGeneratePosition; // プレイヤーの生成座標
    [SerializeField] private Transform enemyGeneratePosition; // 敵の生成座標

    [Header("UI")]
    [SerializeField] private BattleFader fader; // フェーダー

    [SerializeField] private float waitStart = 3f;
    [SerializeField] private float waitGenerateEnemy = 2f; 
    #endregion

    // member values
    #region State
    private bool isReady = false; // 準備フラグ
    #endregion

    // (ex) get,set
    #region Properties
    #endregion

    // default method
    #region Unity Lifecycle
    private void OnEnable()
    {
        battleEvent.OnSelected += OnFinishedSlelection;
        battleEvent.OnLose += BattleLose;
        loadEvent.OnLoadBattleScene += LoadBattleScene;
    }

    private void OnDisable()
    {
        battleEvent.OnLose -= BattleLose;
        loadEvent.OnLoadBattleScene -= LoadBattleScene;
    }

    private void Start()
    {
        fader?.OrderFadeOut();
        StartCoroutine(WaitBattleStart());
    }
    #endregion

    #region Public Methods
    #endregion

    #region Private Methods
    private void BattleWon()
    {

    }

    private void BattleLose()
    {

    }

    private void GeneratePlayer()
    {
        SceneSpawn.Spawn(player, playerGeneratePosition.position, Quaternion.identity, this);
    }

    private void GenerateEnemy(int id)
    {
        SceneSpawn.Spawn(enemyPrefabData.GetEnemyPrefab(id), enemyGeneratePosition.position, Quaternion.identity, this);
    }

    /// @brief バトルシーンを読み込みます
    private void LoadBattleScene()
    {
        SceneLoader.Instance.Switch("BattleScene", "AtScene");
    }

    IEnumerator WaitBattleStart()
    {
        isReady = false;
        yield return new WaitUntil(()=>isReady);
        GeneratePlayer();

        yield return new WaitForSeconds(waitGenerateEnemy);

        GenerateEnemy(13);

        yield return new WaitForSeconds(waitStart);

        battleEvent.EventStartBattle();
    }

    /// @brief 選択終了時にTrueフラグを設定します
    private void OnFinishedSlelection()=>isReady = true;
    #endregion
}
