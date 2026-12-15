using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// class explanation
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
    [SerializeField] private Vector3 movementStartingPosition = new Vector3(0, 320, 0); // 開始座標
    [SerializeField] private Vector3 stopPosition = new Vector3(-390, 320,0); // 停止座標
    [SerializeField] private float startAlpha = 0f; // 演出開始時のα値
    [SerializeField] private float startSpeed = 500f; // 演出開始時のスピード
    [SerializeField] private float decelerateSpeed = 30f; // 減速スピード
    #endregion

    // member values
    #region State
    private Vector3 currentSpeed = new Vector3(); // 現在の速度
    private BattleState battleState = BattleState.IDLE;
    private Color changeAlphaRate = new Color (0f, 0f, 0f, 0.3f) ; // α値の変更速度
    private Color currentColor = new Color(1f, 1f, 1f, 0f);
    private bool isStop = false; // 停止フラグ
    #endregion

    // (ex) get,set
    #region Properties
    #endregion

    // default method
    #region Unity Lifecycle
    private void Awake()
    {
        SetState(BattleState.IDLE);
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
    /// @brief 状態設定を行います
    public void SetState(BattleState input)
    {
        battleState = (battleState, input) switch
        {
            (BattleState.IDLE, BattleState.START) => BattleState.START,
            (BattleState.START, BattleState.PLAYER_ACTION) => BattleState.PLAYER_ACTION,
            (BattleState.ENEMY_ACTION, BattleState.PLAYER_ACTION) => BattleState.PLAYER_ACTION,
            (BattleState.PLAYER_ACTION, BattleState.ENEMY_ACTION) =>BattleState.ENEMY_ACTION,
            (BattleState.PLAYER_ACTION, BattleState.IDLE) => BattleState.IDLE,
            (BattleState.ENEMY_ACTION, BattleState.IDLE) => BattleState.IDLE,
            _ => battleState
        };

        OnEnterState(battleState);
    }
    #endregion

    #region Private Methods
    /// @brief 各状態に入った際の処理を行います
    private void OnEnterState(BattleState state)
    {
        switch (state)
        {
            case BattleState.IDLE:
                stateUI.sprite = null;
                isStop = true;
                currentColor = new Color(1f, 1f, 1f, startAlpha);
                stateUI.color = currentColor;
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

    /// @brief 演出の設定をします
    private void SetMovementEffect(Sprite sprite)
    {
        isStop = false;
        currentColor = new Color(1f, 1f, 1f, startAlpha);
        stateUI.sprite = sprite;
        currentSpeed.y = startSpeed;
        rectTransform.position = movementStartingPosition;
    }

    /// @brief 演出を反映します
    private void ApplyEffect()
    {
        if(isStop)
        {
            return;
        }

        ChangeAlpha();

        if (rectTransform.position.y <= stopPosition.y)
        {
            isStop = true;
            return;
        }

        rectTransform.position -= currentSpeed * Time.deltaTime;


        if (currentSpeed.y > 0f)
        {
            currentSpeed.y -= decelerateSpeed * Time.deltaTime;
        }

    }

    /// @brief α値を変更します
    private void ChangeAlpha()
    {
        currentColor += changeAlphaRate * Time.deltaTime;

        if (currentColor.a >= 1f)
        {
            currentColor.a = 1f;
        }

        stateUI.color = currentColor;
    }
    #endregion
}
