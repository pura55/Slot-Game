using UnityEngine;

/// <summary>
/// エネミーアニメーション
/// 
/// 敵のアニメーション処理を行います
/// </summary>
public class EnemyAnimation : CharacterAnimation
{
    #region Config
    [SerializeField] private EnemyCommander enemyCommander; // コマンダー
    [SerializeField] private SimpleEnemyAI enemyAI; // 敵のAI
    #endregion
    private void OnEnable()
    {
        enemyCommander.OnAttack += ChangeAttack;
        enemyAI.OnMove += ChangeMove;
        enemyAI.OnStop += ChangeIdle;
    }

    private void OnDisable()
    {
        enemyCommander.OnAttack -= ChangeAttack;
        enemyAI.OnMove -= ChangeMove;
        enemyAI.OnStop -= ChangeIdle;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        ResetAnimation();
    }

    // Update is called once per frame
    void Update()
    {
        if (isDamaged)
        {
            ExecuteDamagedPresentation();
        }
    }
}
