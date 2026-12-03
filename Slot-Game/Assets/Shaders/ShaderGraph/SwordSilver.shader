Shader "Custom/SwordSilver"
{
    Properties
    {
        [Header(Metal Color)]
        _BaseColor ("Base Color", Color) = (0.65, 0.68, 0.75, 1)
        _DarkColor ("Dark Color", Color) = (0.18, 0.2, 0.25, 1)
        _LightColor ("Light Color", Color) = (1, 1, 1, 1)

        [Header(Metal Reflection)]
        _MetalStrength ("Metal Strength", Range(0, 2)) = 0.8
        _Smoothness ("Smoothness", Range(1, 100)) = 35
        _EdgeStrength ("Edge Strength", Range(0, 2)) = 0.5

        [Header(Engraving)]
        _EngraveScale ("Engrave Scale", Range(1, 50)) = 8
        _EngraveDepth ("Engrave Depth", Range(0, 1)) = 0.6
        _EngraveWidth ("Engrave Width", Range(0.01, 0.5)) = 0.15

        [Header(Surface Detail)]
        _ScratchScale ("Scratch Scale", Range(1, 300)) = 100
        _ScratchStrength ("Scratch Strength", Range(0, 1)) = 0.15

        [Header(Pattern Settings)]
        _PatternScale ("Pattern Scale", Float) = 100
        _PatternOffset ("Pattern Offset", Vector) = (0,0,0,0)

        [Header(Lighting)]
        _Brightness ("Brightness", Range(0, 3)) = 1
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

            float _MetalStrength;
            float _Smoothness;
            float _EdgeStrength;

            float _EngraveScale;
            float _EngraveDepth;
            float _EngraveWidth;

            float _ScratchScale;
            float _ScratchStrength;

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

            // ランダム値
            float Hash(float2 p)
            {
                return frac(
                    sin(dot(p, float2(127.1, 311.7)))
                    * 43758.5453
                );
            }

            // 細かい金属模様
            float Noise(float2 p)
            {
                float2 id = floor(p);
                float2 f = frac(p);

                f = f * f * (3.0 - 2.0 * f);

                return lerp(
                    lerp(
                        Hash(id),
                        Hash(id + float2(1, 0)),
                        f.x
                    ),
                    lerp(
                        Hash(id + float2(0, 1)),
                        Hash(id + float2(1, 1)),
                        f.x
                    ),
                    f.y
                );
            }

            float4 frag(v2f i) : SV_Target
            {
                float3 pos =
                    i.localPos * _PatternScale
                    + _PatternOffset.xyz;

                // モデル座標から模様を生成
                float2 uv = pos.xz;

                // =========================
                // 金属の基本的な明暗
                // =========================

                float3 normal =
                    normalize(i.worldNormal);

                float3 lightDir = normalize(
                    float3(-0.5, 0.8, -1.0)
                );

                float diffuse = saturate(
                    dot(normal, lightDir)
                );

                float3 color = lerp(
                    _DarkColor.rgb,
                    _BaseColor.rgb,
                    0.4 + diffuse * 0.6
                );

                // =========================
                // 金属の反射
                // =========================

                float3 viewDir = normalize(
                    _WorldSpaceCameraPos - i.worldPos
                );

                float3 halfDir =
                    normalize(lightDir + viewDir);

                float reflection = pow(
                    saturate(dot(normal, halfDir)),
                    _Smoothness
                );

                color +=
                    _LightColor.rgb
                    * reflection
                    * _MetalStrength;

                // =========================
                // 彫刻の模様
                // =========================

                float2 pattern =
                    uv * _EngraveScale;

                float curve1 = sin(
                    pattern.x
                    + sin(pattern.y) * 1.5
                );

                float curve2 = sin(
                    pattern.y
                    - sin(pattern.x) * 1.5
                );

                float engraving =
                    abs(curve1 * curve2);

                float groove = 1.0 - smoothstep(
                    0.0,
                    _EngraveWidth,
                    engraving
                );

                // 彫刻のくぼみを暗くする
                color *=
                    1.0 - groove * _EngraveDepth;

                // 彫刻の縁に明暗を付ける
                float edge = smoothstep(
                    _EngraveWidth,
                    _EngraveWidth + 0.08,
                    engraving
                );

                edge *= 1.0 - smoothstep(
                    _EngraveWidth + 0.08,
                    _EngraveWidth + 0.16,
                    engraving
                );

                color +=
                    _LightColor.rgb
                    * edge
                    * _EngraveDepth
                    * 0.25;

                // =========================
                // 金属の細かい傷
                // =========================

                float scratch = Noise(
                    uv * float2(
                        _ScratchScale,
                        _ScratchScale * 0.1
                    )
                );

                color *= 1.0 -
                    scratch * _ScratchStrength;

                // =========================
                // 輪郭の金属光沢
                // =========================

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