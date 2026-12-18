using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// class シーンローダー
/// シーンロードを切り替えるクラス
/// </summary>
public class SceneLoader : MonoBehaviour
{
    // member values
    #region State
    bool isSwitching;
    #endregion

    // (ex) get,set
    #region Properties
    public static SceneLoader Instance { get; private set; }
    #endregion

    // default method
    #region Unity Lifecycle
    private void Awake()
    {
        Instance = this;
    }
    #endregion

    #region Public Methods
    public void Switch(string nextName, string unloadName)
    {
        if (isSwitching) return; // 切り替え中の二重呼び出しを防ぐ
        StartCoroutine(Run(nextName, unloadName));
    }
    #endregion

    #region Private Methods
    IEnumerator Run(string nextName, string unloadName)
    {
        isSwitching = true;

        Scene unload = SceneManager.GetSceneByName(unloadName);
        if (unload.isLoaded)
        {
            yield return SceneManager.UnloadSceneAsync(unload);
        }

        yield return SceneManager.LoadSceneAsync(nextName, LoadSceneMode.Additive);

        isSwitching = false;
    }
    #endregion
}
