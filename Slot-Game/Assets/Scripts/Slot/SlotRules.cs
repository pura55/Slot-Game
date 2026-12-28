using UnityEngine;

/// <summary>
/// SlotRules
/// 
/// スロットの決まり(ライン・役の並び)をまとめたスクリプト
/// </summary>
public static class SlotRules
{
    // setting values: (ex)[SerializeField]
    #region Config
    // 見る5ライン
    public static readonly int[][] Lines =
    {
        new int[] { 1, 1, 1 },                          // 中段
        new int[] { 0, 1, 2 },                          // ななめ下がり
        new int[] { 2, 1, 0 },                          // ななめ上がり
        new int[] { 0, 0, 0 },                          // 上段
        new int[] { 2, 2, 2 }                           // 下段
    };

    public static readonly Symbol HealSymbol = Symbol.Heal;  // HEAL(左リール)の図柄
    #endregion

    #region Public Methods
    public static bool TryGetTarget(Role role, out Symbol target)
    {
        switch (role)
        {
            case Role.COIN:
                target = Symbol.Coin;
                return true;
            case Role.BIG_COIN:
                target = Symbol.Big_Coin;
                return true;
            case Role.LIGHT_ATTACK:
                target = Symbol.Light_Attack;
                return true;
            case Role.HEAVY_ATTACK:
                target = Symbol.Heavy_Attack;
                return true;
            case Role.REPLAY:
                target = Symbol.Replay;
                return true;
        }

        target = Symbol.Bar;
        return false;
    }

    public static bool IsWinningTriple(Symbol a, Symbol b, Symbol c)
    {
        if (a == b && b == c)
        {
            return true;
        }

        if (a == Symbol.Seven && b == Symbol.Seven && c == Symbol.Bar)
        {
            return true;
        }

        // BAR 7 BAR / BAR BAR 7 も、入賞する並び
        if (a == Symbol.Bar && ((b == Symbol.Seven && c == Symbol.Bar) || (b == Symbol.Bar && c == Symbol.Seven)))
        {
            return true;
        }

        return false;
    }

    public static bool MatchBonus(Role bonus, Symbol a, Symbol b, Symbol c)
    {
        switch (bonus)
        {
            case Role.BIG_BONUS:
                return a == Symbol.Seven && b == Symbol.Seven && c == Symbol.Seven;
            case Role.BONUS:
                return a == Symbol.Seven && b == Symbol.Seven && c == Symbol.Bar;
        }
        return false;
    }

    public static bool TryGetBonusPattern(Role bonus, out Symbol[] pattern)
    {
        switch (bonus)
        {
            case Role.BIG_BONUS:
                pattern = new Symbol[] { Symbol.Seven, Symbol.Seven, Symbol.Seven };
                return true;
            case Role.BONUS:
                pattern = new Symbol[] { Symbol.Seven, Symbol.Seven, Symbol.Bar };
                return true;
        }

        pattern = null;
        return false;
    }

    public static bool IsBarBarBar(Symbol a, Symbol b, Symbol c)
    {
        return a == Symbol.Bar && b == Symbol.Bar && c == Symbol.Bar;
    }

    public static PlayerCommandType ToCommand(Role role)
    {
        switch (role)
        {
            case Role.LIGHT_ATTACK: return PlayerCommandType.LIGHT_ATTACK;
            case Role.HEAVY_ATTACK: return PlayerCommandType.HEAVY_ATTACK;
            case Role.REPLAY: 
            case Role.PREMIUM_REPLAY: return PlayerCommandType.ADDITIONAL_TURN;
            case Role.HEAL: return PlayerCommandType.HEAL;
            case Role.COIN:
            case Role.BIG_COIN: return PlayerCommandType.COIN;
            case Role.BONUS:
            case Role.BIG_BONUS: return PlayerCommandType.BONUS;
        }
        return PlayerCommandType.NONE;
    }

    public static int Mod(int a, int m)
    {
        return ((a % m) + m) % m;
    }

    // 役 → 揃える並び(左・中・右の順)。複数の並びがある役もある
    public static bool TryGetPatterns(Role role, out Symbol[][] patterns)
    {
        Symbol t;

        if (TryGetTarget(role, out t))
        {
            patterns = new Symbol[][] { new Symbol[] { t, t, t } };
            return true;
        }

        if (role == Role.PREMIUM_REPLAY)
        {
            patterns = new Symbol[][]
            {
            new Symbol[] { Symbol.Bar, Symbol.Seven, Symbol.Bar },
            new Symbol[] { Symbol.Bar, Symbol.Bar, Symbol.Seven }
            };
            return true;
        }

        patterns = null;
        return false;
    }

    // どれかの並びに、一致するか
    public static bool MatchAny(Symbol[][] patterns, Symbol a, Symbol b, Symbol c)
    {
        foreach (var p in patterns)
        {
            if (a == p[0] && b == p[1] && c == p[2])
            {
                return true;
            }
        }

        return false;
    }
    #endregion
}
