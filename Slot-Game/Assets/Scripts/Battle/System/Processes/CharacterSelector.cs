using UnityEngine;

/// <summary>
/// class explanation
/// </summary>
public class CharacterSelector : MonoBehaviour
{
    // setting values: (ex)[SerializeField]
    #region Config
    [SerializeField] private LootTable table; // ルートテーブル
    [SerializeField] private float changeSpeed = 0.5f; // アイコンの変更時間
    [SerializeField] private int selectionCount;
    #endregion

    // member values
    #region State
    private int currentCount; // 現在の選択カウント
    private float currentChanging; // 現在の変更時間 
    private int currentElement; // 現在のセレクトアイコン
    private bool isSelectionStop;
    #endregion

    // (ex) get,set
    #region Properties
    #endregion

    // default method
    #region Unity Lifecycle
    private void Awake()
    {
        
    }

    private void Start()
    {
        isSelectionStop = true;
    }

    private void Update()
    {
        if(isSelectionStop)
        {
            return;
        }

        EffectSelection();
    }
    #endregion

    #region Public Methods
    #endregion

    #region Private Methods
    /// @brief 選択演出を行います
    private void EffectSelection()
    {
        if (changeSpeed <= currentChanging)
        {
            currentChanging = 0f;

            if (selectionCount <= currentCount)
            {
                currentElement++;
                return;
            }
        }

        currentChanging += Time.deltaTime;

 


    }

    /// @brief 選択を開始します
    private void OnSelectStart()
    {
        isSelectionStop = false;
        currentChanging = 0f;
        currentCount = 0;
    }
    #endregion
}
