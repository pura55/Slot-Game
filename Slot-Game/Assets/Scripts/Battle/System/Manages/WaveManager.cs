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
    [SerializeField] private EnemyPrefabData enemyPrefabData; // 敵プレハブのデータ
    [SerializeField] private Vector3 enemyGeneratePosition = new Vector3(2f, 0f, 0f); // 生成座標

    [Header("Event")]
    [SerializeField] private BattleEvent battleEvent; // バトルイベント
    #endregion

    #region State
    private List<GameObject> waveEnemies = new List<GameObject>(); // ウェーブの敵
    public static event Action<List<GameObject>, GameObject, Vector3> OnStart; // ウェーブバトルを始めるイベント 
    #endregion

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.gameObject.CompareTag("Player"))
        {
            Debug.Log("プレイヤーが入りました。");
            Vector3 position = transform.position + enemyGeneratePosition;

            //OnStart?.Invoke(waveEnemies, collider.gameObject, position);

            GenerateEnemy(position);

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

    /// @brief 敵を生成します
    private void GenerateEnemy(Vector3 position)
    {
        foreach (GameObject enemy in waveEnemies)
        {
            GameObject enemyObj = Instantiate(enemy, position, Quaternion.identity);
        }
    }
}
