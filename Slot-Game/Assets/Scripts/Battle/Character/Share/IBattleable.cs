using System;
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// バトルに参加できるキャラに搭載する機能を記載します
/// </summary>
public interface IBattleable
{
    List<IBattleable> EffectTargets { get; set; }

    bool IsDead { get;} // 死亡フラグ

    event Action<IBattleable> OnDead; // 死亡時のイベント処理

    /// @brief 状態を設定します
    void SetState(CharacterStateInput state);

    /// @brief オブジェクトをリセットする処理を行います
    void ObjectReset();
}

/// <summary>
/// キャラクターが戦うバトルモード
/// </summary>
public enum BattleMode
{
    NORMAL,
    AT
}