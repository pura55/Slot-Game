using UnityEngine;

/// <summary>
/// プールされるオーディオソース
/// </summary>
public class PooledAudioSource : APooledObject
{
    public AudioSource Source { get; private set; }

    void Awake()
    {
        Source = gameObject.AddComponent<AudioSource>();
        Source.playOnAwake = false;
    }
}
