using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// バトルステータスUI
/// </summary>
public class BattleStateUI : MonoBehaviour
{
    // setting values: (ex)[SerializeField]
    #region Config
    [Header("Components")]
    [SerializeField] private RectTransform rectTransform; // UIのトランスフォーム
    [SerializeField] private Image stateUI;
    [SerializeField] private BattleEvent battleEvent;

    [Header("Sprites")]
    [SerializeField] private Sprite battleStart; // バトル開始スプライト
    [SerializeField] private Sprite playerTurn; // プレイヤーターンスプライト
    [SerializeField] private Sprite enemyTurn; // 敵ターンスプライト

    [Header("Settings")]
    [SerializeField] private Vector3 movementStartingPosition = new Vector3(0, 380, 0); // 開始座標
    [SerializeField] private Vector3 stopPosition = new Vector3(-350, 380,0); // 停止座標
    [SerializeField] private float startAlpha = 0f; // 演出開始時のα値
    [SerializeField] private float duration = 0.5f;
    #endregion

    // member values
    #region State
    private float elapsed;
    private float alpha = 0f;
    private bool isStop = false; // 停止フラグ
    #endregion

    // (ex) get,set
    #region Properties
    #endregion

    // default method
    #region Unity Lifecycle

    private void OnEnable()
    {
        battleEvent.OnShowState += OnEnterState;
    }

    private void OnDisable()
    {
        battleEvent.OnShowState -= OnEnterState;
    }

    private void Awake()
    {
        OnEnterState(BattleState.IDLE);
    }

    private void Start()
    {
        
    }

    private void Update()
    {
        ApplyEffect();
    }
    #endregion

    #region Public Methods
    /// @brief 各状態に入った際の処理を行います
    public void OnEnterState(BattleState state)
    {

        switch (state)
        {
            case BattleState.IDLE:
                stateUI.sprite = null;
                isStop = true;
                alpha = startAlpha;
                stateUI.color = new Color(1f, 1f, 1f, alpha);
                break;
            case BattleState.START:
                SetMovementEffect(battleStart);
                break;
            case BattleState.PLAYER_ACTION:
                SetMovementEffect(playerTurn);
                break;
            case BattleState.ENEMY_ACTION:
                SetMovementEffect(enemyTurn);
                break;
        }
    }
    #endregion

    #region Private Methods


    /// @brief 演出の設定をします
    private void SetMovementEffect(Sprite sprite)
    {
        isStop = false;
        elapsed = 0f;
        stateUI.sprite = sprite;
        rectTransform.anchoredPosition = movementStartingPosition;
        stateUI.color = new Color(1f, 1f, 1f, 0f);
    }
    /// @brief 演出を反映します
    private void ApplyEffect()
    {
        if (isStop) return;

        elapsed += Time.unscaledDeltaTime;
        float t = Mathf.Clamp01(elapsed / duration);
        float eased = 1f - (1f - t) * (1f - t); // 終わりに向けて減速

        rectTransform.anchoredPosition = Vector2.Lerp(movementStartingPosition, stopPosition, eased);
        stateUI.color = new Color(1f, 1f, 1f, t);

        if (t >= 1f) isStop = true;
    }
    #endregion
}
