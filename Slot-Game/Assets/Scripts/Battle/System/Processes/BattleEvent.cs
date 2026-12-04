using UnityEngine;
using System;

/// <summary>
/// バトルイベント
/// 
/// バトル用のイベントクラス
/// </summary>
public class BattleEvent : MonoBehaviour
{
    #region State
    public event Action OnBattleStart; // バトル開始イベント
    public event Action OnBattleEnd; // バトル終了イベント
    #endregion
}
