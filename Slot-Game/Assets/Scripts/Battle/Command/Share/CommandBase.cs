using System.Collections.Generic;
using System.Threading;
using UnityEngine;

/// <summary>
/// コマンドベース
/// 
/// コマンドの期てクラス
/// </summary>
public abstract class CommandBase : ScriptableObject
{
    #region Config
    public string commandDescription = string.Empty; // コマンドの説明
    public List<CommandEffect> commandEffects; // コマンドの効果

    [SerializeField] protected float commandDelay = 0f; // コマンドの遅延
    #endregion
    /// @brief コマンド実行関数
    public abstract void Execute(IBattleParticipant user, List<IBattleParticipant> target);

    /// @brief コマンド発生の遅延を待機します
    protected abstract void CommandDelayAsync(IBattleParticipant user, List<IBattleParticipant> target, CancellationToken token);

}
