using UnityEngine;
using System;
using System.Collections.Generic;



/// <summary>
/// エネミーズプレハブデータ
/// 
/// 敵のプレハブデータをまとめるクラス
/// </summary>
[CreateAssetMenu(menuName = "Battle/EnemyPrefabData_Create")]
public class EnemyPrefabData : ScriptableObject
{
    // setting values: (ex)[SerializeField]
    #region Config
    [SerializeField] private List<EnemyPrefabDatum> enemyPrefabData; // 敵のプレハブデータ
    #endregion

    // member values
    #region State
    /// <summary>
    /// 敵単体のプレハブデータ
    /// </summary>
    [Serializable]
    public class EnemyPrefabDatum
    {
        public int id; // 敵のID
        public GameObject enemyPrefab; // 敵のプレハブ
    }
    #endregion

    #region Public Methods
    /// @brief 敵のプレハブを返します
    /// @param id 敵のID
    public GameObject GetEnemyPrefab(int id)
    {
        foreach(EnemyPrefabDatum datum in enemyPrefabData)
        {
            if(datum.id != id)
            {
                continue;
            }

            return datum.enemyPrefab;
        }

        return null;
    }
    #endregion

    #region Private Methods
    #endregion
}
