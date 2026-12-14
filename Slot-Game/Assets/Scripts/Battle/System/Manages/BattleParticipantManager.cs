using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// ƒoƒgƒ‹Q‰ÁÒ‚ğŠÇ—‚µ‚Ü‚·
/// </summary>
[CreateAssetMenu(menuName = "Battle/ParticipantManager_Create")]
public class BattleParticipantManager : ScriptableObject
{
    public IBattleParticipant player; // Q‰Á‚·‚éƒvƒŒƒCƒ„[

    public List<IBattleParticipant> enemies = new List<IBattleParticipant>(); // Q‰Á‚·‚é“G

    /// @brief ƒvƒŒƒCƒ„[‚ğ“o˜^‚µ‚Ü‚·
    public void RegisterPlayer(IBattleParticipant participant)
    {
        player = participant;
    }

    /// @brief “G‚ğ“o˜^‚µ‚Ü‚·
    public void RegisterEnemy(IBattleParticipant participant)
    {
        enemies.Add(participant);
    }

    /// @brief ƒvƒŒƒCƒ„[‚Ì“o˜^‚ğ‰ğœ‚µ‚Ü‚·
    public void UnregisterPlayer(IBattleParticipant participant)
    {
        player = null;
    }

    /// @brief “G‚Ì“o˜^‚ğ‰ğœ‚µ‚Ü‚·
    public void UnregisterEnemy(IBattleParticipant participant)
    {
        enemies.Remove(participant);
    }

    /// @brief Q‰ÁÒi“Gj‚ğ‹ó‚É‚µ‚Ü‚·
    public void ClearEnemies()
    {
        enemies.Clear();
    }
}
