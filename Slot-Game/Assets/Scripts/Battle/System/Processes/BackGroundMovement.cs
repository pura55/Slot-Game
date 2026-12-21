using UnityEngine;

/// <summary>
/// ステージムーブメント
/// 
/// ステージの移動処理を行います
/// </summary>
public class BackGroundMovement : MonoBehaviour
{
    #region Config 
    [SerializeField] private float speedRatio = 1f; // 速度倍率

    [Header("Event")]
    [SerializeField] private BattleEvent battleEvent; // イベント
    #endregion

    #region
    private const float stopMovement = 0f; // 移動停止
    private float currentVelocity = 0f; // 現在の速度
    private Vector3 firstPosition = new Vector3();
    private float moveSpeed = 1.0f; // 移動速度
    #endregion

    private void OnEnable()
    {
        StageMovementObserver.OnMove += SetMove;
        StageMovementObserver.OnStop += SetStop;

        battleEvent.OnStageReset += SetFirstPosition;
    }

    private void OnDisable()
    {
        StageMovementObserver.OnMove -= SetMove;
        StageMovementObserver.OnStop -= SetStop;

        battleEvent.OnStageReset -= SetFirstPosition;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        firstPosition = transform.position;
        moveSpeed *= speedRatio;
    }

    // Update is called once per frame
    void Update()
    {
        ApplyChange();
    }

    /// @brief スピードを設定します
    private void SetSpeed(PlayerState state)
    {
        switch (state)
        {
            case PlayerState.MOVE:
                currentVelocity = moveSpeed;
                break;
            case PlayerState.BATTLE:
                currentVelocity = stopMovement;
                break;
            default:
                currentVelocity = stopMovement;
                break;
        }
    }

    /// @brief 移動状態に設定します
    private void SetMove()
    {
        SetSpeed(PlayerState.MOVE);
    }

    /// @brief 停止状態に設定します
    private void SetStop()
    {
        SetSpeed(PlayerState.BATTLE);
    }

    /// @brief 処理を反映します
    private void ApplyChange()
    {
        Vector3 amount = new Vector3(currentVelocity * Time.deltaTime, 0, 0);
        transform.position -= amount;
    }
     
    /// @brief 初期位置へ座標を戻します
    private void SetFirstPosition()
    {
        transform.position = firstPosition;
    }
}
