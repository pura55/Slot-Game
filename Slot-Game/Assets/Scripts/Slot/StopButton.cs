using UnityEngine;
using UnityEngine.UI;
using System;

/// <summary>
/// スロット全体の流れ(スタート・ストップ・判定)を管理する
/// </summary>
public class StopButton : MonoBehaviour
{
    // setting values: (ex)[SerializeField]
    #region Config
    [Header("つなぐもの")]
    public Reelcontroller[] reels;                          // 左・中・右の順
    public Lottery lottery;
    [SerializeField] private ReelStopSolver solver;
    [SerializeField] private BonusManager bonus;
    [SerializeField] private CoinManager coinManager;

    [Header("ボタンの光")]
    [SerializeField] private ButtonLight betLight;          // BETボタン
    [SerializeField] private Button betButton;              // BETボタン(押せない間は無効にする)
    [SerializeField] private ButtonLight leverLight;        // レバー(Start)
    [SerializeField] private ButtonLight[] stopLight;       // 左・中・右の順(要素数3)
    [SerializeField] private bool glowAllStopButtons;       // ONなら3つ全部を光らせる(OFFなら次に押すボタンだけ)

    [Header("テスト用")]
    public bool ignoreBattleState;                          // ONにすると、バトルの状態を見ずに回せる

    [Header("設定")]
    [Range(1, 6)] public int setting = 1;

    [Header("テスト用(ONにすると抽選せず、指定した役で固定)")]
    public bool useDebugRole;
    public Role debugRole;
    #endregion

    // member values
    #region State
    public Role currentRole;                                // 今回の当選役

    private int[] stopIndex = new int[3];                   // 各リールの止まる位置
    private bool[] decided = new bool[3];                   // 各リールを止める操作が済んだか
    private bool waitJudge;                                 // 全リールが止まるのを待っているか
    private bool freeNextGame;
    #endregion

    // (ex) get,set
    #region Properties
    //<summary>戦闘側が受け取るイベント(1ゲームの結果を送る)</summary>
    public static event Action<PlayerCommandType> OnHit;

    public bool IsFreeNextGame
    {
        get { return freeNextGame;}
    }
    #endregion

    // default method
    #region Unity Lifecycle
    private void Update()
    {
        UpdateBetLight();

        if (!waitJudge)
        {
            return;
        }

        foreach (var r in reels)
        {
            if (r.IsSpinning)
            {
                return;
            }
        }

        waitJudge = false;
        SetLight(leverLight, false);
        Judge();
        bonus.OnGameEnd();
    }
    #endregion

    #region Public Methods
    //レバー:リールを回し始める
    public void StartAll()
    {
        foreach (var r in reels)
        {
            if (r.IsSpinning)
            {
                return;
            }
        }

        //バトルの動作中は、レバーを押せない
        if (!CanPressByBattleState())
        {
            Debug.Log("今はレバーを押せない");
            return;
        }

        //BETしていなければ始めない
        bool useFree = freeNextGame;

        if (!useFree && coinManager != null && !coinManager)
        {
            Debug.Log("先にBETしてください");
            return;
        }

        freeNextGame = false;

        if (useFree)
        {
            Debug.Log("リプレイ:BETなしで回します");
        }

        if (coinManager != null)
        {
            coinManager.ApplyBet();
        }

        //CZ・ATの最中なら、1ゲーム消化する(今のゲームの状態は、先に控えておく)
        BonusMode mode = bonus.Mode;

        if (mode != BonusMode.None)
        {
            bonus.ConsumeModeGame();
        }

        //当選役を決める
        if (useDebugRole)
        {
            currentRole = debugRole;
        }
        else
        {
            currentRole = lottery.Draw(setting, mode);
        }

        Debug.Log("当選役：" + currentRole + "(" + mode + ")");

        bonus.OnRoleDrawn(currentRole);

        for (int i = 0; i < 3; i++)
        {
            decided[i] = false;
        }

        foreach (var r in reels)
        {
            r.StartSpin();
        }

        waitJudge = reels[0].IsSpinning;

        //回り始めてレバーを倒した画像にして、ストップボタンを光らせる
        SetLight(leverLight, true);
        UpdateStopLights();
    }

    public void StopLeft()
    {
        StopReel(0);
    }

    public void StopCenter()
    {
        StopReel(1);
    }

    public void StopRight()
    {
        StopReel(2);
    }
    #endregion

    #region Private Methods
    //---------------- ストップ ----------------

    //指定したリールを止める(0=左, 1=中, 2=右)
    private void StopReel(int i)
    {
        //回っていない、または止まりに行っている最中は受け付けない
        if (!reels[i].IsSpinning || reels[i].IsStopping)
        {
            return;
        }

        //左から順に押していなければ、受け付けない
        for (int j = 0; j < i; j++)
        {
            if (!decided[j])
            {
                return;
            }
        }

        int press = reels[i].PressIndex();
        int best = solver.ChooseSlip(reels, i, press, currentRole, bonus, stopIndex, decided);

        decided[i] = true;
        stopIndex[i] = best;
        reels[i].RequestStop(best);
        coinManager.ApplyBet();

        //押したボタンの光を消して、次に押せるボタンを光らせる
        UpdateStopLights();
    }

    //---------------- ボタンの光 ----------------

    //バトルの状態から見て、レバーを押せるか
    private bool CanPressByBattleState()
    {
        if (ignoreBattleState)
        {
            return true;
        }

        bool battling =
            BattleStateObserver.PlayerBattleState == CharacterBattleState.ACTION ||
            BattleStateObserver.EnemyBattleState == CharacterBattleState.ACTION;

        return !battling;
    }

