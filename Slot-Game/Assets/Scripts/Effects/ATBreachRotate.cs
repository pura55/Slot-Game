using UnityEngine;
using System.Collections;

public class ATBreachRotate : MonoBehaviour
{
    [Header("”š‚Ìƒ‚ƒfƒ‹")]
    [SerializeField] private MeshFilter meshFilter;

    [Header("0`9‚ÌƒƒbƒVƒ…")]
    [SerializeField] private Mesh[] numberMeshes = new Mesh[10];

    [Header("‰ñ“]İ’è")]
    [SerializeField, Min(0.01f)]
    private float rotateTime = 2f;

    [SerializeField, Min(1)]
    private int rotationCount = 6;

    [SerializeField, Min(1)]
    private int numberLoopCount = 5;

    [Header("©“®Ä¶")]
    [SerializeField] private bool playOnStart = true;

    private Quaternion baseRotation;
    private bool isRotating;

    public bool IsRotating => isRotating;

    private void Awake()
    {
        baseRotation = transform.localRotation;

        SetMesh(0);
    }

    private void Start()
    {
        if (playOnStart)
        {
            PlayEffect();
        }
    }

    /// <summary>
    /// ‰ñ“]‰‰oŠJn
    /// </summary>
    public void PlayEffect()
    {
        if (isRotating)
            return;

        StartCoroutine(RotateNumber());
    }

    private IEnumerator RotateNumber()
    {
        isRotating = true;

        float elapsed = 0f;

        while (elapsed < rotateTime)
        {
            float t = Mathf.Clamp01(
                elapsed / rotateTime);

            // 0`9‚Ì”š‚ğØ‚è‘Ö‚¦‚é
            int displayNumber =
                Mathf.FloorToInt(
                    t * 10 * numberLoopCount) % 10;

            SetMesh(displayNumber);

            // Y²‚Å‰¡‰ñ“]
            float angle =
                360f * rotationCount * t;

            transform.localRotation =
                baseRotation *
                Quaternion.Euler(0f, angle, 0f);

            elapsed += Time.deltaTime;

            yield return null;
        }

        // ³–Ê‚É–ß‚·
        transform.localRotation = baseRotation;

        // 7‚Å’â~EŒÅ’è
        SetMesh(7);

        isRotating = false;
    }

    /// <summary>
    /// ”šƒƒbƒVƒ…‚ÌØ‚è‘Ö‚¦
    /// </summary>
    private void SetMesh(int number)
    {
        if (meshFilter == null)
            return;

        if (number < 0 || number >= numberMeshes.Length)
            return;

        if (numberMeshes[number] == null)
            return;

        meshFilter.sharedMesh = numberMeshes[number];

        CenterMesh();
    }

    /// <summary>
    /// ”š‚Ì’†S‚ğ‰ñ“]²‚É‡‚í‚¹‚é
    /// </summary>
    private void CenterMesh()
    {
        if (meshFilter == null ||
            meshFilter.sharedMesh == null)
            return;

        if (meshFilter.transform == transform)
            return;

        Vector3 meshCenter =
            meshFilter.sharedMesh.bounds.center;

        Vector3 worldCenter =
            meshFilter.transform.TransformPoint(meshCenter);

        Vector3 offset =
            transform.position - worldCenter;

        meshFilter.transform.position += offset;
    }
}