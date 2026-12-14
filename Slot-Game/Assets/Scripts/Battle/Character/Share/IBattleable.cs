using System;
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// バトルに参加できるキャラに搭載する機能を記載します
/// </summary>
public interface IBattleable
{
    GameObject GameObject { get; } // ゲームオブジェクトを返す

    List<IBattleable> EffectTargets { get; set; }

    event Action<IBattleable> OnDead; // 死亡時のイベント処理

    /// @brief 状態を設定します
    void SetState(CharacterStateInput state);

    /// @brief オブジェクトをリセットする処理を行います
    void ObjectReset();
}