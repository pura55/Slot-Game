using UnityEngine;
using System.Collections;

/// <summary>
/// class explanation
/// </summary>
public class Knockback : MonoBehaviour
{
    // setting values: (ex)[SerializeField]
    #region Config
    [Header("Settings")]
    [SerializeField] private float targetAt = 0.1f; // 目標への時間
    [SerializeField] private float returnAt = 0.1f; // 復帰への時間
    [SerializeField] private Vector3 distanceOffset = new Vector3(1f, 0f, 0f);
    [SerializeField] private bool isKnockRight = false; // ノックする方向のフラグ


    [Header("Event")]
    [SerializeField] private BattleEvent battleEvent; // イベント
    #endregion

    // member values
    #region State
    private Vector3 battlePosition = Vector3.zero;
    #endregion

    // (ex) get,set
    #region Properties
    public bool IsMovement { get; private set; } // 移動処理最中かどうかのフラグ
    #endregion

    // default method
    #region Unity Lifecycle
    private void OnEnable()
    {
        battleEvent.OnStartBattle += SetBattlePosition;
    }

    private void OnDisable()
    {
        battleEvent.OnStartBattle -= SetBattlePosition;
    }

    private void Awake()
    {
        IsMovement = false;
    }
    #endregion

    #region Public Methods
    /// @brief ノックバックを開始します
    public void StartKnockback()
    {
        IsMovement = true;
        StartCoroutine(Move());
    }

    /// @brief バトル時の座標登録を行います
    public void SetBattlePosition()
    {
        battlePosition = transform.position;
    }
    #endregion

    #region Private Methods
    /// @brief 移動処理を行います
    IEnumerator Move()
    {
        // 移動処理の設定
        float knockPower = 0f;
        Vector3 target;
        if (isKnockRight)
        {
            target = battlePosition + distanceOffset;
        }
        else
        {
            target = battlePosition - distanceOffset; 
        }

        // 後退処理
        for (float t = 0f; t < targetAt; t += Time.deltaTime)
        {
            float progressRate = t / targetAt;
            knockPower = 1f - (1f - progressRate) * (1f - progressRate);
            transform.position = Vector3.Lerp(battlePosition, target, knockPower);

            yield return null;
        }

        transform.position = target;

        // 復帰処理
        for (float t = 0f; t < returnAt; t += Time.deltaTime)
        {
            float progressRate = t / returnAt;
            transform.position = Vector3.Lerp(target, battlePosition, progressRate);
            yield return null;
        }
        transform.position = battlePosition;
        IsMovement = false;
    }
    #endregion
}
