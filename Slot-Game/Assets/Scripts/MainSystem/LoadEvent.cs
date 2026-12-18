using UnityEngine;
using System;

/// <summary>
/// ロードイベント
/// 
/// ロードを行うためのイベントを管理します
/// </summary>
[CreateAssetMenu (menuName = "Event/LoadEvent")]
public class LoadEvent : ScriptableObject
{
    // member values
    #region State
    public event Action OnLoadBattleScene; // バトルシーンの読み込みを行います
    public event Action OnLoadAtScene; // Atシーンのロードを行います
    #endregion

    #region Public Methods

    /// @brief バトルシーンのロードイベントを開始します
    public void StartLoadBattleScene()
    {
        OnLoadBattleScene?.Invoke();
    }

    /// @brief Atシーンのロードイベントを開始します
    public void StartLoadAtScene()
    {
        OnLoadAtScene?.Invoke();
    }
    #endregion

}
