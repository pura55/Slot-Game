using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

/// <summary>
/// ボーナス待ち・ランプ・CZ / AT を管理する
/// </summary>
public class BonusManager : MonoBehaviour
{
    // setting values: (ex)[SerializeField]
    #region Config
    [Header("ランプ")]
    [FormerlySerializedAs("pekaFirstRate")]
    [SerializeField] private float lampFirstRate = 0.5f;    // ボーナス当選時に、すぐランプを点ける確率(残りは、停止後に点く)
    [FormerlySerializedAs("pekaLamp")]
    [SerializeField] private GameObject bonusLamp;          // 金色(CT待ち)
    [SerializeField] private GameObject attackLamp;         // 赤色(AT待ち)

    [Header("CZ・ATの長さ")]
    [SerializeField] private int rotate = 20;               // 消化ゲーム数(7 7 BAR は半分)

    [Header("プレミアリプレイ(BAR/7/BARなど)が揃ったとき")]
    [SerializeField] private float premiumAttackRate = 0.5f;    // 赤ランプ(AT待ち)になる確率
    [SerializeField] private float premiumBonusRate = 0.5f;     // 金ランプ(ボーナス待ち)になる確率
    [SerializeField] private float premiumBigRate = 0.5f;       // 金ランプのとき777(大)になる割合

    [Header("デバッグ(開発中だけ使う)")]
    [SerializeField] private bool enableDebugKeys = true;       // ONなら、デバッグ用のキーが使える
    [SerializeField] private Key debugAttackWaitKey = Key.F2;   // AT待ち(赤ランプ)にするキー
    [SerializeField] private Key debugAttackStartKey = Key.F3;  // ATに即突入するキー

    [Header("Event")]
    [SerializeField] private LoadEvent loadEvent;// ロードイベント
    #endregion

    // member values
    #region State
    public Role bonusFlag = Role.None;      // ボーナス待ち(BIG_BONUS/BONUS)
    public bool attackFlag;                 // AT待ち(戦闘側から true にされる)

    private bool lampAfterStop;             // 停止後にランプを点けるか
    private BonusMode lastGameMode;         // 最後のゲームを遊んでいるモード(通常のときは None)
    #endregion

    // (ex) get,set
    #region Properties
    //今の状態(通常・CZ・AT)。最後のゲームの最中は、通常になる
    public BonusMode Mode { get; private set; }

    //残りゲーム数
    public int GamesLeft { get; private set; }

    //今のゲームで有効なモード(最後のゲームの最中も、消えない)
    public BonusMode ActiveMode
    {
        get { return Mode != BonusMode.None ? Mode : lastGameMode; }
    }

    //CZ・ATが始まったとき(引数:始まったモード)
    public static event System.Action<BonusMode> OnModeStarted;

    //CZ・ATが終わったとき(最後のゲームが終わった直後。引数:終わったモード)
    public static event System.Action<BonusMode> OnModeEnded;
    #endregion

    // default method
    #region Unity Lifecycle
    private void Update()
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (!enableDebugKeys)
        {
            return;
        }

        Keyboard kb = Keyboard.current;

        if (kb == null)
        {
            return;
        }

        if (kb[debugAttackWaitKey].wasPressedThisFrame)
        {
            DebugAttackWait();
        }

