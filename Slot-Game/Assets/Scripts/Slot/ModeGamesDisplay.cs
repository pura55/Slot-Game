using UnityEngine;
using TMPro;

/// <summary>
/// CZ・ATの残りゲーム数を画面に出す
/// </summary>
public class ModeGamesDisplay : MonoBehaviour
{
    // setting values: (ex)[SerializeField]
    #region Config
    [Header("つなぐもの")]
    [SerializeField] private BonusManager bonus;
    [SerializeField] private TMP_Text text;             // 残りゲーム数を出す文字
    [SerializeField] private GameObject root;           // CZ・AT中だけ出す(空なら、文字だけ消す)

    [Header("表示")]
    [SerializeField] private string chanceLabel = "CT"; // チャンスタイムの名前
    [SerializeField] private string attackLabel = "AT"; // アタックタイムの名前
    #endregion

    // default method
    #region Unity Lifecycle
    private void Update()
    {
        if (bonus == null || text == null)
        {
            return;
        }

        BonusMode mode = bonus.ActiveMode;

        // 通常のときは、出さない
        if (mode == BonusMode.None)
        {
            SetVisible(false);
            return;
        }

        string label = mode == BonusMode.AttackTime ? attackLabel : chanceLabel;
        text.text = label + " あと" + bonus.GamesLeft + "G";
        SetVisible(true);
    }
    #endregion

    #region Private Methods
    /// <summary>
    /// 表示を出す/消す
    /// </summary>
    private void SetVisible(bool visible)
    {
        if (root != null)
        {
            root.SetActive(visible);
        }
        else
        {
            text.enabled = visible;
        }
    }
    #endregion
}