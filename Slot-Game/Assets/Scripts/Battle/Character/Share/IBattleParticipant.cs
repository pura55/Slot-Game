using System;
using UnityEngine;

/// <summary>
/// バトル参加者用の参照保持インターフェース
/// </summary>
public interface IBattleParticipant
{
    IBattleable Battleable { get; } // バトル

    IDamageable Damageable { get; } // ダメージ

    Vector3 Position {  get; } // 座標

    event Action OnActionFinished; // 行動終了イベント

    /// @brief 特定の処理を実行したいときにクラスの参照を取得します
    bool TryGet<T>(out T ability) where T : class;

    /// @brief バトルへ登録します
    void RegisterForBattle();

    /// @brief バトルから登録を解除します
    void UnregisterForBattle();

    /// @brief 準備を行います
    void Ready();

    /// @brief バトルを開始します
    void StartBattle();

    /// @brief バトルから離脱します
    void LeaveBattle();

    /// @brief 行動を終了を伝えます
    void ActionFinished();
}
