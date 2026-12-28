using UnityEngine;
using UnityEngine.UI;
using System;

/// <summary>
/// Reelcontroller
/// 
/// リールをコントロールするスクリプト
/// </summary>
public class Reelcontroller : MonoBehaviour
{
    // setting values: (ex)[SerializeField]
    #region Config
    public RawImage image;                  // 回すリール
    public Symbol[] layout = new Symbol[24];
    public float speed = 1.3f;              // 1秒あたり何周

    public string layoutText;               // 並びを文字で貼り入れるための欄

    [SerializeField] private CoinManager coinManager;   // コインマネジャー
    #endregion

    // member values
    #region State
    private bool spinning;
    private bool stopping;                  // 停止位置へ滑っている途中
    private int targetIndex;                // 滑って止まる位置
    private float pos;                      // 0～1の現在位置
    #endregion

    // (ex) get,set
    #region Properties
    private Symbol[] Layout { get { return layout; } }          // このリールの図柄の並び

    public int N { get { return Layout.Length; } }              // コマ数(配列の長さから自動で決まる)
    public bool IsSpinning { get { return spinning; } }
    public bool IsStopping { get { return stopping; } }

    // 回転イベント
    public static event Action OnSpin;
    #endregion

    // default method
    #region Unity Lifecycle
    private void Start()
    {
        Apply();
    }

    private void Update()
    {
        if (!spinning)
        {
            return;
        }

        float delta = speed * Time.deltaTime;

        if (stopping)
        {
            float target = targetIndex / (float)N;
            float dist = Mathf.Repeat(target - pos, 1f);

            if (dist <= delta)
            {
                pos = target;
                spinning = false;
                stopping = false;
                Apply();
                return;
            }
        }

        pos = Mathf.Repeat(pos + delta, 1f);
        Apply();
    }
    #endregion

    #region Public Methods
    // リールを回します
    public void StartSpin()
    {
        // BETの確認は StopButton.StartAll で済んでいるので、ここでは行わない
        stopping = false;
        spinning = true;

        // 回転イベント開始
        OnSpin?.Invoke();
    }

    // ボタンを押した瞬間先にある、最初のコマの番号を返します
    public int PressIndex()
    {
        return Mod(Mathf.CeilToInt(pos * N), N);
    }

    // 指定したコマの位置まで回り続けてから止めます
    public void RequestStop(int index)
    {
        if (!spinning || stopping)
        {
            return;
        }

        targetIndex = index;
        stopping = true;
    }

    // index番目で止まったときの、段の図柄を返します
    public Symbol SymbolAt(int index, int row)
    {
        return Layout[Mod(N - 3 - index + row, N)];
    }

    // 現在の停止位置の図柄を返します
    public Symbol GetSymbol(int row)
    {
        int k = Mod(Mathf.RoundToInt(pos * N), N);
        return SymbolAt(k, row);
    }
    #endregion

    #region Private Methods
    private static int Mod(int a, int m)
    {
        return ((a % m) + m) % m;
    }

    // 画像の表示位置を反映します
    private void Apply()
    {
        var r = image.uvRect;
        r.y = pos;
        r.height = 3f / N;        // 窓に3コマ表示
        image.uvRect = r;
    }

    // 文字から並びを作ります(Inspector右上のメニューから実行)
    [ContextMenu("Fill Layout From Text")]
    private void FillLayoutFromText()
    {
        string[] names = layoutText.Split(new char[] { ' ', ',', '\n', '\r' }, System.StringSplitOptions.RemoveEmptyEntries);
        layout = new Symbol[names.Length];

        for (int i = 0; i < names.Length; i++)
        {
            layout[i] = (Symbol)System.Enum.Parse(typeof(Symbol), names[i]);
        }
#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }
    #endregion
}
