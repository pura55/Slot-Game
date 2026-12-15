using System.Collections.Generic;
using System;
using UnityEngine;

/// <summary>
/// エネミーコマンダー
/// 
/// 敵ののコマンドを指示します
/// </summary>
public class EnemyCommander : MonoBehaviour
{
    #region Config
    [Header("UsingCommand")]
    [SerializeField] private List<EnemyCommand> enemyCommands; // 敵のコマンド

    [Header("EnemyComponents")]
    [SerializeField] private SimpleEnemyAI enemyAI; // 敵AI
    [SerializeField] private EnemyStatus enemyStatus;
    [SerializeField] private BattleParticipantManager participantManager;
    #endregion

    #region State
    public event Action OnAttack; // 攻撃イベント

    private List<IBattleParticipant> player = new List<IBattleParticipant>();

    private EnemyCommandType usingCommand = EnemyCommandType.LIGHT_ATTACK; // 使用するコマンド
    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player.Add(participantManager.player);
    }

    /// @brief コマンドを指令します
    public void OperateCommand()
    {
        OnAttack?.Invoke();

        // 指令されたコマンドが存在する場合実行します
        foreach (EnemyCommand command in enemyCommands)
        {
            if (command.enemyCommandType != usingCommand)
            {
                continue;
            }

            command.Execute(enemyStatus, player);
            return;
        }
    }
}
