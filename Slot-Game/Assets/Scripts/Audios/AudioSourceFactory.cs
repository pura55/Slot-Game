using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// オーディオソースファクトリー
/// 
/// オーディオソースがアタッチされたオブジェクトを生成します
/// </summary>
public class AudioSourceFactory : IPooledObjectFactory
{
    #region State
    private readonly Transform parent; // 親オブジェクトのトランスフォーム
    private readonly AudioMixerGroup group; // ミキサーグループ
    #endregion

    /// @brief 初期設定を行います
    public AudioSourceFactory(Transform parent, AudioMixerGroup group)
    {
        this.parent = parent;
        this.group = group;
    }

    /// @brief オブジェクトの生成を行います
    public APooledObject Create()
    {
        // SE再生オブジェクトを生成し
        // 必要なコンポーネントのアタッチや設定を行います
        GameObject gameObject = new GameObject("SE");
        gameObject.transform.SetParent(parent);
        var pooled = gameObject.AddComponent<PooledAudioSource>();
        pooled.Source.outputAudioMixerGroup = group;
        return pooled;
    }
}