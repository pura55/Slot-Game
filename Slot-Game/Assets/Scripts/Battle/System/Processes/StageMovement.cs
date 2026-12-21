using Unity.Properties;
using UnityEngine;

/// <summary>
/// ステージムーブメント
/// 
/// ステージの移動処理を行います
/// </summary>
public class StageMovement : MonoBehaviour
{
    #region Config 
    [SerializeField] private float moveSpeed = 1.0f; // 移動速度
    [SerializeField] private Vector3 firstPosition = new Vector3();

    [Header("Event")]
    [SerializeField] private BattleEvent battleEvent; // イベント
    #endregion

    #region
    // トランスフォームを返します
    public Transform StageTransform{ get{return gameObject.transform;} } 

    private const float stopMovement = 0f; // 移動停止
    private float currentVelocity = 0f; // 現在の速度
    #endregion

    private void OnEnable()
    {
        battleEvent.OnStageReset += SetFirstPosition;
    }

    private void OnDisable()
    {
        battleEvent.OnStageReset -= SetFirstPosition;
    }

    // Update is called once per frame
    void Update()
    {
        ApplyChange();
    }

    /// @brief スピードを設定します
    public void SetSpeed(PlayerState state)
    {
        switch (state)
        {
            case PlayerState.MOVE:
                StageMovementObserver.StageMove();
                currentVelocity = moveSpeed;
                break;
            case PlayerState.BATTLE:
                StageMovementObserver.StageStop();
                currentVelocity = stopMovement;
                break;
            default:
                StageMovementObserver.StageStop();
                currentVelocity = stopMovement;
                break;
        }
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
