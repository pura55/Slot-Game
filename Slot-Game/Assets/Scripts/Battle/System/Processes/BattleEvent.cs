using UnityEngine;
using System;

/// <summary>
/// バトルイベント
/// 
/// バトル用のイベントクラス
/// </summary>
[CreateAssetMenu(menuName = "Event/BattleEvent")]
public class BattleEvent : ScriptableObject
{
    #region State
    public event Action OnBattleStart; // バトル開始イベント
    public event Action OnBattleEnd; // バトル終了イベント
    public event Action OnRegisterEnemies; // 敵登録絵イベント
    public event Action<GameObject> OnUnregisterEnemy; // 敵登録解除イベント
    #endregion

    /// @brief バトル開始イベントを発動します
    public void EventStartBattle()
    {
        OnBattleStart?.Invoke();
    }

    /// @brief バトル終了イベントを発動します
    public void EventBattleEnd()
    {
        OnBattleEnd?.Invoke();
    }

    /// @brief 敵の登録イベントを発動します
    public void EventRegisterEnemies()
    {
        OnRegisterEnemies?.Invoke();
    }

    /// @brief 敵の登録解除イベントを発動します
    public void EventUnregisterEnemy(GameObject enemy)
    {
        OnUnregisterEnemy.Invoke(enemy);
    }
}
