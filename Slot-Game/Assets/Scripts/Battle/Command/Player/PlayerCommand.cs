using System.Collections.Generic;
using System.Threading;
using UnityEngine;

/// <summary>
/// プレイヤーのコマンド
/// </summary>
[CreateAssetMenu(menuName = "Command/PlayerCommand_Create")]
public class PlayerCommand : ScriptableObject, ICommandable
{
    #region Config
    public PlayerCommandType playerCommandType; // コマンドの種類
    public string commandDescription = string.Empty; // コマンドの説明

    public List<CommandEffect> commandEffects; // コマンドの効果

    [SerializeField] private float commandDelay = 0f; // コマンドの遅延
    #endregion

    /// @brief コマンドを実行します
    public void Execute(GameObject user, List<GameObject> target)
    {
        // ターゲットの参照先が存在しない場合処理を抜けます
        if(target.Count < 1)
        {
            Debug.Log("コマンド実行対象が存在しません");
            return;
        }

        CommandDelayAsync(user, target, Application.exitCancellationToken);
    }

    /// @brief コマンド発生の遅延を待機します
    private async void CommandDelayAsync(GameObject user, List<GameObject> target, CancellationToken token)
    {
        await Awaitable.WaitForSecondsAsync(commandDelay, token);

        // このコマンドに付属している効果を反映します
        foreach (CommandEffect effect in commandEffects)
        {
            effect.ApplyEffect(user, target);
        }

        BattleStateObserver.PlayerBattleState = CharacterBattleState.IDLE;
    }
}
