using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ATEffectManager : MonoBehaviour
{
    [Header("キャラクターカットインPrefab")]
    [SerializeField] private GameObject characterCutIn;

    [Header("カットイン表示時間")]
    [SerializeField] private float cutInTime = 3f;

    [Header("ATステージ名Prefab")]
    [SerializeField] private GameObject stageNameEffect;

    [Header("演出の生成先")]
    [SerializeField] private Transform effectParent;

    [Header("虹色にするフレームの名前")]
    [SerializeField] private string frameName = "Frame";

    [Header("虹色マテリアル")]
    [SerializeField] private Material rainbowMaterial;

    private Graphic frameImage;
    private Material originalMaterial;

    private GameObject cutInInstance;
    private GameObject stageNameInstance;

    private bool isPlaying;

    // AT演出開始
    public void PlayAT()
    {
        if (isPlaying) return;

        isPlaying = true;

        StartCoroutine(ATSequence());
    }

    private IEnumerator ATSequence()
    {
        // カットインPrefabを生成
        cutInInstance = Instantiate(
            characterCutIn, effectParent, false);

        cutInInstance.SetActive(true);

        Debug.Log("カットイン開始");

        yield return new WaitForSecondsRealtime(cutInTime);

        // カットイン削除
        Destroy(cutInInstance);
        cutInInstance = null;

        Debug.Log("カットイン終了");

        // 虹色発光開始
        SetRainbow();

        // ATステージ名Prefabを生成
        stageNameInstance = Instantiate(
            stageNameEffect, effectParent, false);

        stageNameInstance.SetActive(true);

        Debug.Log("ATステージ名表示");
    }

    // フレームを虹色に変更
    private void SetRainbow()
    {
        GameObject frame = GameObject.Find(frameName);

        if (frame == null)
        {
            Debug.LogWarning("フレームが見つかりません");
            return;
        }

        frameImage = frame.GetComponent<Graphic>();

        if (frameImage == null || rainbowMaterial == null)
        {
            Debug.LogWarning("ImageまたはMaterialが未設定です");
            return;
        }

        originalMaterial = frameImage.material;
        frameImage.material = rainbowMaterial;
    }

    // AT演出終了
    public void EndAT()
    {
        StopAllCoroutines();

        if (cutInInstance != null)
        {
            Destroy(cutInInstance);
            cutInInstance = null;
        }

        if (stageNameInstance != null)
        {
            Destroy(stageNameInstance);
            stageNameInstance = null;
        }

        // 元のマテリアルに戻す
        if (frameImage != null)
        {
            frameImage.material = originalMaterial;
            frameImage = null;
        }

        isPlaying = false;
    }
}