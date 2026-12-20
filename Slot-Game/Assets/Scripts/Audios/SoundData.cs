using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// サウンドデータ
/// 
/// 音のデータを保持します
/// </summary>
[CreateAssetMenu(menuName = "Audio/SoundData")]
public class SoundData : ScriptableObject
{
    #region Config
    public List<AudioClip> clips; // 同じ音源で複数の種類がある場合を想定します
    [Range(0f, 1f)]
    public float volume = 1f; // ボリューム
    public float minPitch; // ピッチの最小値
    public float maxPitch; // ピッチの最大値
    #endregion

    #region Public Methods
    /// @brief 音のデータを取得します
    /// @param clip クリップ
    /// @param volume ボリューム
    /// @param pitch ピッチ
    public bool GetAudio(out AudioClip clip, out float volume, out float pitch)
    {
        // データが存在しないためダミーを返します
        if (clips == null || clips.Count == 0)
        {
            clip = null; 
            volume = 0f; 
            pitch = 1f;
            return false;
        }

        // クリップやピッチに揺らぎを加えます
        clip = clips[Random.Range(0, clips.Count)];
        volume = this.volume;
        pitch = Random.Range(minPitch, maxPitch);
        return true;
    }
    #endregion
}
