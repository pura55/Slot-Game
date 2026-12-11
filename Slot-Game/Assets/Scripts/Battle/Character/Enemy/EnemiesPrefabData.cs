using UnityEngine;
using System;
using System.Collections.Generic;



/// <summary>
/// エネミーズプレハブデータ
/// 
/// 敵のプレハブデータをまとめるクラス
/// </summary>
[CreateAssetMenu(menuName = "Battle/EnemyPrefabDatas_Create")]
public class EnemyPrefabDatas : ScriptableObject
{
    // setting values: (ex)[SerializeField]
    #region Config
    [SerializeField] private List<EnemyPrefabData> enemyPrefabData; // 敵のプレハブデータ
    #endregion

    // member values
    #region State
    /// <summary>
    /// エネミープレハブデータ
    /// </summary>
    [Serializable]
    public class EnemyPrefabData
    {
        public int id; // 敵のID
        public GameObject enemyPrefab; // 敵のプレハブ
    }
    #endregion

    // (ex) get,set
    #region Properties
    #endregion

    #region Public Methods
    #endregion

    #region Private Methods
    #endregion
}
