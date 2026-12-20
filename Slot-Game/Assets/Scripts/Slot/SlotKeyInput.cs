using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

//キーボードの入力を、スロットの操作につなぐスクリプトです
public class SlotKeyInput : MonoBehaviour
{
    [SerializeField] private StopButton stopButton;
    [SerializeField] private Button betButton;
    [SerializeField] private CoinManager coinManager;

    [SerializeField] private Key betKey = Key.LeftArrow;
    [SerializeField] private Key leverKey = Key.Space;
    [SerializeField] private Key stopLeftKey = Key.Digit1;
    [SerializeField] private Key stopCenterKey = Key.Digit2;
    [SerializeField] private Key stopRightKey = Key.Digit3;

    void Update()
    {
        Keyboard kb = Keyboard.current;

        if (kb == null)
        {
            return;
        }

        if(kb[betKey].wasPressedThisFrame)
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

    void Bet()
    {
        foreach(var r in stopButton.reels)
        {
            if(r.IsSpinning)
            {
                return;
            }
        }

        if (stopButton.IsFreeNextGame)
        {
            return;
        }

        if (coinManager!=null&& coinManager.IsUsed)
        {
            return;
        }

        if (betButton != null)
        {
            betButton.onClick.Invoke();
        }
    }
}
