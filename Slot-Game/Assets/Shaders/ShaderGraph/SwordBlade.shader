Shader "Custom/SwordBlade"
{
    Properties
    {
        [Header(Metal Color)]
        _BaseColor ("Base Color", Color) = (0.45, 0.25, 0.65, 1)
        _DarkColor ("Dark Color", Color) = (0.12, 0.06, 0.22, 1)
        _LightColor ("Light Color", Color) = (0.9, 0.85, 1, 1)

        [Header(Metal Reflection)]
        _MetalStrength ("Metal Strength", Range(0, 2)) = 0.8
        _Smoothness ("Smoothness", Range(1, 150)) = 60
        _ReflectionContrast ("Reflection Contrast", Range(0, 3)) = 1.5

        [Header(Blade Edge)]
        _EdgeColor ("Edge Color", Color) = (0.85, 0.88, 0.95, 1)
        _EdgeStrength ("Edge Strength", Range(0, 2)) = 0.6
        _EdgePower ("Edge Power", Range(1, 10)) = 3

        [Header(Surface Detail)]
        _ScratchScale ("Scratch Scale", Range(1, 500)) = 150
        _ScratchStrength ("Scratch Strength", Range(0, 1)) = 0.08

        [Header(Pattern Settings)]
        _PatternScale ("Pattern Scale", Float) = 100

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

            float _MetalStrength;
            float _Smoothness;
            float _ReflectionContrast;

            float4 _EdgeColor;
            float _EdgeStrength;
            float _EdgePower;

            float _ScratchScale;
            float _ScratchStrength;

            float _PatternScale;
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

            // 金属の細かい研磨模様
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
                    i.localPos * _PatternScale;

                float3 normal =
                    normalize(i.worldNormal);

                // 疑似ライト
                float3 lightDir = normalize(
                    float3(-0.6, 0.8, -1.0)
                );

                // カメラ方向
                float3 viewDir = normalize(
                    _WorldSpaceCameraPos - i.worldPos
                );

                if (unity_OrthoParams.w > 0.5)
                {
                    viewDir = normalize(
                        UNITY_MATRIX_V[2].xyz
                    );
                }

                // =========================
                // 金属の基本色
                // =========================

                float diffuse = saturate(
                    dot(normal, lightDir)
                );

                float shade = saturate(
                    (diffuse - 0.5)
                    * _ReflectionContrast + 0.5
                );

                float3 color = lerp(
                    _DarkColor.rgb,
                    _BaseColor.rgb,
                    0.3 + shade * 0.7
                );

                // =========================
                // 金属の疑似反射
                // =========================

                float3 reflectDir =
                    reflect(-viewDir, normal);

                float reflectionBand = saturate(
                    reflectDir.x * 0.5 + 0.5
                );

                float metalBand = pow(
                    reflectionBand,
                    3.0
                );

                color = lerp(
                    color,
                    _LightColor.rgb,
                    saturate(
                        metalBand * _MetalStrength * 0.5
                    )
                );

                // =========================
                // 鋭い金属光沢
                // =========================

                float3 halfDir = normalize(
                    lightDir + viewDir
                );

                float specular = pow(
                    saturate(dot(normal, halfDir)),
                    _Smoothness
                );

                color +=
                    _LightColor.rgb
                    * specular
                    * _MetalStrength;

                // =========================
                // 細かい研磨傷
                // =========================

                float scratch = Noise(
                    float2(
                        pos.x * _ScratchScale,
                        pos.z * _ScratchScale * 0.03
                    )
                );

                color *=
                    1.0 - scratch * _ScratchStrength;

                // =========================
                // 輪郭付近の金属反射
                // =========================

                float edge = pow(
                    1.0 - saturate(
                        dot(normal, viewDir)
                    ),
                    _EdgePower
                );

                color = lerp(
                    color,
                    _EdgeColor.rgb,
                    saturate(edge * _EdgeStrength)
                );

                return float4(
                    saturate(color * _Brightness),
                    1.0
                );
            }

            ENDCG
        }
    }
}