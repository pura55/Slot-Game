using UnityEngine;
using UnityEngine.Audio; 

/// <summary>
/// オーディオマネージャー
/// 
/// オトン再生管理を担当します
/// </summary>
public class AudioManager : MonoBehaviour
{
    #region Config
    [SerializeField] private AudioMixer mixer; // ミキサー
    [SerializeField] private AudioMixerGroup seGroup; // ミキサーグループ
    [SerializeField] private AudioEvent audioEvent; // イベント
    [SerializeField] private uint poolSize = 10; // プールサイズ
    #endregion

    #region State
    private ObjectPool<PooledAudioSource> audioSourcePool; // オブジェクトプール
    #endregion

    private void OnEnable()
    {
        audioEvent.OnPlaySE += PlaySE;
    }

    private void OnDisable()
    {
        audioEvent.OnPlaySE -= PlaySE;
    }

    void Awake()
    {
        // ファクトリーを生成します
        AudioSourceFactory factory = new AudioSourceFactory(transform, seGroup);
        // オブジェクトプールを生成します
        audioSourcePool = new ObjectPool<PooledAudioSource>(factory);
        audioSourcePool.PoolSetUp(poolSize);
    }

    /// @brief SEの再生を行います
    /// @brief data SEのサウンドデータ
    public void PlaySE(SoundData data)
    {
        // データの取得を行います
        if (!data.GetAudio(out AudioClip clip, out float vol, out float pitch)) return;

        // プールから取り出しを行います
        PooledAudioSource pooled = audioSourcePool.GetFromPool() as PooledAudioSource;
        if (pooled == null) return;

        // 取得したプール用オーディオソースに
        // サウンドデータの設定を適用します
        AudioSource source = pooled.Source;
        source.clip = clip;
        source.outputAudioMixerGroup = seGroup;
        source.volume = vol;
        source.pitch = pitch;
        source.Play();
        _ = ReturnAfter(pooled, clip.length / pitch);
    }

    /// @brief 返却処理を待機します
    async Awaitable ReturnAfter(APooledObject pooledObject, float seconds)
    {
        await Awaitable.WaitForSecondsAsync(seconds, destroyCancellationToken);
        pooledObject.Release();
    }

    // 全体音量はここ（0から1のスライダー値）
    public void SetSEVolume(float v)
        => mixer.SetFloat("SEVolume", Mathf.Log10(Mathf.Max(v, 0.0001f)) * 20f);
}