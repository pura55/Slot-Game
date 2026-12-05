using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// スプライトポリゴンエクスプローダー
/// 
/// スプライトのポリゴン発散表現を行います
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class SpritePolygonExploder : MonoBehaviour
{
    #region Config
    [SerializeField] private int gridX = 16; // X軸分割数
    [SerializeField] private int gridY = 16; // Y軸分割数

    [Range(0f, 1f)]
    private float alphaThreshold = 0.1f; // これ以下の透明度の破片は生成しない

    [Range(0f, 1f)]
    [SerializeField] private float progress = 0f; // 分解の進行度
    [SerializeField] private float explosionPower = 3.0f; // ポリゴンの最大移動距離
    [SerializeField] private float rotationSpeed = 360f; // ポリゴンの最大回転角度

    #endregion

    #region State
    private SpriteRenderer _spriteRenderer;
    private GameObject _meshObj; // メッシュを作るためのオブジェクト
    private Mesh _mesh;

    private Vector3[] _baseVertices; // 分割前の頂点座標
    private Vector3[] _centers; // 各ポリゴンの重心
    private Vector3[] _directions; // 飛散する方向
    private Vector3[] _currentVertices; // 現在の頂点座標
    private float[] _randomRotations; // 回転方向と回転量の倍率
    private bool _isExploding = false; // 発散したかどうかのフラグ

    private const float maxProgress = 1f; // 進行度の最大値
    #endregion

    void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!_isExploding && progress > 0f)
        {
            InitExplosion();
        }

        if (!_isExploding || _mesh == null) return;

        ApplyChange();
    }

    /// @brief 発散処理のの初期化を行います
    public void InitExplosion()
    {
        if (_isExploding || _spriteRenderer.sprite == null) return;
        _isExploding = true;

        // 頂点座標を捜査するためMeshRendererへ変換します
        Sprite sprite = _spriteRenderer.sprite;

        _meshObj = new GameObject("ExplodingMesh");
        _meshObj.transform.SetParent(transform, false);

        MeshFilter mf = _meshObj.AddComponent<MeshFilter>();
        MeshRenderer mr = _meshObj.AddComponent<MeshRenderer>();

        // マテリアルや描画順序の引継ぎ
        mr.material = new Material(_spriteRenderer.sharedMaterial);
        mr.material.mainTexture = sprite.texture;
        mr.sortingLayerID = _spriteRenderer.sortingLayerID;
        mr.sortingOrder = _spriteRenderer.sortingOrder;

        // メッシュを作成して元のスプライトの描画を無効化し
        // 二重描画を防止します
        CreateExplodableMesh(sprite, mf);
        _spriteRenderer.enabled = false;
    }

    /// @brief 発散可能なメッシュの作成を行います
    /// @param sprite 発散させるスプライト
    /// @param mf 発散するオブジェクトのメッシュフィルター
    private void CreateExplodableMesh(Sprite sprite, MeshFilter mf)
    {
        Texture2D tex = sprite.texture;
        bool canReadTexture = tex.isReadable;

        // スプライトの実際のメッシュ頂点とUVから正確な範囲を取得する（Tightモード対応）
        Vector2[] spVerts = sprite.vertices;
        Vector2[] spUVs = sprite.uv;

        // 矩形範囲 : すべての角が直角である四角形（長方形や正方形）で囲まれた領域・範囲
        //
        // スプライトの頂点座標とUV座標から、それぞれの矩形範囲を取得
        Vector2 min = spVerts[0];
        Vector2 max = spVerts[0];
        Vector2 uvMin = spUVs[0];
        Vector2 uvMax = spUVs[0];

        for (int i = 1; i < spVerts.Length; i++)
        {
            min = Vector2.Min(min, spVerts[i]);
            max = Vector2.Max(max, spVerts[i]);
            uvMin = Vector2.Min(uvMin, spUVs[i]);
            uvMax = Vector2.Max(uvMax, spUVs[i]);
        }


        Vector2 size = max - min;                   // ローカル座標上の幅と高さ
        Vector2 uvSize = uvMax - uvMin;             // テクスチャ上で使用する範囲
        Vector3 boundsCenter = (min + max) * 0.5f; // スプライトを掻っ込む矩形の中心

        List<Vector3> baseVertList = new List<Vector3>();
        List<Vector2> uvList = new List<Vector2>();
        List<Vector3> centerList = new List<Vector3>();
        List<Vector3> dirList = new List<Vector3>();
        List<float> rotList = new List<float>();

        // グリッド分割
        for (int y = 0; y < gridY; y++)
        {
            for (int x = 0; x < gridX; x++)
            {
                // グリッドの正規化
                float u0 = (float)x / gridX;
                float u1 = (float)(x + 1) / gridX;
                float v0 = (float)y / gridY;
                float v1 = (float)(y + 1) / gridY;

                // 頂点の生成
                Vector3 p00 = new Vector3(min.x + u0 * size.x, min.y + v0 * size.y, 0);
                Vector3 p10 = new Vector3(min.x + u1 * size.x, min.y + v0 * size.y, 0);
                Vector3 p01 = new Vector3(min.x + u0 * size.x, min.y + v1 * size.y, 0);
                Vector3 p11 = new Vector3(min.x + u1 * size.x, min.y + v1 * size.y, 0);

                // 算出した正確なuvMinとuvSizeを使用（UV座標の生成）
                Vector2 uv00 = new Vector2(uvMin.x + u0 * uvSize.x, uvMin.y + v0 * uvSize.y);
                Vector2 uv10 = new Vector2(uvMin.x + u1 * uvSize.x, uvMin.y + v0 * uvSize.y);
                Vector2 uv01 = new Vector2(uvMin.x + u0 * uvSize.x, uvMin.y + v1 * uvSize.y);
                Vector2 uv11 = new Vector2(uvMin.x + u1 * uvSize.x, uvMin.y + v1 * uvSize.y);

                // 四角形を三角形に分割
                TryAddTriangle(p00, p01, p11, uv00, uv01, uv11);
                TryAddTriangle(p00, p11, p10, uv00, uv11, uv10);
            }
        }

        // Listから高速処理用の配列に変換
        _baseVertices = baseVertList.ToArray();
        _centers = centerList.ToArray();
        _directions = dirList.ToArray();
        _randomRotations = rotList.ToArray();

        int vertexCount = _baseVertices.Length;
        int[] triangles = new int[vertexCount];
        Color[] colors = new Color[vertexCount];

        for (int i = 0; i < vertexCount; i++)
        {
            triangles[i] = i;
            colors[i] = _spriteRenderer.color;
        }

        _mesh = new Mesh();
        _mesh.vertices = _baseVertices;
        _mesh.uv = uvList.ToArray();
        _mesh.colors = colors;
        _mesh.triangles = triangles;
        mf.mesh = _mesh;

        // 透明チェック付きの三角形登録関数
        void TryAddTriangle(Vector3 a, Vector3 b, Vector3 c, Vector2 uva, Vector2 uvb, Vector2 uvc)
        {
            if (canReadTexture)
            {
                Vector2 uvCenter = (uva + uvb + uvc) / 3f;
                // 3頂点と重心の4点すべてが透明ならスキップ
                bool isTransparent =
                    tex.GetPixelBilinear(uva.x, uva.y).a < alphaThreshold &&
                    tex.GetPixelBilinear(uvb.x, uvb.y).a < alphaThreshold &&
                    tex.GetPixelBilinear(uvc.x, uvc.y).a < alphaThreshold &&
                    tex.GetPixelBilinear(uvCenter.x, uvCenter.y).a < alphaThreshold;

                if (isTransparent) return;
            }

            baseVertList.Add(a); uvList.Add(uva);
            baseVertList.Add(b); uvList.Add(uvb);
            baseVertList.Add(c); uvList.Add(uvc);

            Vector3 center = (a + b + c) / 3f;
            centerList.Add(center);

            Vector2 radialDir = ((Vector2)center - (Vector2)boundsCenter).normalized;
            Vector2 randomDir = Random.insideUnitCircle * 0.5f;
            dirList.Add((radialDir + randomDir).normalized);
            rotList.Add(Random.Range(-1f, 1f));
        }
    }

    /// @brief 変更を反映します
    private void ApplyChange()
    {
        _currentVertices = new Vector3[_baseVertices.Length];
        int triangleCount = _centers.Length;

        for (int i = 0; i < triangleCount; i++)
        {
            Vector3 center = _centers[i];
            Vector3 offset = _directions[i] * (progress * explosionPower);
            Quaternion rot = Quaternion.Euler(0, 0, progress * rotationSpeed * _randomRotations[i]);
            float scale = maxProgress - progress;

            for (int j = 0; j < 3; j++)
            {
                // 頂点インデックス
                int idx = i * 3 + j;

                // 重心を減点とした相対座標への変換
                Vector3 localPos = _baseVertices[idx] - center;

                // 縮小・回転
                localPos = rot * (localPos * scale);

                // 座標を戻して移動
                _currentVertices[idx] = center + localPos + offset;
            }
        }

        // 座標反映
        _mesh.vertices = _currentVertices;

        // Bounds : 境界ボックス（AABB）
        //
        // ポリゴンが飛散すると、メッシュの描画範囲が変化すると
        // Boundsが更新されていないと描画対象から除外される可能性があるため
        // 頂点座標の変化に合わせてBoundsの再計算（更新）を行う
        _mesh.RecalculateBounds();
    }
}

