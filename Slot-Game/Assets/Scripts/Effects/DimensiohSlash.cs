using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DimensionSlash : MonoBehaviour
{
    [Header("斬撃画像")]
    [SerializeField] private Image slashImage;

    [Header("演出設定")]
    [SerializeField] private float slashDuration = 0.15f;
    [SerializeField] private float openDuration = 0.1f;
    [SerializeField] private float startWidth = 0.01f;
    [SerializeField] private float endWidth = 0.12f;

    private Material slashMaterial;
    private Coroutine slashCoroutine;

    private void Start()
    {
        PlaySlash();
    }

    private void Awake()
    {
        // 斬撃ごとにMaterialを複製
        slashMaterial = new Material(slashImage.material);
        slashImage.material = slashMaterial;

        ResetSlash();
    }

    public void PlaySlash()
    {
        if (slashCoroutine != null)
            StopCoroutine(slashCoroutine);

        slashCoroutine = StartCoroutine(SlashAnimation());
    }

    private IEnumerator SlashAnimation()
    {
        slashImage.enabled = true;

        slashMaterial.SetFloat("_Progress", 0f);
        slashMaterial.SetFloat("_Width", startWidth);

        float time = 0f;

        // 左から右へ切り裂く
        while (time < slashDuration)
        {
            time += Time.deltaTime;

            float progress = Mathf.Clamp01(
                time / slashDuration
            );

            slashMaterial.SetFloat("_Progress", progress);

            yield return null;
        }

        slashMaterial.SetFloat("_Progress", 1f);

        time = 0f;

        // 切り裂いた空間を開く
        while (time < openDuration)
        {
            time += Time.deltaTime;

            float progress = Mathf.Clamp01(
                time / openDuration
            );

            float width = Mathf.Lerp(
                startWidth,
                endWidth,
                progress
            );

            slashMaterial.SetFloat("_Width", width);

            yield return null;
        }

        slashMaterial.SetFloat("_Width", endWidth);

        slashCoroutine = null;
    }

    public void ResetSlash()
    {
        if (slashCoroutine != null)
        {
            StopCoroutine(slashCoroutine);
            slashCoroutine = null;
        }

        slashMaterial.SetFloat("_Progress", 0f);
        slashImage.enabled = false;
    }

    // Inspectorから動作確認
    [ContextMenu("Test Slash")]
    private void TestSlash()
    {
        if (Application.isPlaying)
            PlaySlash();
    }

    private void OnDestroy()
    {
        if (slashMaterial != null)
            Destroy(slashMaterial);
    }
}