using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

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
    private Button betButton;                               // BETボタンの Button(自動で探す)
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
    private void Start()
    {
        // BETボタンの Button を、betLight の中(自分か子)から探す
        if (betLight != null)
        {
            betButton = betLight.GetComponentInChildren<Button>();
        }
    }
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

        if (!useFree && coinManager != null && !coinManager.IsUsed)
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

    //BETできる状態なら、BETボタンを光らせる(BETできない間は、クリックも受け付けない)
    private void UpdateBetLight()
    {
        if (coinManager == null)
        {
            return;
        }

        //BETを受け付けない状態か(無料ゲームの前・ゲーム中)
        bool locked = freeNextGame || waitJudge;

        foreach (var r in reels)
        {
            if (r.IsSpinning)
            {
                locked = true;
                break;
            }
        }

        //CoinManager にも伝える(ボタンでもキーでも、コインが引かれなくなる)
        coinManager.BetLocked = locked;

        //まだBETしていなくて、ロックされていないときだけ、BETできる
        bool canBet = !coinManager.IsUsed && !locked;

        if (betLight != null && betLight.IsGlowing != canBet)
        {
            betLight.SetGlow(canBet);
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
        Role forcedRole = Role.None;    //避けられずに揃った、当選していない小役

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
            else
            {
                //当選していない小役が揃った
                Role r = TripleToSmallRole(a, b, c);

                if (RoleRank(r) > RoleRank(forcedRole))
                {
                    forcedRole = r;
                }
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

        //効果を出す役を決める(当選役が揃ったか、避けられずに別の小役が揃ったか)
        Role effectRole = Role.None;

        if (hasTarget && hit)
        {
            effectRole = currentRole;
        }
        else if (forcedRole != Role.None)
        {
            effectRole = forcedRole;
            Debug.Log("避けられずに揃った: " + forcedRole + "(効果を出します)");
        }

        //コインが入賞したら枚数を増やす
        if (coinManager != null)
        {
            coinManager.PayOut(effectRole);
        }

        //リプレイが入賞したら、次のゲームはBET不要
        if (effectRole == Role.REPLAY || effectRole == Role.PREMIUM_REPLAY)
        {
            freeNextGame = true;
            Debug.Log("リプレイ入賞:次のゲームはBET不要");
        }

        //プレミアリプレイが揃ったら、赤・金のランプを確率でつける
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
        if (effectRole != Role.None)
        {
            Fire(SlotRules.ToCommand(effectRole));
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

    //3つ同じ小役の図柄なら、その役を返す(それ以外は None)
    private Role TripleToSmallRole(Symbol a, Symbol b, Symbol c)
    {
        if (a != b || b != c)
        {
            return Role.None;
        }

        switch (a)
        {
            case Symbol.Coin: return Role.COIN;
            case Symbol.Big_Coin: return Role.BIG_COIN;
            case Symbol.Light_Attack: return Role.LIGHT_ATTACK;
            case Symbol.Heavy_Attack: return Role.HEAVY_ATTACK;
            case Symbol.Replay: return Role.REPLAY;
        }

        return Role.None;
    }

    //複数の役が同時に揃ったとき、どれの効果を出すかの強さ(大きいほうを優先)
    private int RoleRank(Role role)
    {
        switch (role)
        {
            case Role.REPLAY: return 1;
            case Role.COIN: return 2;
            case Role.BIG_COIN: return 3;
            case Role.LIGHT_ATTACK: return 4;
            case Role.HEAVY_ATTACK: return 5;
        }

        return 0;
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

    //全部の止め方を試して、当選していない役が、避けられずに揃う回数を数える
    [ContextMenu("Check Kickout")]
    private void CheckKickout()
    {
        Role[] roles =
        {
            Role.None, Role.COIN, Role.BIG_COIN, Role.LIGHT_ATTACK,
            Role.HEAVY_ATTACK, Role.REPLAY, Role.HEAL, Role.PREMIUM_REPLAY
        };

        int n0 = reels[0].N;
        int n1 = reels[1].N;
        int n2 = reels[2].N;
        int total = n0 * n1 * n2;

        foreach (Role role in roles)
        {
            int bad = 0;
            Dictionary<string, int> kinds = new Dictionary<string, int>();
            Symbol[][] patterns;
            bool hasPatterns = SlotRules.TryGetPatterns(role, out patterns);

            for (int p0 = 0; p0 < n0; p0++)
            {
                for (int p1 = 0; p1 < n1; p1++)
                {
                    for (int p2 = 0; p2 < n2; p2++)
                    {
                        int[] press = { p0, p1, p2 };
                        int[] stop = new int[3];
                        bool[] dec = new bool[3];

                        //左から順に、実際のストップと同じ手順で止める
                        for (int r = 0; r < 3; r++)
                        {
                            stop[r] = solver.ChooseSlip(reels, r, press[r], role, bonus, stop, dec);
                            dec[r] = true;
                        }

                        bool found = false;

                        foreach (var line in SlotRules.Lines)
                        {
                            Symbol a = reels[0].SymbolAt(stop[0], line[0]);
                            Symbol b = reels[1].SymbolAt(stop[1], line[1]);
                            Symbol c = reels[2].SymbolAt(stop[2], line[2]);

                            if (!SlotRules.IsWinningTriple(a, b, c))
                            {
                                continue;
                            }

                            //当選役の並びなら、避けなくてよい
                            if (hasPatterns && SlotRules.MatchAny(patterns, a, b, c))
                            {
                                continue;
                            }

                            if (bonus.IsAllowedTriple(a, b, c))
                            {
                                continue;
                            }

                            found = true;
                            string key = a + " " + b + " " + c;

                            if (kinds.ContainsKey(key))
                            {
                                kinds[key]++;
                            }
                            else
                            {
                                kinds[key] = 1;
                            }
                        }

                        if (found)
                        {
                            bad++;
                        }
                    }
                }
            }

            string detail = "";

            foreach (var kv in kinds)
            {
                detail += "  [" + kv.Key + " ×" + kv.Value + "]";
            }

            Debug.Log("当選役 " + role + ": 避けられずに別の役が揃う " + bad + " / " + total
                      + " (" + (100f * bad / total).ToString("F1") + "%)" + detail);
        }
    }

    #endregion
}