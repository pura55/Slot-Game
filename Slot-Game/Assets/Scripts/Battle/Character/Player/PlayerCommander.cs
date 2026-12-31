using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// プレイヤーコマンダー
/// 
/// コマンドの指示を行います
/// </summary>
public class PlayerCommander : MonoBehaviour
{
    #region Config
    [Header("UsingCommand")]
    [SerializeField] private List<PlayerCommand> playerCommands; // プレイヤーのコマンド

    [Header("PlayerComponents")]
    [SerializeField] private PlayerManager playerManager; // プレイヤー管理者

    [SerializeField] private BattleParticipantManager participantManager;
    #endregion

    #region State
    public event Action OnAttack; // 攻撃イベント
    #endregion

    private void Update()
    {
        // 敵の行動中やプレイヤーが既に行動中の場合、処理を受け付けない
        if (BattleStateObserver.EnemyBattleState != CharacterBattleState.IDLE || BattleStateObserver.PlayerBattleState != CharacterBattleState.TURN)
        {
            return;
        }

        if(DebugManager.IsDebug)
        {
            DebugInputs();
        }
    }

    /// @brief コマンドを指示します
    public void OperateCommand(PlayerCommandType type)
    {
        if (playerManager.State != PlayerState.BATTLE)
        {
            Debug.Log("プレイヤーはバトル状態ではありません");
            return;
        }


        if (BattleStateObserver.PlayerBattleState != CharacterBattleState.TURN)
        {
            return;
        }


        BattleStateObserver.PlayerBattleState = CharacterBattleState.ACTION;

        // コマンドに攻撃効果が含まれる場合はイベントを呼び出します
        if(type == PlayerCommandType.LIGHT_ATTACK ||
           type == PlayerCommandType.HEAVY_ATTACK ||
           type == PlayerCommandType.ADDITIONAL_TURN ||
           type == PlayerCommandType.BONUS
          )
        {
            OnAttack?.Invoke();
        }


        // 指令されたコマンドが存在する場合実行します
        foreach (PlayerCommand command in playerCommands)
        {
            if (command.playerCommandType != type)
            {
                continue;
            }

            // プレイヤーの死亡後コマンド指令される可能性を防ぎます
            if (playerManager.State == PlayerState.DEAD)
            {
                return;
            }

            command.Execute(participantManager.player, participantManager.enemies);
            return;
        }
    }

    /// @brief デバック時のキー入力を行います 
    private void DebugInputs()
    {
        if (playerManager.State == PlayerState.BATTLE)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                OperateCommand(PlayerCommandType.LIGHT_ATTACK);
            }

            if (Keyboard.current.digit2Key.wasPressedThisFrame)
            {
                OperateCommand(PlayerCommandType.HEAVY_ATTACK);
            }

            if (Keyboard.current.digit3Key.wasPressedThisFrame)
            {
                OperateCommand(PlayerCommandType.HEAL);
            }

            if (Keyboard.current.digit4Key.wasPressedThisFrame)
            {
                OperateCommand(PlayerCommandType.BONUS);
            }

        }
    }
}