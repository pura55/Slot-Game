using UnityEngine;
using System.Collections.Generic;
using System;

/// <summary>
/// ウェーブマネージャー
/// 
/// ウェーブ管理を行います
/// </summary>
public class WaveManager : MonoBehaviour
{
    #region Config
    [Header("ENEMY")]
    [SerializeField] private List<GameObject> waveEnemies; // ウェーブの敵
    [SerializeField] private EnemyPrefabData enemyPrefabData; // 敵プレハブのデータ
    [SerializeField] private Vector3 enemyGeneratePosition = new Vector3(2f, 0f, 0f); // 生成座標

    [Header("Event")]
    [SerializeField] private BattleEvent battleEvent; // バトルイベント
    #endregion

    #region State
    public static event Action<List<GameObject>, GameObject, Vector3> OnStart; // ウェーブバトルを始めるイベント 
    #endregion

    void Start()
    {

    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.gameObject.CompareTag("Player"))
        {
            Debug.Log("プレイヤーが入りました。");
            Vector3 position = transform.position + enemyGeneratePosition;

            // バトルのスタートをイベント処理に変更
            // 不具合が起きた場合は参照取得型に戻します
            //battleManager.StartWaveBattle(waveEnemies, collider.gameObject, position);

            OnStart?.Invoke(waveEnemies, collider.gameObject, position);

            battleEvent?.EventStartBattle();
        }
    }

    /// @brief ウェーブで生成する敵を設定します
    public void SetWaveEnemy(int firstEnemy, int secondEnemy)
    {
        // 敵のIDが0の時は生成させないため安全弁で判定します
        if(firstEnemy != 0)
        {
            waveEnemies.Add(enemyPrefabData.GetEnemyPrefab(firstEnemy));
        }

        if(secondEnemy != 0)
        {
            waveEnemies.Add(enemyPrefabData.GetEnemyPrefab(secondEnemy));
        }
    }
}
