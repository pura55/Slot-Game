Shader "Custom/SwordGem"
{
    Properties
    {
        [Header(Gem Color)]
        _BaseColor ("Base Color", Color) = (0.48, 0.25, 0.75, 1)
        _DarkColor ("Dark Color", Color) = (0.12, 0.04, 0.25, 1)
        _LightColor ("Light Color", Color) = (0.85, 0.75, 1, 1)

        [Header(Gem Facet)]
        _FacetScale ("Facet Scale", Range(1, 30)) = 4
        _FacetDepth ("Facet Depth", Range(0, 2)) = 0.8
        _Contrast ("Contrast", Range(0, 3)) = 1.5

        [Header(Reflection)]
        _ReflectionStrength ("Reflection Strength", Range(0, 2)) = 0.7
        _Smoothness ("Smoothness", Range(1, 100)) = 35
        _EdgeStrength ("Edge Strength", Range(0, 1)) = 0.3

        [Header(Pattern Settings)]
        _PatternScale ("Pattern Scale", Float) = 100
        _PatternOffset ("Pattern Offset", Vector) = (0,0,0,0)

        [Header(Lighting)]
        _Brightness ("Brightness", Range(0, 3)) = 1.2
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Cull Back
        ZWrite On

        Pass
        {
            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "UnityCG.cginc"

            float4 _BaseColor;
            float4 _DarkColor;
            float4 _LightColor;

            float _FacetScale;
            float _FacetDepth;
            float _Contrast;

            float _ReflectionStrength;
            float _Smoothness;
            float _EdgeStrength;

            float _PatternScale;
            float4 _PatternOffset;
            float _Brightness;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float3 localPos : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                float3 worldNormal : TEXCOORD2;
            };

            v2f vert(appdata v)
            {
                v2f o;

                o.vertex =
                    UnityObjectToClipPos(v.vertex);

                o.localPos = v.vertex.xyz;

                o.worldPos =
                    mul(unity_ObjectToWorld, v.vertex).xyz;

                o.worldNormal =
                    UnityObjectToWorldNormal(v.normal);

                return o;
            }

            // ランダム値を生成
            float2 Hash22(float2 p)
            {
                return frac(
                    sin(float2(
                        dot(p, float2(127.1, 311.7)),
                        dot(p, float2(269.5, 183.3))
                    )) * 43758.5453
                );
            }

            // 宝石のカット面を生成
            float2 GetFacet(float2 uv)
            {
                float2 p = uv * _FacetScale;

                float2 cellID = floor(p);
                float2 localUV = frac(p);

                // 予約語を使用しない
                float facetID = step(
                    1.0,
                    localUV.x + localUV.y
                );

                return Hash22(
                    cellID + facetID * 0.37
                );
            }

            float4 frag(v2f i) : SV_Target
            {
                // モデル座標を使用
                float3 pos =
                    i.localPos * _PatternScale
                    + _PatternOffset.xyz;

                float2 uv = pos.xz;

                // 宝石のカット面
                float2 facet = GetFacet(uv);

                // 面ごとの明暗
                float shade = saturate(
                    (facet.x - 0.5)
                    * _Contrast + 0.5
                );

                float3 color = lerp(
                    _DarkColor.rgb,
                    _BaseColor.rgb,
                    shade
                );

                // モデルの法線
                float3 normal =
                    normalize(i.worldNormal);

                float3 axis =
                    abs(normal.y) > 0.99
                    ? float3(1, 0, 0)
                    : float3(0, 1, 0);

                float3 tangent =
                    normalize(cross(axis, normal));

                float3 bitangent =
                    cross(normal, tangent);

                // 疑似的な凹凸
                float2 bump =
                    (facet * 2.0 - 1.0)
                    * _FacetDepth;

                float3 gemNormal = normalize(
                    normal
                    + tangent * bump.x
                    + bitangent * bump.y
                );

                // 疑似ライト
                float3 lightDir = normalize(
                    float3(-0.5, 0.8, -1.0)
                );

                float diffuse = saturate(
                    dot(gemNormal, lightDir)
                );

                color *= 0.65 + diffuse * 0.35;

                // カメラ方向
                float3 viewDir = normalize(
                    _WorldSpaceCameraPos - i.worldPos
                );

                float3 halfDir = normalize(
                    lightDir + viewDir
                );

                // 宝石の反射
                float reflection = pow(
                    saturate(dot(gemNormal, halfDir)),
                    _Smoothness
                );

                color +=
                    _LightColor.rgb
                    * reflection
                    * _ReflectionStrength;

                // 宝石の縁の光沢
                float rim = pow(
                    1.0 - saturate(
                        dot(normal, viewDir)
                    ),
                    3.0
                );

                color +=
                    _LightColor.rgb
                    * rim
                    * _EdgeStrength;

                return float4(
                    saturate(color * _Brightness),
                    1.0
                );
            }

            ENDCG
        }
    }
}