    //BETできる状態なら、BETボタンを光らせる
    private void UpdateBetLight()
    {
        if (betLight == null || coinManager == null)
        {
            return;
        }

        //まだBETしていない状態か
        bool canBet = !coinManager.IsUsed;

        //ゲーム中はBETできない
        if (waitJudge)
        {
            canBet = false;
        }

        foreach (var r in reels)
        {
            if(r.IsSpinning)
            {
                canBet = false;
                break;
            }
        }

        if(betLight.IsGlowing != canBet)
        {
            betLight.SetGlow(canBet);
        }
    }

    //レバーを今押せるか調べて、押せるなら光らせる
    private void UpdateLeverLight()
    {
        if (leverLight == null)
        {
            return;
        }

        bool canStart = !waitJudge && CanPressByBattleState();

        //BETしていなければ押せない
        if (coinManager != null && !coinManager.IsUsed)
        {
            canStart = false;
        }

        //リールが回っている間は押せない
        foreach (var r in reels)
        {
            if (r.IsSpinning)
            {
                canStart = false;
                break;
            }
        }

        //表示が変わるときだけ切り替える
        if (leverLight.IsGlowing != canStart)
        {
            leverLight.SetGlow(canStart);
        }
    }

    //ストップボタンの光を、今の状態にそろえる
    private void UpdateStopLights()
    {
        if (stopLight == null)
        {
            return;
        }

        for (int i = 0; i < stopLight.Length; i++)
        {
            bool lit = false;

            //ゲーム中で、まだ止めていないリールだけが、光る対象
            if (waitJudge && i < decided.Length && !decided[i])
            {
                if (glowAllStopButtons)
                {
                    lit = true;
                }
                else
                {
                    //左から順に押すので、次に押すボタンだけ光らせる
                    bool allBeforeDecided = true;

                    for (int j = 0; j < i; j++)
                    {
                        if (!decided[j])
                        {
                            allBeforeDecided = false;
                            break;
                        }
                    }

                    lit = allBeforeDecided;
                }
            }

            SetLight(stopLight[i], lit);
        }
    }

    //ボタンの光を切り替える(未設定なら何もしない)
    private void SetLight(ButtonLight light, bool glow)
    {
        if (light != null)
        {
            light.SetGlow(glow);
        }
    }

    //---------------- 入賞判定 ----------------

    //全リールが止まったあとの入賞判定
    private void Judge()
    {
        Symbol[][] patterns;
        bool hasTarget = SlotRules.TryGetPatterns(currentRole, out patterns);
        bool hit = false;
        bool bonusAligned = false;

        foreach (var line in SlotRules.Lines)
        {
            Symbol a = reels[0].GetSymbol(line[0]);
            Symbol b = reels[1].GetSymbol(line[1]);
            Symbol c = reels[2].GetSymbol(line[2]);

            if (!SlotRules.IsWinningTriple(a, b, c))
            {
                continue;
            }

            Debug.Log("入賞: " + a + " " + b + " " + c + "  (当選役: " + currentRole + ")");

            if (hasTarget && SlotRules.MatchAny(patterns, a, b, c))
            {
                hit = true;
            }

            if (bonus.TryAlign(a, b, c))
            {
                bonusAligned = true;
            }

            bonus.TryAlignAttack(a, b, c);
        }

        if (hasTarget && !hit)
        {
            Debug.Log("取りこぼし: " + currentRole);
        }

        //リプレイが入賞したら、次のゲームはBET不要
        if(hit && (currentRole == Role.REPLAY))
        {
            freeNextGame = true;
            Debug.Log("リプレイで入賞：次のゲームはBET不要");
        }

        //プレミアリプレイが揃ったら、赤・金のランプを確率で点ける
        if (hit && currentRole == Role.PREMIUM_REPLAY)
        {
            bonus.OnPremiumReplay();
        }

        //HEAL は左リールに図柄が見えるか
        bool healHit = false;

        for (int row = 0; row < 3; row++)
        {
            if (reels[0].GetSymbol(row) == SlotRules.HealSymbol)
            {
                healHit = true;
                break;
            }
        }

        //戦闘側へ送る(1ゲームに1回、結果を送る)
        if (hasTarget && hit)
        {
            Fire(SlotRules.ToCommand(currentRole));
        }
        else if (currentRole == Role.HEAL && healHit)
        {
            Fire(PlayerCommandType.HEAL);
        }
        else
        {
            Fire(PlayerCommandType.NONE);
        }

        if (bonusAligned)
        {
            Fire(PlayerCommandType.BONUS);
        }
    }

    //戦闘側へ結果を送る
    private void Fire(PlayerCommandType command)
    {
        Debug.Log("OnHit: " + command);
        OnHit?.Invoke(command);
    }

    //---------------- 引き込めるかの確認 ----------------

    //各図柄を、何%引き込めるかをログに出す
    [ContextMenu("Check Reach")]
    private void CheckReach()
    {
        Symbol[] targets =
        {
            Symbol.Light_Attack, Symbol.Heavy_Attack, Symbol.Replay, Symbol.Heal,
            Symbol.Bar, Symbol.Seven, Symbol.Coin, Symbol.Big_Coin
        };

        for (int r = 0; r < reels.Length; r++)
        {
            int n = reels[r].N;
            string msg = "リール" + (r + 1) + "  ";

            foreach (Symbol t in targets)
            {
                int ok = 0;

                for (int p = 0; p < n; p++)
                {
                    if (solver.CanReach(reels[r], p, t))
                    {
                        ok++;
                    }
                }

                msg += t + " " + (100 * ok / n) + "%  ";
            }

            Debug.Log(msg);
        }
    }
    #endregion
}