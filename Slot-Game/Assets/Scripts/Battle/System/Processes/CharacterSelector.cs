using UnityEngine;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// class explanation
/// </summary>
public class CharacterSelector : MonoBehaviour
{
    // setting values: (ex)[SerializeField]
    #region Config
    [SerializeField] private LootTable table; // ルートテーブル
    [SerializeField] private float waitStart = 6f; // 開始待機
    [SerializeField] private float changeSpeed = 1f;
    [SerializeField] private float slowRate = 1.1f;      // 遅延倍率
    [SerializeField] private float stopInterval = 0.5f;  // 停止待機時間の指標
    [SerializeField] private List<CharacterIconSlot> characterIconSlots = new List<CharacterIconSlot>(); // キャラ選択アイコン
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
    }
    #endregion

    #region Public Methods
    #endregion

    #region Private Methods

    /// @brief アイコンを設定します
    private void SetIcon(int index, bool isBright)
    {
        CharacterData characterData = characterIconSlots[index].characterData;

        if (isBright)
        {
            characterIconSlots[index].image.sprite = characterData.brightIcon;
        }
        else
        {
            characterIconSlots[index].image.sprite = characterData.darkIcon;
        }
    }

    IEnumerator WaitStartCharacter()
    {
        yield return new WaitForSeconds(waitStart);

        StartCoroutine(EffectSelect(table.Draw().characterIndex));
    }

    IEnumerator EffectSelect(int selectIndex)
    {
        float interval = changeSpeed;
        selectIndex -= 13; // 選択するキャラの先頭IDが13であるため

        // 全てを暗くして、先頭を光らせます
        for (int i = 0; i < characterIconSlots.Count; i++)
        {
            SetIcon(i, false);
        }

        currentElement = 0;
        SetIcon(currentElement, true);

        while (true)
        {
            yield return new WaitForSeconds(interval);

            // 現在のアイコンを明るくし次のアイコンを暗くします
            SetIcon(currentElement, false);
            currentElement = (currentElement + 1) % characterIconSlots.Count;
            SetIcon(currentElement, true);

            // 止める条件
            if (interval >= stopInterval && currentElement == selectIndex)
            {
                break;
            }

            // インターバルに遅延を書けます
            interval = Mathf.Min(interval * slowRate, stopInterval);
        }
    }
    #endregion
}
