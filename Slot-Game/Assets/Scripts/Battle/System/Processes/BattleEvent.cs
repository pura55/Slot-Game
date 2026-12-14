using System;
using UnityEngine;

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

    public event Action<Vector3, int, DamagedTarget> OnShowDamage; // ダメージイベント
    public event Action<Vector3, int> OnShowHeal; // 回復イベント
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

    /// @brief ダメージイベントを開始します
    public void EventShowDamage(Vector3 position, int damageAmount, DamagedTarget target)
    {
        OnShowDamage?.Invoke(position, damageAmount, target);
    }

    /// @brief 回復イベントを開始します
    public void EventShowHeal(Vector3 position, int healAmount)
    {
        OnShowHeal?.Invoke(position, healAmount);
    }
}