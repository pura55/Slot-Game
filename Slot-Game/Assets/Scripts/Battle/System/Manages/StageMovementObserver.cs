using UnityEngine;
using System;

/// <summary>
/// ステージの移動を監視します
/// </summary>
public static class StageMovementObserver
{
    // setting values: (ex)[SerializeField]
    #region Config
    #endregion

    // member values
    #region State
    public static event Action OnMove; // 移動イベント
    public static event Action OnStop; // 停止イベント
    #endregion

    // (ex) get,set
    #region Properties
    #endregion

    #region Public Methods
    /// @brief ステージを移動させます
    public static void StageMove()
    {
        OnMove?.Invoke();
    }

    /// @brief ステージを停止させます
    public static void StageStop()
    {
        OnStop?.Invoke();
    }
    #endregion

    #region Private Methods
    #endregion
}
