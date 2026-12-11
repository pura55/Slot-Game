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
    /// エネミープレハブデータ
    /// </summary>
    [Serializable]
    public class EnemyPrefabDatum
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
