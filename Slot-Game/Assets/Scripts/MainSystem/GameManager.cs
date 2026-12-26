using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


/// <summary>
/// ゲームマネージャー
/// 
/// ゲーム管理を行います
/// </summary>
public class GameManager : MonoBehaviour
{
    #region Config
    [SerializeField] private StageProgressTracker stageProgressTracker; // ステージトラッカー
    #endregion

    private void Awake()
    {
        stageProgressTracker.ResetStage();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RemoveDuplicateEventSystem();
        PlayerLevelManager.InitLevel();
        //LoadBattleScene();
    }

    // Update is called once per frame
    void Update()
    {
        ChangePlayMode();
    }

   
    /// @brief 重複したEventSystemを削除します
    private void RemoveDuplicateEventSystem()
    {
        // 現在のEventSystemを取得
        EventSystem current = EventSystem.current;

        // 全EventSystemを取得
        EventSystem[] allEventSystems = FindObjectsByType<EventSystem>(FindObjectsSortMode.None);

        // 重複があれば削除
        foreach (EventSystem es in allEventSystems)
        {
            if (es != current)
            {
                Debug.Log("EventSystemを削除します: " + es.name);
                Destroy(es.gameObject);
            }
        }
    }

    /// @brief プレイする際のモードを変更します
    private void ChangePlayMode()
    {
        if(Keyboard.current.tabKey.wasPressedThisFrame)
        {
            if(!DebugManager.IsDebug)
            {
                DebugManager.IsDebug = true;
                Debug.Log("デバックモードに入りました。");
            }
            else
            {
                DebugManager.IsDebug = false;
                Debug.Log("デバックモードを解除しました。");
            }
        }
    }

    private void LoadBattleScene()
    {
        SceneManager.LoadSceneAsync("BattleScene", LoadSceneMode.Additive);
    }

    /// @brief タイトルシーンのロードを行います
    public void BackToTitle()
    {
        SceneManager.LoadScene("Title");
    }
}


