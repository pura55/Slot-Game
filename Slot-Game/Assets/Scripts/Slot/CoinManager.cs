using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

/// <summary>
/// CoinManager
/// 
/// コインを管理するスクリプト
/// </summary>
public class CoinManager : MonoBehaviour
{
    [Header("コイン枚数")]
    [SerializeField] private int coinsOwned = 15000; // コイン保有数(はじめの枚数)

    [Header("BET(企画が調整する値)")]
    [SerializeField] private int betCost = 300;         // 1回のBETで引かれる枚数

    [Header("払い出し枚数(企画が調整する値)")]
    [SerializeField] private int coinPayout = 900;      // COIN(小)が入賞したときに増える枚数
    [SerializeField] private int bigCoinPayout = 1500;  // BIG_COIN(大)が入賞したときに増える枚数

    [Header("増えるときの演出")]
    [SerializeField] private float coinsPerSecond = 300f;   // 数字が増える速さ(1秒に何枚)
    [SerializeField] private float maxCountSeconds = 3.0f;  // 増え終わるまでの最大秒数(大量のときは、これに合わせて速くする)

    [Header("TMP")]
    [SerializeField] private TMP_Text numberText;

    // すでに使用したか
    private bool isUsed = false;
    public bool IsUsed => isUsed;

    // BETを受け付けない状態か(リプレイのあとの無料ゲーム中や、ゲーム中)
    public bool BetLocked { get; set; }

    // BETに必要な枚数を持っているか
    public bool HasEnoughCoins => coinsOwned >= betCost;

    // 画面に表示している枚数(実際の枚数に向かって、少しずつ近づく)
    private float displayedCoins;

    void Start()
    {
        displayedCoins = coinsOwned;
        UpdateText();
    }

    private void Update()
    {
        UpdateDisplay();

        if (!DebugManager.IsDebug)
        {
            return;
        }

        DebugInput();
    }

    /// @brief コインを追加します
    public void AddGold()
    {
        ChangeCoinsNumber(100);
    }

    // ボタンでBET分を消費（1回だけ）
    public void UseCoin()
    {
        // BETを受け付けない間は、何もしない
        if (BetLocked)
        {
            return;
        }

        // すでに消費していたら何もしない
        if (isUsed)
        {
            return;
        }

        // 足りなければ消費できない
        if (coinsOwned < betCost)
        {
            Debug.Log("枚数が足りません");
            return;
        }

        // BET分を消費
        ChangeCoinsNumber(-betCost);
        isUsed = true;

        Debug.Log(betCost + "枚消費しました");
    }

    /// @brief ベットの許可を行います
    public void ApplyBet()
    {
        isUsed = false;
    }

    /// @brief 入賞した役に応じて、コインを増やします
    public void PayOut(Role role)
    {
        int amount = 0;

        if (role == Role.COIN)
        {
            amount = coinPayout;
        }
        else if (role == Role.BIG_COIN)
        {
            amount = bigCoinPayout;
        }

        if (amount <= 0)
        {
            return;
        }

        ChangeCoinsNumber(amount);

        Debug.Log(role + " 入賞:" + amount + "枚 増えました");
    }

    /// @brief 表示する数字を、実際の枚数に向かって、少しずつ近づけます
    private void UpdateDisplay()
    {
        if (Mathf.Approximately(displayedCoins, coinsOwned))
        {
            return;
        }

        // 残りが多いときは、最大秒数で終わるように、速くする
        float remaining = Mathf.Abs(coinsOwned - displayedCoins);
        float speed = Mathf.Max(coinsPerSecond, remaining / Mathf.Max(0.01f, maxCountSeconds));

        displayedCoins = Mathf.MoveTowards(displayedCoins, coinsOwned, speed * Time.deltaTime);
        UpdateText();
    }

    void UpdateText()
    {
        if (numberText == null)
        {
            return;
        }

        numberText.text = $"{Mathf.RoundToInt(displayedCoins)}";
    }

    /// @brief コインの枚数を変更します
    private void ChangeCoinsNumber(int amount)
    {
        coinsOwned += amount;

        // 減ったときは、すぐに表示を変える(増えたときは、少しずつ増やす)
        if (amount < 0)
        {
            displayedCoins = coinsOwned;
            UpdateText();
        }
    }

    /// @brief デバックインプットを行います。
    private void DebugInput()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            AddGold();
        }
    }
}