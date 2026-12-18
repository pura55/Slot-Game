using UnityEngine;

/// <summary>
/// 敵の討伐数を見て、n体倒したらスロットを赤く光らせる(AT待ちにする)
/// </summary>
public class AttackFlagTrigger : MonoBehaviour
{
    // setting values: (ex)[SerializeField]
    #region Config
    [Header("つなぐもの")]
    [SerializeField] private EnemyKillTracker killTracker; // チームの討伐数を持つデータ
    [SerializeField] private BonusManager bonus;

    [Header("設定(企画が調整する値)")]
    [Min(1)]
    [SerializeField] private int killsForAttack = 3;       // 何体倒したら赤く光るか(n)
    #endregion

    // member values
    #region State
    private int killCounter;   // このスクリプトが数えている討伐数
    private int lastSeen;      // 前回見たときの討伐数
    #endregion

    // (ex) get,set
    #region Properties
    /// <summary>赤く光るまでの残り討伐数</summary>
    public int Remaining
    {
        get { return Mathf.Max(0, killsForAttack - killCounter); }
    }
    #endregion

    // default method
    #region Unity Lifecycle
    private void Start()
    {
        // 開始時点の討伐数を基準にする(過去の分は数えない)
        if (killTracker != null)
        {
            lastSeen = killTracker.KillCount;
        }
    }

    private void Update()
    {
        if (killTracker == null || bonus == null)
        {
            return;
        }

        // 前回から増えた討伐数を求める
        int now = killTracker.KillCount;
        int delta = now - lastSeen;

        // 他でリセットされた(減った)ときは、今の数を新しく数え始める
        if (delta < 0)
        {
            delta = now;
        }

        lastSeen = now;

        if (delta == 0)
        {
            return;
        }

        // すでに赤く光っている間と、AT中は、数えない
        if (bonus.attackFlag || bonus.Mode == BonusMode.AttackTime)
        {
            killCounter = 0;
            return;
        }

        killCounter += delta;

        // n体倒したら、赤く光らせる
        if (killCounter >= killsForAttack)
        {
            killCounter = 0;
            bonus.SetAttackFlag();
            Debug.Log("敵を" + killsForAttack + "体倒した:スロットが赤く光る(AT待ち)");
        }
    }
    #endregion
}
