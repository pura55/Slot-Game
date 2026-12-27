using UnityEngine;
using System.Collections;

/// <summary>
/// ƒoƒgƒ‹ƒJƒƒ‰
/// 
/// ƒoƒgƒ‹—p‚ÌƒJƒƒ‰‚ğ‘€ì‚µ‚Ü‚·
/// </summary>
public class BattleCamera : MonoBehaviour
{
    [SerializeField] private float cameraSpeed = 0.5f;
    [SerializeField] private float movementDistance = 1f;
    [SerializeField] private int shakingCount = 2; // U“®‰ñ”
    [SerializeField] private float shakingAt = 0.05f; // U“®ŠÔ
    [SerializeField] private Vector3 enemyShaking = new Vector3 (0.1f,0f,0f);
    [SerializeField] private Vector3 playerShaking = new Vector3(0.2f, 0f, 0f);
    [SerializeField] private BattleEvent battleEvent;
 
    #region State
    private Vector3 shakingPosition = Vector3.zero;
    private Vector3 initPosition = new Vector3(0f, 0f, -10f);
    private bool isShaking = false;
    #endregion

    private void OnEnable()
    {
        battleEvent.OnShowDamage += StartShaking;
    }

    private void OnDisable()
    {
        battleEvent.OnShowDamage -= StartShaking;
    }

    private void Awake()
    {
         transform.position = initPosition;
    }

    // Update is called once per frame
    void Update()
    {
        if(isShaking)
        {
            return;
        }

        CameraMovement();
    }


    private void CameraMovement()
    {
        float movementCos = Mathf.Cos(cameraSpeed * Time.time);
        Vector3 amount = new Vector3(movementCos * movementDistance, transform.position.y, transform.position.z);
        transform.position = amount;
    }


    private void StartShaking(Vector3 position, int amount, DamagedTarget damagedTarget)
    {
        isShaking = true;
        StartCoroutine(Shake(damagedTarget));
    }

    /// @brief U“®ˆ—‚ğs‚¢‚Ü‚·
    private IEnumerator Shake(DamagedTarget damagedTarget)
    {
        // U“®ˆ—‚Ìİ’è
        float knockPower = 0f;
        shakingPosition = transform.position;

        // U“®‹——£
        Vector3 distance;
        if(damagedTarget == DamagedTarget.PLAYER)
        {
            distance = playerShaking;
        }
        else
        {
            distance = enemyShaking;
        }

        Vector3 leftTarget = shakingPosition - distance;
        Vector3 rightTarget = shakingPosition + distance;

        // ‰ñ”•ª‰•œ‚ğŒJ‚è•Ô‚·
        for(int i = 0; i < shakingCount; i++)     
        {
            // ¶‚Ö‚ÌU“®
            for (float t = 0f; t < shakingAt; t += Time.deltaTime)
            {
                float progressRate = t / shakingAt;
                knockPower = 1f - (1f - progressRate) * (1f - progressRate);
                transform.position = Vector3.Lerp(shakingPosition, leftTarget, knockPower);

                yield return null;
            }

            transform.position = leftTarget;
            shakingPosition = leftTarget;

            // ‰E‚Ö‚ÌU“®
            for (float t = 0f; t < shakingAt; t += Time.deltaTime)
            {
                float progressRate = t / shakingAt;
                knockPower = 1f - (1f - progressRate) * (1f - progressRate);
                transform.position = Vector3.Lerp(shakingPosition, rightTarget, knockPower);

                yield return null;
            }

            transform.position = rightTarget;
            shakingPosition = rightTarget;

            yield return null;
        }

        // U“®I—¹ŒãA‰Šú’n“_‚É–ß‚µ‚Ü‚·
        transform.position = initPosition;
        isShaking = false;
    }
}
