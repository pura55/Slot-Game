using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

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

    [Header("ParticipantManager")]
    [SerializeField] private BattleParticipantManager participantManager; // 参加者管理マネジャー

    [Header("Characters")]
    [SerializeField] private EnemyPrefabData enemyPrefabData; // 敵プレハブのデータ
    [SerializeField] private GameObject player; // プレイヤー
    [SerializeField] private Transform playerGeneratePosition; // プレイヤーの生成座標
    [SerializeField] private Transform enemyGeneratePosition; // 敵の生成座標
    #endregion

    // member values
    #region State
    #endregion

    // (ex) get,set
    #region Properties
    #endregion

    // default method
    #region Unity Lifecycle
    private void OnEnable()
    {
        battleEvent.OnLose += BattleLose;
    }

    private void OnDisable()
    {
        battleEvent.OnLose -= BattleLose;
    }
    private void Awake()
    {
        
    }

    private void Start()
    {
        GeneratePlayer();
        GenerateEnemy(13);
    }


    private void Update()
    {
        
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
    #endregion
}
