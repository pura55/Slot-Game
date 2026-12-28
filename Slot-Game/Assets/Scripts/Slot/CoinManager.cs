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
    // setting values: (ex)[SerializeField]
    #region Config
    [Header("コイン枚数")]
    [SerializeField] private int coinsOwned = 15000;        // コイン保有数(はじめの枚数)

    [Header("BET(企画が調整する値)")]
    [SerializeField] private int betCost = 300;             // 1回のBETで引かれる枚数

    [Header("払い出し枚数(企画が調整する値)")]
    [SerializeField] private int coinPayout = 900;          // COIN(小)が入賞したときに増える枚数
    [SerializeField] private int bigCoinPayout = 1500;      // BIG_COIN(大)が入賞したときに増える枚数

    [Header("増えるときの演出")]
    [SerializeField] private float coinsPerSecond = 300f;   // 数字が増える速さ(1秒に何枚)
    [SerializeField] private float maxCountSeconds = 3.0f;  // 増え終わるまでの最大秒数(大量のときは、これに合わせて速くする)

    [Header("TMP")]
    [SerializeField] private TMP_Text numberText;

    [Header("ゲームオーバー(仮)")]
    [SerializeField] private GameObject gameOverObject;     // コインがなくなったときに出すもの(空でもよい)
    #endregion

    // member values
    #region State
    private bool isUsed = false;        // すでにBET分を使用したか
    private float displayedCoins;       // 画面に表示している枚数(実際の枚数に向かって、少しずつ近づく)
    private int startCoins;             // はじめの枚数(やり直すときに戻す)
    private bool isGameOver;            // ゲームオーバーになったか
    #endregion

    // (ex) get,set
    #region Properties
    public bool IsUsed => isUsed;
    public bool IsGameOver => isGameOver;

    // ゲームオーバーになったときの通知(シーン移動などは、聞く側でつなぐ)
    public static event System.Action OnGameOver;

    // BETを受け付けない状態か(リプレイのあとの無料ゲーム中や、ゲーム中)
    public bool BetLocked { get; set; }

    // BETに必要な枚数を持っているか
    public bool HasEnoughCoins => coinsOwned >= betCost;
    #endregion

    // default method
    #region Unity Lifecycle
    private void Start()
    {
        startCoins = coinsOwned;
        displayedCoins = coinsOwned;
        UpdateText();

        if (gameOverObject != null)
        {
            gameOverObject.SetActive(false);
        }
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
    #endregion

    #region Public Methods
    // コインを追加します
    public void AddGold()
    {
        ChangeCoinsNumber(100);
    }

    // ボタンでBET分を消費します(1回だけ)
    public void UseCoin()
    {
        // BETを受け付けない間は、何もしない
        if (BetLocked || isGameOver)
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

    // ベットの許可を行います
    public void ApplyBet()
    {
        isUsed = false;
    }

    // 入賞した役に応じて、コインを増やします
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

    // 1ゲームが終わったあとに呼びます。次にBETできる枚数がなければ、ゲームオーバーにします
    // freeNextGame が true のとき(リプレイの次)は、BETが要らないので、続けられます
    public void CheckGameOver(bool freeNextGame)
    {
        if (isGameOver || freeNextGame || isUsed)
        {
            return;
        }

        if (HasEnoughCoins)
        {
            return;
        }

        isGameOver = true;
        Debug.Log("コインがなくなりました:ゲームオーバー");

        if (gameOverObject != null)
        {
            gameOverObject.SetActive(true);
        }

        OnGameOver?.Invoke();
    }

    // はじめの枚数に戻して、やり直します
    public void Restart()
    {
        coinsOwned = startCoins;
        displayedCoins = coinsOwned;
        isUsed = false;
        isGameOver = false;
        UpdateText();

        if (gameOverObject != null)
        {
            gameOverObject.SetActive(false);
        }
    }
    #endregion

    #region Private Methods
    // 表示する数字を、実際の枚数に向かって、少しずつ近づけます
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

    // 表示する文字を更新します
    private void UpdateText()
    {
        if (numberText == null)
        {
            return;
        }

        numberText.text = $"{Mathf.RoundToInt(displayedCoins)}";
    }

    // コインの枚数を変更します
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

    // ゲームオーバーの確認用(Inspector右上のメニューから実行)
    [ContextMenu("Debug: コインを0にしてゲームオーバー")]
    private void DebugGameOver()
    {
        coinsOwned = 0;
        displayedCoins = 0;
        UpdateText();
        CheckGameOver(false);
    }

    // デバックインプットを行います。
    private void DebugInput()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            AddGold();
        }
    }
    #endregion
}
