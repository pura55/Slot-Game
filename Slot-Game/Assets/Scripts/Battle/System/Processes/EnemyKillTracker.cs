using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// エネミーキルトラッカー
/// 
/// 敵の討伐の処理を追跡します
/// </summary>
[CreateAssetMenu (menuName = "Battle/EnemyKillTracker")]
public class EnemyKillTracker : ScriptableObject
{
    #region State
    public int KillCount { get; private set; } // 討伐数
    #endregion

    /// @brief 討伐数を加算します
    public void AddKill()
    {
        KillCount++;
    }

    /// @brief 討伐数をリセットします
    public void ResetCount()
    {
        KillCount = 0;
    }
}
