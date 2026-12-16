using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// バトル参加者を管理します
/// </summary>
[CreateAssetMenu(menuName = "Battle/ParticipantManager_Create")]
public class BattleParticipantManager : ScriptableObject
{
    public IBattleParticipant player; // 参加するプレイヤー

    public List<IBattleParticipant> enemies = new List<IBattleParticipant>(); // 参加する敵

    public bool WasBossBattle {  get; private set; } // ボス戦のフラグ

    /// @brief プレイヤーを登録します
    public void RegisterPlayer(IBattleParticipant participant)
    {
        player = participant;
    }

    /// @brief 敵を登録します
    public void RegisterEnemy(IBattleParticipant participant)
    {
        enemies.Add(participant);

        IAmEnemy enemy;

        if(participant.TryGet<IAmEnemy>(out enemy))
        {
            if(enemy.IsBoss)
            {
                WasBossBattle = true;
            }
        }
    }

    /// @brief プレイヤーの登録を解除します
    public void UnregisterPlayer(IBattleParticipant participant)
    {
        player = null;
    }

    /// @brief 敵の登録を解除します
    public void UnregisterEnemy(IBattleParticipant participant)
    {
        enemies.Remove(participant);
    }

    /// @brief 参加者（敵）を空にします
    public void ClearEnemies()
    {
        enemies.Clear();
    }

    /// @brief ボスフラグをリセットします
    public void ResetBossFlag() => WasBossBattle = false;
}
