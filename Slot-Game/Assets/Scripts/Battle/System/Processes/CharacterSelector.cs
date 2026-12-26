using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// キャラクターセレクター
/// 
/// キャラクターの選択を行います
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
    [SerializeField] private BattleEvent battleEvent; // イベント
    [SerializeField] private AtBattleManager atBattleManager; // atバトルマネージャー
    #endregion

    // member values
    #region State
    private int currentElement; // 現在のセレクトアイコン
    #endregion

    // (ex) get,set
    #region Properties
    // 選択されたキャラのID
    public int SelectedCharacterId { get; private set; }
    #endregion

    // default method
    #region Unity Lifecycle
    private void Awake()
    {
        SelectedCharacterId = table.Draw().characterIndex;
        Debug.Log("選択されたID:" + SelectedCharacterId);
    }

    private void Start()
    {
        StartCoroutine(WaitStartSelection());
    }
    #endregion

    #region Public Methods
    #endregion

    #region Private Methods

    /// @brief アイコンを設定します
    private void SetIcon(int index, bool isBright, int deleteFlag)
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

        if(deleteFlag == 404)
        {
            characterIconSlots[index].image.enabled = false;
        }
    }

    /// @brief 選択待機を行います
    IEnumerator WaitStartSelection()
    {
        yield return new WaitUntil(() => atBattleManager.IsReady);
        yield return new WaitForSeconds(waitStart);

        StartCoroutine(EffectSelect(SelectedCharacterId));
    }

    /// @brief 選択演出を行います
    IEnumerator EffectSelect(int selectIndex)
    {
        float interval = changeSpeed;
        selectIndex -= 13; // 選択するキャラの先頭IDが13であるため

        // 全てを暗くして、先頭を光らせます
        for (int i = 0; i < characterIconSlots.Count; i++)
        {
            SetIcon(i, false,0);
        }

        currentElement = 0;
        SetIcon(currentElement, true,0);

        while (true)
        {
            yield return new WaitForSeconds(interval);

            // 現在のアイコンを明るくし次のアイコンを暗くします
            SetIcon(currentElement, false,0);
            currentElement = (currentElement + 1) % characterIconSlots.Count;
            SetIcon(currentElement, true,0);

            // 止める条件
            if (interval >= stopInterval && currentElement == selectIndex)
            {
                break;
            }

            // インターバルに遅延を書けます
            interval = Mathf.Min(interval * slowRate, stopInterval);
        }

        yield return new WaitForSeconds(1f);

        for (int i = 0; i < characterIconSlots.Count; i++)
        {
            SetIcon(i, false,404);
        }

        // 選択終了を通知します
        battleEvent?.FinishedSelection();
    }
    #endregion
}
