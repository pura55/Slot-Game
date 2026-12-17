using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ルートテーブル
/// 
/// データの抽出を行います
/// </summary>
 [CreateAssetMenu(menuName = "Battle/LootTable")]
public class LootTable : ScriptableObject
{
    // setting values: (ex)[SerializeField]
    #region Config

    #endregion

    // member values
    #region State

    /// <summary>
    /// ルートに入れる実体
    /// </summary>
    [System.Serializable]
    public class Entry
    {
        public CharacterData character; // キャラクター
        public int weight; // キャラの重み（重み＝＝確率）
    }

    public List<Entry> entries;
    #endregion

    #region Public Methods
    /// @brief キャラクターのデータを抽出します
    public CharacterData Draw()
    {
        // 重みの合計を出します
        int total = 0;
        foreach(Entry entry in entries)
        {
            total += entry.weight;
        }

        // トータルから抽選を行います
        int drawWeight = Random.Range(0, total);

        // 先頭から重みの判定を行います
        foreach(Entry entry in entries)
        { 
            if(drawWeight < entry.weight)
            {
                return entry.character;
            }

            drawWeight -= entry.weight;
        }

        return null;
    }
    #endregion
}
