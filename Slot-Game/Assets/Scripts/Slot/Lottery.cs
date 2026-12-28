using UnityEngine;

/// <summary>
/// Lottery
/// 
/// 内部抽選をするスクリプト
/// </summary>
public class Lottery : MonoBehaviour
{
    // setting values: (ex)[SerializeField]
    #region Config
    [Header("確率データ")]
    [SerializeField] private SlotProbabilityDataAccessor dataAccessor;      // 通常
    [SerializeField] private SlotProbabilityDataAccessor czDataAccessor;    // CZ
    [SerializeField] private SlotProbabilityDataAccessor atDataAccessor;    // AT

    [Header("テスト用")]
    [Range(1, 6)][SerializeField] private int testSetting = 1;
    [SerializeField] private BonusMode testMode = BonusMode.None;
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
    // 乱数を1回だけ引いて、当選役を決めます
    public Role Draw(int settingNumber, BonusMode mode)
    {
        return Pick(LoadRates(settingNumber, mode));
    }
    #endregion

    #region Private Methods
    // 状態に合うデータを選びます(まだ設定されていなければ、通常のデータを使う)
    private SlotProbabilityDataAccessor GetAccessor(BonusMode mode)
    {
        if (mode == BonusMode.ChanceZone && czDataAccessor != null)
        {
            return czDataAccessor;
        }

        if (mode == BonusMode.AttackTime && atDataAccessor != null)
        {
            return atDataAccessor;
        }

        return dataAccessor;
    }

    // 役の確率を1つ取ります
    private float GetRate(SlotProbabilityDataAccessor accessor, Role role, int settingNumber)
    {
        string key = role.ToString();
        float probability_1, probability_2, probability_3, probability_4, probability_5, probability_6;

        if (accessor.TryGetProbability(key, out probability_1, out probability_2, out probability_3, out probability_4, out probability_5, out probability_6))
        {
            switch (settingNumber)
            {
                case 1: return probability_1;
                case 2: return probability_2;
                case 3: return probability_3;
                case 4: return probability_4;
                case 5: return probability_5;
                case 6: return probability_6;
            }

            return probability_1;
        }

        Debug.LogWarning("確率データが見つかりません: " + key);
        return 0f;
    }

    // 全役の確率を1回だけ取ります(順番は Role の並びと同じ)
    private float[] LoadRates(int settingNumber, BonusMode mode)
    {
        SlotProbabilityDataAccessor accessor = GetAccessor(mode);

        Role[] roles = (Role[])System.Enum.GetValues(typeof(Role));
        float[] rates = new float[roles.Length];

        for (int i = 0; i < roles.Length; i++)
        {
            if (roles[i] == Role.None)
            {
                rates[i] = 0f;
            }
            else
            {
                rates[i] = GetRate(accessor, roles[i], settingNumber);
            }
        }

        return rates;
    }

    // 取っておいた確率で、乱数を1回引いて役を決めます
    private Role Pick(float[] rates)
    {
        Role[] roles = (Role[])System.Enum.GetValues(typeof(Role));
        float r = Random.value;

        for (int i = 0; i < roles.Length; i++)
        {
            if (roles[i] == Role.None)
            {
                continue;
            }

            if (r < rates[i])
            {
                return roles[i];
            }

            r -= rates[i];
        }

        return Role.None;
    }

    // 確率テストを行います(Inspector右上のメニューから実行)
    [ContextMenu("Test Lottery")]
    private void TestLottery()
    {
        float[] rates = LoadRates(testSetting, testMode);    // 問い合わせはここで1回だけ

        int n = 100000;
        Role[] roles = (Role[])System.Enum.GetValues(typeof(Role));
        int[] count = new int[roles.Length];

        for (int i = 0; i < n; i++)
        {
            count[(int)Pick(rates)]++;
        }

        string msg = "設定" + testSetting + " " + testMode + " ";

        for (int i = 0; i < roles.Length; i++)
        {
            if (count[i] > 0)
            {
                msg += roles[i] + " 1/" + ((float)n / count[i]).ToString("F1") + "  ";
            }
            else
            {
                msg += roles[i] + " 1/-  ";
            }
        }

        Debug.Log(msg);
    }
    #endregion
}
