using UnityEngine;

/// <summary>
/// バトル参加者用の参照保持インターフェース
/// </summary>
public interface IBattleParticipant
{
    IDamageable Damageable { get; } // ダメージ
    IBattleable Battleable { get; }
    Vector3 Position {  get; }
}
