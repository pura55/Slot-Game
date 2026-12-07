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
    #endregion
    private void OnEnable()
    {
        enemyCommander.OnAttack += ChangeAttack;
    }

    private void OnDisable()
    {
        enemyCommander.OnAttack -= ChangeAttack;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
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
