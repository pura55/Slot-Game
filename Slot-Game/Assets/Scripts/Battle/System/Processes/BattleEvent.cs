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
    public event Action OnPrepareBattle; // バトル準備イベント
    public event Action OnStartBattle; // バトル開始イベント
    public event Action OnLose; // 敗北イベント
    public event Action OnLost;
    public event Action OnBossBattle; // ボスバトルのイベント
    public event Action OnWinBoss; // ボス勝利イベント
    public event Action OnWonBoss; // ボス勝利終了イベント

    public event Action<Vector3, int, DamagedTarget> OnShowDamage; // ダメージイベント
    public event Action<Vector3, int> OnShowHeal; // 回復イベント

    public event Action<BattleState> OnShowState; // ステートUIを表示します

    public event Action OnStageReset; // 敗北時のオブジェクトのリセットイベント
    public event Action OnRecordPosition; //　座標の記録イベントを行います

    public event Action OnSelected; // 敵キャラクター選択終了イベント
    #endregion

    #region PublicMethod
    /// @brief バトル準備イベントを発動します
    public void EventPrepareBattle() => OnPrepareBattle?.Invoke();

    /// @brief バトル開始イベントを発動します
    public void EventStartBattle() => OnStartBattle?.Invoke();

    /// @brief ダメージイベントを開始します
    public void EventShowDamage(Vector3 position, int damageAmount, DamagedTarget target) => 
                                     OnShowDamage?.Invoke(position, damageAmount, target);

    /// @brief 回復イベントを開始します
    public void EventShowHeal(Vector3 position, int healAmount) => OnShowHeal?.Invoke(position, healAmount);

    /// @brief ステートを表示します
    public void ShowState(BattleState state) => OnShowState?.Invoke(state);

    /// @brief ボスバトルを開始します
    public void StartBossBattle() => OnBossBattle?.Invoke();

    /// @brief ボス勝利イベントを開始します
    public void WinBoss() => OnWinBoss?.Invoke();

    /// @brief ボス勝利イベントを終了します
    public void WonBoss() => OnWonBoss?.Invoke();

    /// @brief プレイヤー敗北イベントを開始します
    public void PlayerLose() => OnLose?.Invoke();

    /// @brief プレイヤー敗北イベントを終了します
    public void PlayerLost() => OnLost?.Invoke();

    /// @brief 選択終了イベントを開始します
    public void FinishedSelection() => OnSelected?.Invoke();

    /// @brief 座標記録イベントを開始します
    public void RecordPosition() => OnRecordPosition?.Invoke();

    /// @brief ステージリセットイベント
    public void StageReset() => OnStageReset?.Invoke();
    #endregion
}