        if (kb[debugAttackStartKey].wasPressedThisFrame)
        {
            DebugAttackStart();
        }
#endif
    }
    #endregion

    #region Public Methods
    //当選役が決まったとき(ボーナスなら、ボーナス待ちにする)
    public void OnRoleDrawn(Role role)
    {
        bool isBonusRole = role == Role.BIG_BONUS || role == Role.BONUS;

        if (isBonusRole && bonusFlag == Role.None)
        {
            bonusFlag = role;
            Debug.Log("ボーナス当選：" + bonusFlag);

            if (Random.value < lampFirstRate)
            {
                SetBonusLamp(true);         // すぐ点く
            }
            else
            {
                lampAfterStop = true;       // 停止後に点く
            }
        }
    }

    //CZ・ATのゲームを1つ消化する(スタートのときに呼ぶ)
    public void ConsumeModeGame()
    {
        if (Mode == BonusMode.None)
        {
            return;
        }

        GamesLeft--;
        Debug.Log(Mode + " 残り" + GamesLeft + "ゲーム");

        if (GamesLeft <= 0)
        {
            // このゲームが最後。終わりの合図は、ゲームが終わってから出す
            lastGameMode = Mode;
            Mode = BonusMode.None;
            GamesLeft = 0;
        }
    }

    //今、揃ってよい並びか
    public bool IsAllowedTriple(Symbol a, Symbol b, Symbol c)
    {
        if (SlotRules.MatchBonus(bonusFlag, a, b, c))
        {
            return true;
        }

        if (attackFlag && SlotRules.IsBarBarBar(a, b, c))
        {
            return true;
        }

        return false;
    }

    //ボーナス待ちで7(777/77BAR)が揃ったら、CZ に入る
    public bool TryAlign(Symbol a, Symbol b, Symbol c)
    {
        if (!SlotRules.MatchBonus(bonusFlag, a, b, c))
        {
            return false;
        }

        Debug.Log("ボーナス成立：" + bonusFlag);

        if (bonusFlag == Role.BIG_BONUS)
        {
            StartMode(BonusMode.ChanceZone, rotate);                            // 大: 多い
        }
        else
        {
            StartMode(BonusMode.ChanceZone, Mathf.CeilToInt(rotate / 2f));      // 小: 半分
        }

        bonusFlag = Role.None;
        SetBonusLamp(false);
        return true;
    }

    //AT待ちのとき、BARBARBAR が揃ったら、AT に入る
    public bool TryAlignAttack(Symbol a, Symbol b, Symbol c)
    {
        if (!attackFlag || !SlotRules.IsBarBarBar(a, b, c))
        {
            return false;
        }

        Debug.Log("アタックタイム突入");
        attackFlag = false;
        SetAttackLamp(false);
        StartMode(BonusMode.AttackTime, rotate);
        return true;
    }

    //プレミアリプレイが揃ったとき(赤・金のランプを、それぞれ確率で点ける)
    public void OnPremiumReplay()
    {
        if (!attackFlag && Random.value < premiumAttackRate)
        {
            Debug.Log("プレミア: AT待ち(赤ランプ)");
            SetAttackFlag();
        }

        if (bonusFlag == Role.None && Random.value < premiumBonusRate)
        {
            bonusFlag = Random.value < premiumBigRate ? Role.BIG_BONUS : Role.BONUS;
            Debug.Log("プレミア: ボーナス待ち(金ランプ) " + bonusFlag);
            SetBonusLamp(true);
        }
    }

    //1ゲーム終わったとき(停止後に点けるランプ、CZ・ATの終了の合図)
    public void OnGameEnd()
    {
        if (lampAfterStop)
        {
            lampAfterStop = false;

            if (bonusFlag != Role.None)
            {
                SetBonusLamp(true);
            }
        }

        // 最後のゲームが終わったら、CZ・ATが終わったことを知らせる
        if (lastGameMode != BonusMode.None)
        {
            BonusMode ended = lastGameMode;
            lastGameMode = BonusMode.None;

            Debug.Log(ended + " 終了");
            OnModeEnded?.Invoke(ended);
        }
    }

    //戦闘側から呼ぶ(敵をn体倒したとき): AT待ち(赤ランプ)にする
    public void SetAttackFlag()
    {
        attackFlag = true;
        SetAttackLamp(true);
    }

    //デバッグ:AT待ち(赤ランプ)にする(そのあと BAR BAR BAR を揃えると AT に入る)
    [ContextMenu("Debug: AT待ち(赤ランプ)にする")]
    public void DebugAttackWait()
    {
        Debug.Log("[デバッグ] AT待ちにします");
        SetAttackFlag();
    }

    //デバッグ:揃えなくても、ATに即突入する
    [ContextMenu("Debug: ATに即突入する")]
    public void DebugAttackStart()
    {
        Debug.Log("[デバッグ] ATに即突入します");

        attackFlag = false;
        SetAttackLamp(false);
        StartMode(BonusMode.AttackTime, rotate);
    }
    #endregion

    #region Private Methods
    //CZ・ATを始める
    private void StartMode(BonusMode mode, int games)
    {
        Mode = mode;
        GamesLeft = games;
        Debug.Log(mode + " 突入 " + games + "ゲーム");

        OnModeStarted?.Invoke(mode);

        switch (mode)
        {
            case BonusMode.AttackTime:
                loadEvent?.StartLoadAtScene();
                break;
            default:
                break;
        }
    }

    //金ランプ(ボーナス待ち)の表示を切り替える
    private void SetBonusLamp(bool on)
    {
        if (bonusLamp != null)
        {
            bonusLamp.SetActive(on);
        }
    }

    //赤ランプ(AT待ち)の表示を切り替える
    private void SetAttackLamp(bool on)
    {
        if (attackLamp != null)
        {
            attackLamp.SetActive(on);
        }
    }
    #endregion
}