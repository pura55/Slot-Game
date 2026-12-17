using UnityEngine;


public class AtStartState : BattleStartState
{
    /// @brief 状態突入を行います
    public override void Enter()
    {
        startedAt = Time.time;
        participantManager.player.Ready();

        Debug.Log("バトル準備に入ります！");
        battleEvent.ShowState(BattleState.START);
    }
}
