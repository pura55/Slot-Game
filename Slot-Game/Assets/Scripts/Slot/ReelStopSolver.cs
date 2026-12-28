using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ReelStopSolver
/// 
/// ストップを押したとき、どこで止めるかを決めるスクリプト
/// </summary>
public class ReelStopSolver : MonoBehaviour
{
    // setting values: (ex)[SerializeField]
    #region Config
    public int maxSlip = 4;         // 小役を引き込める最大コマ数
    public int CTMaxSlip = 2;       // ボーナス(777・77BAR)を引き込める最大コマ数(小さいほど目押しが必要)
    public int ATMaxSlip = 2;       // AT(BAR BAR BAR)を引き込める最大コマ数(AT待ちのとき。小さいほど目押しが必要)
    #endregion

    // member values
    #region State
    #endregion

    // (ex) get,set
    #region Properties
    #endregion

    // default method
    #region Unity Lifecycle
    #endregion

    #region Public Methods
    // 押した位置から0～maxSlipコマ滑らせて、いちばん点数が高い位置を選びます
    public int ChooseSlip(Reelcontroller[] reels, int reel, int press, Role currentRole,
                          BonusManager bonus, int[] stopIndex, bool[] decided)
    {
        int n = reels[reel].N;
        int bestIndex = press;
        int bestScore = int.MinValue;

        for (int d = 0; d <= maxSlip; d++)
        {
            int idx = SlotRules.Mod(press + d, n);
            bool bonusPull = d <= CTMaxSlip;     // この滑り量なら、ボーナスを引き込んでよいか
            bool attackPull = d <= ATMaxSlip;   // この滑り量なら、BAR BAR BAR を引き込んでよいか
            int score = Evaluate(reels, reel, idx, currentRole, bonus, stopIndex, decided, bonusPull, attackPull);

            // 同点なら、滑りが少ないほうを残す
            if (score > bestScore)
            {
                bestScore = score;
                bestIndex = idx;
            }
        }

        return bestIndex;
    }

    // 押した位置から、その図柄が見えるまで滑れるかを返します
    public bool CanReach(Reelcontroller reel, int press, Symbol t)
    {
        for (int d = 0; d <= maxSlip; d++)
        {
            for (int row = 0; row < 3; row++)
            {
                if (reel.SymbolAt(SlotRules.Mod(press + d, reel.N), row) == t)
                {
                    return true;
                }
            }
        }

        return false;
    }
    #endregion

    #region Private Methods
    // reel番目をidxで止めたときの点数を返します
    private int Evaluate(Reelcontroller[] reels, int reel, int idx, Role currentRole,
                 BonusManager bonus, int[] stopIndex, bool[] decided,
                 bool bonusPull, bool attackPull)
    {
        int[] cur = (int[])stopIndex.Clone();
        bool[] st = (bool[])decided.Clone();
        cur[reel] = idx;
        st[reel] = true;

        // 引き込みたい並びを集める
        Symbol[][] rolePatterns;
        bool hasTarget = SlotRules.TryGetPatterns(currentRole, out rolePatterns);
        List<Symbol[]> pullList = new List<Symbol[]>();

        if (hasTarget)
        {
            // 小役(プレミアリプレイも含む)が当選しているゲームは、その並びだけを引き込む
            pullList.AddRange(rolePatterns);
        }
        else
        {
            // 当選役がないゲームだけ、ボーナスとATを引き込む
            Symbol[] bonusPattern;

            if (bonusPull && SlotRules.TryGetBonusPattern(bonus.bonusFlag, out bonusPattern))
            {
                pullList.Add(bonusPattern);
            }

            if (attackPull && bonus.attackFlag)
            {
                pullList.Add(new Symbol[] { Symbol.Bar, Symbol.Bar, Symbol.Bar });
            }
        }

        Symbol[][] pullPatterns = pullList.ToArray();
        int score = 0;

        foreach (var line in SlotRules.Lines)
        {
            Symbol[] s = new Symbol[3];
            bool allStopped = true;
            bool[] alive = new bool[pullPatterns.Length];   // その並びが、まだ揃う可能性があるか

            for (int k = 0; k < alive.Length; k++)
            {
                alive[k] = true;
            }

            for (int r = 0; r < 3; r++)
            {
                if (!st[r])
                {
                    allStopped = false;
                    continue;
                }

                s[r] = reels[r].SymbolAt(cur[r], line[r]);

                for (int k = 0; k < alive.Length; k++)
                {
                    if (s[r] != pullPatterns[k][r])
                    {
                        alive[k] = false;
                    }
                }
            }

            for (int k = 0; k < alive.Length; k++)
            {
                if (alive[k])
                {
                    score += 1;
                }
            }

            // 3つ止まって、入賞する並びができた
            if (allStopped && SlotRules.IsWinningTriple(s[0], s[1], s[2]))
            {
                if (IsAllowed(currentRole, bonus, s[0], s[1], s[2]))
                {
                    if (SlotRules.MatchAny(pullPatterns, s[0], s[1], s[2]))
                    {
                        score += 100;       // 引き込みたい並びが揃う
                    }
                }
                else
                {
                    score -= 1000;          // 当選していない役が揃う → 蹴飛ばす
                }
            }
        }

        // HEAL は左リールに図柄が見えるか
        if (reel == 0)
        {
            bool visible = false;

            for (int row = 0; row < 3; row++)
            {
                if (reels[0].SymbolAt(idx, row) == SlotRules.HealSymbol)
                {
                    visible = true;
                }
            }

            if (currentRole == Role.HEAL)
            {
                if (visible)
                {
                    score += 500;
                }
            }
            else
            {
                if (visible)
                {
                    score -= 500;           // 当選していないのに出る → 蹴飛ばす
                }
            }
        }

        return score;
    }

    // 今、揃ってよい並びかを返します
    private bool IsAllowed(Role currentRole, BonusManager bonus, Symbol a, Symbol b, Symbol c)
    {
        Symbol[][] patterns;

        if (SlotRules.TryGetPatterns(currentRole, out patterns))
        {
            if (SlotRules.MatchAny(patterns, a, b, c))
            {
                return true;
            }
        }

        return bonus.IsAllowedTriple(a, b, c);
    }
    #endregion
}
