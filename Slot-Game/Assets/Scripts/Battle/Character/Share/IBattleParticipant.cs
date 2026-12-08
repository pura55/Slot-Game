using UnityEngine;

/// <summary>
/// バトル参加者用の参照保持インターフェース
/// </summary>
public interface IBattleParticipant
{
    IBattleable Battleable { get; } // バトル

    IDamageable Damageable { get; } // ダメージ

    Vector3 Position {  get; } // 座標

    /// @brief 準備を行います
    void Ready();

    /// @brief バトルを開始します
    void StartBattle();

    /// @brief バトルから離脱します
    void LeaveBattle();
}
