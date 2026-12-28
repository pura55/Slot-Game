using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

/// <summary>
/// SlotKeyInput
/// 
/// キーボードの入力を、スロットの操作につなぐスクリプト
/// </summary>
public class SlotKeyInput : MonoBehaviour
{
    // setting values: (ex)[SerializeField]
    #region Config
    [SerializeField] private StopButton stopButton;
    [SerializeField] private Button betButton;
    [SerializeField] private CoinManager coinManager;

    [Header("キー設定")]
    [SerializeField] private Key betKey = Key.LeftArrow;
    [SerializeField] private Key leverKey = Key.Space;
    [SerializeField] private Key stopLeftKey = Key.Digit1;
    [SerializeField] private Key stopCenterKey = Key.Digit2;
    [SerializeField] private Key stopRightKey = Key.Digit3;
    #endregion

    // member values
    #region State
    #endregion

    // (ex) get,set
    #region Properties
    #endregion

    // default method
    #region Unity Lifecycle
    private void Update()
    {
        Keyboard kb = Keyboard.current;

        if (kb == null)
        {
            return;
        }

        if (kb[betKey].wasPressedThisFrame)
        {
            Bet();
        }

        if (kb[leverKey].wasPressedThisFrame)
        {
            stopButton.StartAll();
        }

        if (kb[stopLeftKey].wasPressedThisFrame)
        {
            stopButton.StopLeft();
        }

        if (kb[stopCenterKey].wasPressedThisFrame)
        {
            stopButton.StopCenter();
        }

        if (kb[stopRightKey].wasPressedThisFrame)
        {
            stopButton.StopRight();
        }
    }
    #endregion

    #region Public Methods
    #endregion

    #region Private Methods
    // BETボタンを押したことにします
    private void Bet()
    {
        // 回っている間は、BETできない
        foreach (var r in stopButton.reels)
        {
            if (r.IsSpinning)
            {
                return;
            }
        }

        // リプレイの次のゲームは、BET不要
        if (stopButton.IsFreeNextGame)
        {
            return;
        }

        // すでにBETしていたら、何もしない
        if (coinManager != null && coinManager.IsUsed)
        {
            return;
        }

        if (betButton != null)
        {
            betButton.onClick.Invoke();
        }
    }
    #endregion
}
