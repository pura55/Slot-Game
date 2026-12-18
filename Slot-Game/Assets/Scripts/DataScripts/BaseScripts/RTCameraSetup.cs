using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Camera))]
public class RTCameraSetup : MonoBehaviour
{
    [SerializeField] RenderTexture rt;

    void Awake()
    {
        // MainGameが読み込まれていない（シーン単体で開いている）時は何もしない
        if (!SceneManager.GetSceneByName("MainGame").isLoaded) return;

        GetComponent<Camera>().targetTexture = rt;

        // MainGame側のAudioListenerと重複しないように無効化
        AudioListener listener = GetComponent<AudioListener>();
        if (listener != null) listener.enabled = false;
    }
}