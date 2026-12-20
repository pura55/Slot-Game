using UnityEngine;
using System;

/// <summary>
/// オーディオイベント
/// 
/// オーディオ関係のイベントを管理します
/// </summary>
[CreateAssetMenu(menuName = "Event/AudioEvent")]
public class AudioEvent : ScriptableObject
{
    // member values
    #region State
    public event Action<SoundData> OnPlaySE; // SE再生のイベントを行います
    #endregion

    #region Public Methods

    /// @brief SE再生のイベントを行います
    public void PlaySE(SoundData data)
    {
        OnPlaySE?.Invoke(data);
    }
    #endregion
}